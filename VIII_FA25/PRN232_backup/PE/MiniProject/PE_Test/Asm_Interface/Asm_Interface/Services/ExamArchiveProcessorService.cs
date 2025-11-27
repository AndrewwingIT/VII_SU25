using System.IO;
using System.IO.Compression;
using Asm_Interface.Models;
using SharpCompress.Archives;
using SharpCompress.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Asm_Interface.Services
{
	public class ExamArchiveProcessorService
	{
		private readonly CompressionService _compressionService;
		private const int MAX_EXTRACTION_DEPTH = 5; // Giới hạn độ sâu để tránh vòng lặp vô hạn

		public ExamArchiveProcessorService()
		{
			_compressionService = new CompressionService();
		}

		/// <summary>
		/// Scan và phân tích file RAR/ZIP thi
		/// </summary>
		public ExamArchiveInfo AnalyzeExamArchive(string archivePath)
		{
			var info = new ExamArchiveInfo
			{
				ArchivePath = archivePath,
				ExamName = Path.GetFileNameWithoutExtension(archivePath)
			};

			// Extract main archive to temp
			var tempRoot = Path.Combine(Path.GetTempPath(), $"ExamArchive_{Guid.NewGuid()}");
			Directory.CreateDirectory(tempRoot);

			info.ExtractedRootPath = tempRoot;

			try
			{
				// Extract main RAR/ZIP
				ExtractArchive(archivePath, tempRoot);

				// Find submissions folder (có tên giống với file RAR)
				var submissionsFolder = Directory.GetDirectories(tempRoot)
					.FirstOrDefault(d => Path.GetFileName(d).StartsWith("PRN232_") ||
										Path.GetFileName(d) == info.ExamName);

				if (submissionsFolder == null)
				{
					// Nếu không tìm thấy, lấy folder đầu tiên
					submissionsFolder = Directory.GetDirectories(tempRoot).FirstOrDefault();
				}

				if (submissionsFolder != null)
				{
					info.SubmissionsFolderPath = submissionsFolder;

					// Tìm file Excel, SQL, PDF trong root
					info.ExcelFilePath = Directory.GetFiles(tempRoot, "*.xlsx", SearchOption.TopDirectoryOnly).FirstOrDefault() ?? string.Empty;
					info.SqlFilePath = Directory.GetFiles(tempRoot, "*.sql", SearchOption.TopDirectoryOnly).FirstOrDefault() ?? string.Empty;
					info.PdfFilePath = Directory.GetFiles(tempRoot, "*.pdf", SearchOption.TopDirectoryOnly).FirstOrDefault() ?? string.Empty;

					// Scan student folders
					ScanStudentFolders(submissionsFolder, info);
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Lỗi khi phân tích file thi: {ex.Message}", ex);
			}

			return info;
		}

		/// <summary>
		/// Scan các folder sinh viên
		/// </summary>
		private void ScanStudentFolders(string submissionsFolder, ExamArchiveInfo info)
		{
			var studentFolders = Directory.GetDirectories(submissionsFolder);

			foreach (var studentFolder in studentFolders)
			{
				var studentFolderName = Path.GetFileName(studentFolder);
				var studentInfo = new StudentSubmissionInfo
				{
					FolderName = studentFolderName,
					StudentId = ExtractStudentId(studentFolderName)
				};

				// Tìm folder "0" hoặc tương tự
				var zeroFolder = Path.Combine(studentFolder, "0");
				if (!Directory.Exists(zeroFolder))
				{
					// Thử tìm folder con đầu tiên
					var subFolders = Directory.GetDirectories(studentFolder);
					zeroFolder = subFolders.FirstOrDefault() ?? studentFolder;
				}

				if (Directory.Exists(zeroFolder))
				{
					// Tìm solution.zip hoặc file zip/rar
					var solutionZip = Directory.GetFiles(zeroFolder, "solution.zip", SearchOption.TopDirectoryOnly).FirstOrDefault();
					if (solutionZip == null)
					{
						// Tìm bất kỳ file zip/rar nào
						solutionZip = Directory.GetFiles(zeroFolder, "*.zip", SearchOption.TopDirectoryOnly).FirstOrDefault();
						if (solutionZip == null)
						{
							solutionZip = Directory.GetFiles(zeroFolder, "*.rar", SearchOption.TopDirectoryOnly).FirstOrDefault();
						}
					}

					if (solutionZip != null)
					{
						studentInfo.SolutionZipPath = solutionZip;
						studentInfo.HasSolution = true;
					}
				}

				info.Students.Add(studentInfo);
			}
		}

		/// <summary>
		/// Giải nén tất cả bài làm sinh viên
		/// </summary>
		public async Task<int> ExtractAllStudentSolutions(ExamArchiveInfo info, IProgress<(int current, int total, string message)>? progress = null)
		{
			var targets = info.Students.Where(s => s.HasSolution && !string.IsNullOrEmpty(s.SolutionZipPath)).ToList();
			int total = targets.Count;
			if (total == 0) return 0;

			int successCount = 0;
			int processed = 0;

			// Use bounded concurrency to accelerate extraction while avoiding I/O thrash
			int maxParallel = Math.Max(2, Environment.ProcessorCount);
			using var sem = new SemaphoreSlim(maxParallel);

			var tasks = targets.Select(async student =>
			{
				await sem.WaitAsync();
				try
				{
					var extractPath = Path.Combine(
						Path.GetDirectoryName(student.SolutionZipPath)!,
						"extracted_solution"
					);

					await Task.Run(() =>
					{
						// Giải nén đệ quy đến khi tìm thấy .sln
						ExtractArchiveRecursive(student.SolutionZipPath, extractPath, student.StudentId);
					});

					student.ExtractedSolutionPath = extractPath;
					student.IsExtracted = true;
					
					// ✅ THÊM: Kiểm tra có file .sln không
					var slnFiles = Directory.GetFiles(extractPath, "*.sln", SearchOption.AllDirectories);
					if (slnFiles.Length > 0)
					{
						student.HasSlnFile = true;
						student.SlnFilePath = slnFiles[0]; // Lấy file .sln đầu tiên
						System.Diagnostics.Debug.WriteLine($"[{student.StudentId}] Có source code: {Path.GetFileName(slnFiles[0])}");
					}
					else
					{
						student.HasSlnFile = false;
						System.Diagnostics.Debug.WriteLine($"[{student.StudentId}] KHÔNG có file .sln - Không nộp source code!");
					}
					
					Interlocked.Increment(ref successCount);
				}
				catch (Exception ex)
				{
					student.ErrorMessage = ex.Message;
					student.HasSlnFile = false; // Lỗi giải nén = không có source code
				}
				finally
				{
					var done = Interlocked.Increment(ref processed);
					progress?.Report((done, total, $"Đang giải nén ({done}/{total}) - {student.StudentId}"));
					sem.Release();
				}
			}).ToList();

			await Task.WhenAll(tasks);
			return successCount;
		}

		/// <summary>
		/// Giải nén đệ quy cho đến khi tìm thấy file .sln
		/// </summary>
		private void ExtractArchiveRecursive(string archivePath, string extractPath, string studentId, int depth = 0)
		{
			// Giới hạn độ sâu để tránh vòng lặp vô hạn
			if (depth >= MAX_EXTRACTION_DEPTH)
			{
				System.Diagnostics.Debug.WriteLine($"[{studentId}] Đã đạt giới hạn độ sâu giải nén: {depth}");
				return;
			}

			try
			{
				// Bước 1: Giải nén archive hiện tại
				System.Diagnostics.Debug.WriteLine($"[{studentId}] Giải nén lớp {depth}: {Path.GetFileName(archivePath)}");
				ExtractArchive(archivePath, extractPath);

				// Bước 2: Kiểm tra xem đã có file .sln chưa
				var slnFiles = Directory.GetFiles(extractPath, "*.sln", SearchOption.AllDirectories);
				if (slnFiles.Length > 0)
				{
					System.Diagnostics.Debug.WriteLine($"[{studentId}] Tìm thấy {slnFiles.Length} file .sln tại độ sâu {depth}");
					return; // Đã tìm thấy .sln, dừng giải nén
				}

				// Bước 3: Tìm các file archive lồng nhau (.zip, .rar) trong thư mục vừa giải nén
				var nestedArchives = new List<string>();
				nestedArchives.AddRange(Directory.GetFiles(extractPath, "*.zip", SearchOption.AllDirectories));
				nestedArchives.AddRange(Directory.GetFiles(extractPath, "*.rar", SearchOption.AllDirectories));

				if (nestedArchives.Count == 0)
				{
					System.Diagnostics.Debug.WriteLine($"[{studentId}] Không tìm thấy file .sln và không có archive lồng nhau tại độ sâu {depth}");
					return; // Không có archive nào để giải nén thêm
				}

				// Bước 4: Giải nén từng archive lồng nhau (ưu tiên file có tên chứa "solution")
				var prioritizedArchive = nestedArchives
					.OrderByDescending(a => Path.GetFileNameWithoutExtension(a).Contains("solution", StringComparison.OrdinalIgnoreCase))
					.FirstOrDefault();

				if (prioritizedArchive != null)
				{
					System.Diagnostics.Debug.WriteLine($"[{studentId}] Tìm thấy archive lồng: {Path.GetFileName(prioritizedArchive)}");

					// Tạo thư mục con để giải nén archive lồng
					var nestedExtractPath = Path.Combine(
						Path.GetDirectoryName(prioritizedArchive)!,
						Path.GetFileNameWithoutExtension(prioritizedArchive) + "_extracted"
					);

					// FIX: Tạo thư mục trước khi giải nén
					if (!Directory.Exists(nestedExtractPath))
					{
						Directory.CreateDirectory(nestedExtractPath);
						System.Diagnostics.Debug.WriteLine($"[{studentId}] Tạo thư mục: {Path.GetFileName(nestedExtractPath)}");
					}

					// Đệ quy: Giải nén archive lồng nhau
					ExtractArchiveRecursive(prioritizedArchive, nestedExtractPath, studentId, depth + 1);

					// Di chuyển nội dung từ thư mục con lên thư mục cha
					MoveExtractedContent(nestedExtractPath, extractPath);

					// Xóa archive lồng nhau và thư mục tạm
					try
					{
						if (File.Exists(prioritizedArchive))
						{
							File.Delete(prioritizedArchive);
							System.Diagnostics.Debug.WriteLine($"[{studentId}] Xóa archive: {Path.GetFileName(prioritizedArchive)}");
						}

						if (Directory.Exists(nestedExtractPath))
						{
							Directory.Delete(nestedExtractPath, true);
							System.Diagnostics.Debug.WriteLine($"[{studentId}] Xóa thư mục tạm: {Path.GetFileName(nestedExtractPath)}");
						}
					}
					catch (Exception cleanupEx)
					{
						System.Diagnostics.Debug.WriteLine($"[{studentId}] Cleanup warning: {cleanupEx.Message}");
						// Ignore cleanup errors - không ảnh hưởng đến quá trình giải nén
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"[{studentId}] ❌ Lỗi giải nén tại độ sâu {depth}: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Di chuyển nội dung từ thư mục nguồn sang thư mục đích
		/// </summary>
		private void MoveExtractedContent(string sourceDir, string targetDir)
		{
			if (!Directory.Exists(sourceDir))
			{
				System.Diagnostics.Debug.WriteLine($"Source directory not exist: {sourceDir}");
				return;
			}

			if (!Directory.Exists(targetDir))
			{
				Directory.CreateDirectory(targetDir);
			}

			// Di chuyển tất cả files
			foreach (var file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
			{
				try
				{
					var relativePath = Path.GetRelativePath(sourceDir, file);
					var targetPath = Path.Combine(targetDir, relativePath);

					// Tạo thư mục đích nếu chưa tồn tại
					var targetFileDir = Path.GetDirectoryName(targetPath);
					if (!string.IsNullOrEmpty(targetFileDir) && !Directory.Exists(targetFileDir))
					{
						Directory.CreateDirectory(targetFileDir);
					}

					// Di chuyển file (ghi đè nếu đã tồn tại)
					if (File.Exists(targetPath))
					{
						File.Delete(targetPath);
					}

					File.Move(file, targetPath);
				}
				catch (Exception ex)
				{
					System.Diagnostics.Debug.WriteLine($"Error moving file {file}: {ex.Message}");
					// Nếu không move được, thử copy
					try
					{
						var relativePath = Path.GetRelativePath(sourceDir, file);
						var targetPath = Path.Combine(targetDir, relativePath);
						var targetFileDir = Path.GetDirectoryName(targetPath);

						if (!string.IsNullOrEmpty(targetFileDir) && !Directory.Exists(targetFileDir))
						{
							Directory.CreateDirectory(targetFileDir);
						}

						File.Copy(file, targetPath, overwrite: true);
					}
					catch (Exception copyEx)
					{
						System.Diagnostics.Debug.WriteLine($"Error copying file {file}: {copyEx.Message}");
					}
				}
			}
		}

		/// <summary>
		/// Giải nén archive (hỗ trợ cả RAR và ZIP)
		/// </summary>
		private void ExtractArchive(string archivePath, string extractPath)
		{
			// ✅ FIX: Đảm bảo thư mục đích tồn tại trước khi giải nén
			if (!Directory.Exists(extractPath))
			{
				Directory.CreateDirectory(extractPath);
			}

			var extension = Path.GetExtension(archivePath).ToLower();

			if (extension == ".zip")
			{
				// Use built-in ZipFile for .zip
				ZipFile.ExtractToDirectory(archivePath, extractPath, overwriteFiles: true);
			}
			else if (extension == ".rar")
			{
				// Use SharpCompress for .rar
				using var archive = ArchiveFactory.Open(archivePath);
				foreach (var entry in archive.Entries)
				{
					if (!entry.IsDirectory)
					{
						entry.WriteToDirectory(extractPath, new ExtractionOptions
						{
							ExtractFullPath = true,
							Overwrite = true
						});
					}
				}
			}
			else
			{
				throw new NotSupportedException($"Định dạng file không được hỗ trợ: {extension}");
			}
		}

		/// <summary>
		/// Trích xuất mã sinh viên từ tên folder
		/// </summary>
		private string ExtractStudentId(string folderName)
		{
			// Tìm pattern SE + số hoặc tương tự
			var match = System.Text.RegularExpressions.Regex.Match(folderName, @"(SE|HE|DE|CE|SA|HS|AI)\d+", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
			if (match.Success)
			{
				return match.Value.ToUpper();
			}

			// Nếu không tìm thấy, trả về tên folder
			return folderName;
		}

		/// <summary>
		/// Cleanup temp files
		/// </summary>
		public void Cleanup(ExamArchiveInfo info)
		{
			try
			{
				if (Directory.Exists(info.ExtractedRootPath))
				{
					Directory.Delete(info.ExtractedRootPath, recursive: true);
				}
			}
			catch
			{
				// Ignore cleanup errors
			}
		}
	}
}