using OfficeOpenXml;
using Asm_Interface.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Asm_Interface.Services
{
	/// <summary>
	/// Service để cập nhật comment vào file Excel marking sheet có sẵn
	/// </summary>
	public class ExcelCommentUpdaterService
	{
		private readonly SolutionVerificationService _verificationService;

		public ExcelCommentUpdaterService()
		{
			ExcelPackage.License.SetNonCommercialPersonal("Laazy");
			_verificationService = new SolutionVerificationService();
		}

		/// <summary>
		/// Cập nhật comment vào file Excel marking sheet
		/// </summary>
		/// <param name="excelFilePath">Đường dẫn file Excel marking sheet</param>
		/// <param name="submissions">Danh sách submissions đã quét</param>
		/// <returns>Đường dẫn file Excel đã cập nhật</returns>
		public string UpdateCommentsToExcel(string excelFilePath, List<Submission> submissions)
		{
			if (!File.Exists(excelFilePath))
			{
				throw new FileNotFoundException($"File Excel không tồn tại: {excelFilePath}");
			}

			var fileInfo = new FileInfo(excelFilePath);

			using (var package = new ExcelPackage(fileInfo))
			{
				// Tìm sheet "Marking_Sheet" hoặc sheet đầu tiên
				var worksheet = package.Workbook.Worksheets.FirstOrDefault(ws =>
					ws.Name.Contains("Marking", StringComparison.OrdinalIgnoreCase))
					?? package.Workbook.Worksheets.FirstOrDefault();

				if (worksheet == null)
				{
					throw new Exception("Không tìm thấy worksheet trong file Excel");
				}

				// Tìm vị trí các cột quan trọng
				var columnMapping = FindColumnMapping(worksheet);

				if (columnMapping.StudentIdColumn == -1 || columnMapping.CommentColumn == -1)
				{
					throw new Exception("Không tìm thấy cột 'Roll' hoặc 'Comment' trong file Excel");
				}

				// Cập nhật comment cho từng submission
				int updatedCount = UpdateComments(worksheet, columnMapping, submissions);

				// Lưu file
				package.Save();

				return excelFilePath;
			}
		}

		/// <summary>
		/// Tìm vị trí các cột trong Excel
		/// </summary>
		private ColumnMapping FindColumnMapping(ExcelWorksheet worksheet)
		{
			var mapping = new ColumnMapping();
			int headerRow = 1;
			int columns = worksheet.Dimension?.Columns ?? 0;

			// Tìm header row (dòng chứa "Roll", "Solution", "Comment")
			for (int row = 1; row <= 10; row++)
			{
				for (int col = 1; col <= columns; col++)
				{
					var cellValue = worksheet.Cells[row, col].Text?.Trim().ToLower() ?? "";

					if (cellValue == "roll")
					{
						mapping.StudentIdColumn = col;
						headerRow = row;
					}
					else if (cellValue == "solution")
					{
						mapping.SolutionColumn = col;
					}
					else if (cellValue == "comment")
					{
						mapping.CommentColumn = col;
					}
					else if (cellValue == "marker")
					{
						mapping.MarkerColumn = col;
					}
				}

				// Nếu đã tìm thấy cột Roll, dừng tìm kiếm
				if (mapping.StudentIdColumn != -1)
					break;
			}

			mapping.HeaderRow = headerRow;
			mapping.DataStartRow = headerRow + 1;

			return mapping;
		}

		/// <summary>
		/// Cập nhật comment cho từng dòng trong Excel
		/// </summary>
		private int UpdateComments(ExcelWorksheet worksheet, ColumnMapping mapping, List<Submission> submissions)
		{
			int updatedCount = 0;
			int lastRow = worksheet.Dimension?.Rows ?? 0;

			// Duyệt qua từng dòng dữ liệu
			for (int row = mapping.DataStartRow; row <= lastRow; row++)
			{
				// Lấy mã sinh viên từ cột Roll
				var studentIdInExcel = worksheet.Cells[row, mapping.StudentIdColumn].Text?.Trim() ?? "";

				if (string.IsNullOrWhiteSpace(studentIdInExcel))
					continue;

				// Tìm submission tương ứng
				var submission = submissions.FirstOrDefault(s =>
					s.StudentId.Equals(studentIdInExcel, StringComparison.OrdinalIgnoreCase));

				if (submission == null)
					continue;

				// Lấy solution name từ Excel
				string solutionNameInExcel = "";
				if (mapping.SolutionColumn != -1)
				{
					solutionNameInExcel = worksheet.Cells[row, mapping.SolutionColumn].Text?.Trim() ?? "";
				}

				// Tạo comment từ kết quả quét
				var comment = GenerateComment(submission, solutionNameInExcel);

				if (!string.IsNullOrEmpty(comment))
				{
					// Ghi comment vào cột Comment
					var commentCell = worksheet.Cells[row, mapping.CommentColumn];
					commentCell.Value = comment;

					// Highlight đỏ đậm cho trường hợp không nộp source code
					if (!submission.HasSourceCode)
					{
						commentCell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
						commentCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 0, 0)); // Đỏ đậm
						commentCell.Style.Font.Color.SetColor(System.Drawing.Color.White); // Chữ trắng
						commentCell.Style.Font.Bold = true;
					}

					// Highlight màu vàng cho các trường hợp vi phạm/khả nghi
					if (!submission.IsValid || submission.IsSuspicious)
					{
						commentCell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;

						if (!submission.IsValid)
						{
							// Đỏ nhạt cho vi phạm
							commentCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 199, 206));
						}
						else if (submission.IsSuspicious)
						{
							// Vàng cho khả nghi
							commentCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Yellow);
						}
					}

					updatedCount++;
				}
			}

			// Auto-fit comment column
			worksheet.Column(mapping.CommentColumn).AutoFit();

			return updatedCount;
		}

		/// <summary>
		/// Tạo comment từ submission
		/// </summary>
		private string GenerateComment(Submission submission, string solutionNameInExcel)
		{
			var comments = new List<string>();

			// Kiểm tra không nộp source code (ưu tiên cao nhất)
			if (!submission.HasSourceCode)
			{
				comments.Add("KHÔNG NỘP SOURCE CODE (không tìm thấy file .sln)");
				// Không cần kiểm tra các vi phạm khác
				return string.Join("; ", comments);
			}

			// 1. Vi phạm từ cấm
			if (submission.HasBannedWords && submission.BannedWordsFound.Any())
			{
				comments.Add($"Chứa từ cấm: {string.Join(", ", submission.BannedWordsFound)}");
			}

			// 2. Verify solution name
			if (!string.IsNullOrWhiteSpace(solutionNameInExcel))
			{
				var solutionComment = _verificationService.VerifySolutionName(
					submission.StudentId,
					solutionNameInExcel,
					submission.IsSuspicious
				);

				if (!string.IsNullOrEmpty(solutionComment))
				{
					comments.Add(solutionComment);
				}
			}

			// 3. Vi phạm build
			if (!submission.IsValid && submission.ViolationReason.Contains("Build thất bại"))
			{
				comments.Add("Build thất bại");
			}

			// 4. Vi phạm mô hình 3 lớp
			if (submission.ViolationReason.Contains("Mô hình 3 lớp"))
			{
				var modelMatch = System.Text.RegularExpressions.Regex.Match(
					submission.ViolationReason,
					@"Mô hình 3 lớp: hiện tại (\d+) lớp"
				);

				if (modelMatch.Success)
				{
					var layerCount = modelMatch.Groups[1].Value;
					comments.Add($"Mô hình 3 lớp: hiện tại {layerCount} lớp (khả nghi)");
				}
			}

			return string.Join("; ", comments);
		}

		/// <summary>
		/// Class để lưu vị trí các cột trong Excel
		/// </summary>
		private class ColumnMapping
		{
			public int HeaderRow { get; set; } = 1;
			public int DataStartRow { get; set; } = 2;
			public int StudentIdColumn { get; set; } = -1;  // Cột "Roll"
			public int SolutionColumn { get; set; } = -1;   // Cột "Solution"
			public int CommentColumn { get; set; } = -1;    // Cột "Comment"
			public int MarkerColumn { get; set; } = -1;     // Cột "Marker"
		}
	}
}