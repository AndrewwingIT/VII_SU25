using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Asm_Interface.Models;

namespace Asm_Interface.Services
{
	/// <summary>
	/// Service để đóng gói bài thi hợp lệ cùng file Excel để upload
	/// </summary>
	public class ExamPackagingService
	{
		private readonly CompressionService _compressionService;

		public ExamPackagingService()
		{
			_compressionService = new CompressionService();
		}

		/// <summary>
		/// Đóng gói tất cả bài thi hợp lệ và file Excel vào một ZIP duy nhất
		/// </summary>
		/// <param name="examArchive">Thông tin exam archive</param>
		/// <param name="validSubmissions">Danh sách bài hợp lệ</param>
		/// <param name="progress">Progress reporter</param>
		/// <returns>Đường dẫn file ZIP đã tạo</returns>
		public async Task<string> PackageValidSubmissionsWithExcel(
			ExamArchiveInfo examArchive,
			List<Submission> validSubmissions,
			IProgress<(int current, int total, string message)>? progress = null)
		{
			if (examArchive == null)
				throw new ArgumentNullException(nameof(examArchive));

			// 1) Tạo thư mục tạm để đóng gói
			var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
			var packageName = $"{examArchive.ExamName}_ValidSubmissions_{timestamp}";
			var tempPackageFolder = Path.Combine(Path.GetTempPath(), packageName);
			Directory.CreateDirectory(tempPackageFolder);

			try
			{
				int totalSteps = validSubmissions.Count + 1; // +1 cho Excel
				int currentStep = 0;

				// 2) Tạo folder chứa bài làm hợp lệ
				var submissionsFolder = Path.Combine(tempPackageFolder, "ValidSubmissions");
				Directory.CreateDirectory(submissionsFolder);

				// 3) Copy các bài làm hợp lệ (giữ nguyên cấu trúc thư mục)
				await Task.Run(() =>
				{
					foreach (var submission in validSubmissions)
					{
						currentStep++;
						progress?.Report((currentStep, totalSteps,
							$"Đóng gói bài của {submission.StudentId}..."));

						try
						{
							// Tìm student info tương ứng
							var studentInfo = examArchive.Students.FirstOrDefault(s =>
								s.StudentId.Equals(submission.StudentId, StringComparison.OrdinalIgnoreCase));

							if (studentInfo != null && !string.IsNullOrEmpty(studentInfo.SolutionZipPath))
							{
								// Tạo thư mục cho sinh viên
								var studentFolder = Path.Combine(submissionsFolder, submission.StudentId);
								Directory.CreateDirectory(studentFolder);

								// Copy file solution.zip gốc
								var destZipPath = Path.Combine(studentFolder, Path.GetFileName(studentInfo.SolutionZipPath));
								File.Copy(studentInfo.SolutionZipPath, destZipPath, true);
							}
						}
						catch (Exception ex)
						{
							// Log error nhưng tiếp tục với các bài khác
							progress?.Report((currentStep, totalSteps,
								$"Lỗi khi copy bài của {submission.StudentId}: {ex.Message}"));
						}
					}
				});

				// 4) Copy file Excel marking sheet (nếu có)
				if (!string.IsNullOrEmpty(examArchive.ExcelFilePath) &&
					File.Exists(examArchive.ExcelFilePath))
				{
					currentStep++;
					progress?.Report((currentStep, totalSteps, "Đang thêm file Excel..."));

					var excelDestPath = Path.Combine(tempPackageFolder, Path.GetFileName(examArchive.ExcelFilePath));
					File.Copy(examArchive.ExcelFilePath, excelDestPath, true);
				}

				// 5) Thêm file README.txt với thông tin tổng hợp
				await CreateReadmeFile(tempPackageFolder, examArchive, validSubmissions);

				// 6) Nén toàn bộ package
				progress?.Report((totalSteps, totalSteps, "Đang nén package..."));
				var zipPath = Path.Combine(Path.GetTempPath(), $"{packageName}.zip");
				await Task.Run(() => _compressionService.CompressFolder(tempPackageFolder, zipPath));

				return zipPath;
			}
			finally
			{
				// Cleanup temp folder
				try
				{
					if (Directory.Exists(tempPackageFolder))
						Directory.Delete(tempPackageFolder, true);
				}
				catch { }
			}
		}

		/// <summary>
		/// Tạo file README với thông tin tổng hợp
		/// </summary>
		private async Task CreateReadmeFile(
			string packageFolder,
			ExamArchiveInfo examArchive,
			List<Submission> validSubmissions)
		{
			var readmePath = Path.Combine(packageFolder, "README.txt");
			var lines = new List<string>
			{
				"=".PadRight(80, '='),
				$"BÁO CÁO BÀI THI: {examArchive.ExamName}",
				"=".PadRight(80, '='),
				"",
				$"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm:ss}",
				"",
				"THỐNG KÊ:",
				$"  - Tổng số sinh viên nộp bài: {examArchive.TotalStudents}",
				$"  - Số bài HỢP LỆ (trong package này): {validSubmissions.Count}",
				$"  - Số bài VI PHẠM: {examArchive.TotalStudents - validSubmissions.Count}",
				"",
				"CẤU TRÚC PACKAGE:",
				"  /ValidSubmissions/        - Thư mục chứa bài làm hợp lệ",
				"    /[StudentID]/           - Thư mục riêng của từng sinh viên",
				"      solution.zip          - File bài làm gốc",
				$"  /{Path.GetFileName(examArchive.ExcelFilePath)} - File Excel marking sheet (đã cập nhật comment)",
				"  /README.txt              - File này",
				"",
				"DANH SÁCH SINH VIÊN HỢP LỆ:",
				"----------------------------------------"
			};

			foreach (var submission in validSubmissions.OrderBy(s => s.StudentId))
			{
				lines.Add($"  {submission.StudentId,-12} - {submission.StudentName}");
			}

			lines.Add("");
			lines.Add("=".PadRight(80, '='));
			lines.Add("Lưu ý: File Excel đã được cập nhật comment cho tất cả bài làm (cả hợp lệ và vi phạm)");
			lines.Add("=".PadRight(80, '='));

			await File.WriteAllLinesAsync(readmePath, lines);
		}
	}
}