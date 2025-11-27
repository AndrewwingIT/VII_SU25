using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Asm_Interface.Models;

namespace Asm_Interface.Services
{
	public class SolutionVerificationService
	{
		/// <summary>
		/// Kiểm tra và tạo comment cho solution name
		/// </summary>
		public string VerifySolutionName(string studentId, string solutionName, bool isSuspicious)
		{
			var comments = new List<string>();

			// 1. Kiểm tra solution name có chứa mã sinh viên không
			if (!string.IsNullOrWhiteSpace(studentId) && !string.IsNullOrWhiteSpace(solutionName))
			{
				// Lấy phần mã số từ studentId (VD: SE1733 -> 1733)
				var studentCode = ExtractStudentCode(studentId);

				if (!string.IsNullOrEmpty(studentCode))
				{
					// Kiểm tra xem solution có chứa mã sinh viên không
					if (!solutionName.Contains(studentCode, StringComparison.OrdinalIgnoreCase))
					{
						comments.Add($"Solution name không khớp với mã SV ({studentId})");
					}

					// Kiểm tra solution có chứa mã SV khác không
					var otherStudentCodes = ExtractAllStudentCodes(solutionName);
					var differentCodes = otherStudentCodes.Where(c => !c.Equals(studentCode, StringComparison.OrdinalIgnoreCase)).ToList();

					if (differentCodes.Any())
					{
						comments.Add($"Solution chứa mã SV khác: {string.Join(", ", differentCodes)}");
					}
				}
			}

			// 2. Kiểm tra các pattern nghi ngờ trong solution name
			var suspiciousPatterns = DetectSuspiciousPatterns(solutionName);
			if (suspiciousPatterns.Any())
			{
				comments.Add($"Phát hiện: {string.Join(", ", suspiciousPatterns)}");
			}

			// 3. Thêm cảnh báo nếu đã được đánh dấu suspicious
			if (isSuspicious && comments.Count == 0)
			{
				comments.Add("Cần kiểm tra thêm (số lượng project bất thường)");
			}

			return comments.Any() ? string.Join("; ", comments) : string.Empty;
		}

		/// <summary>
		/// Trích xuất mã số sinh viên (phần số sau SE/HE/DE...)
		/// </summary>
		private string ExtractStudentCode(string studentId)
		{
			var match = Regex.Match(studentId, @"(SE|HE|DE|CE|SA|HS|AI)(\d+)", RegexOptions.IgnoreCase);
			return match.Success ? match.Groups[2].Value : string.Empty;
		}

		/// <summary>
		/// Tìm tất cả mã sinh viên trong chuỗi
		/// </summary>
		private List<string> ExtractAllStudentCodes(string text)
		{
			var codes = new List<string>();
			if (string.IsNullOrWhiteSpace(text)) return codes;

			var matches = Regex.Matches(text, @"(SE|HE|DE|CE|SA|HS|AI)?(\d{6}|\d{5}|\d{4})", RegexOptions.IgnoreCase);
			foreach (Match match in matches)
			{
				codes.Add(match.Groups[2].Value);
			}

			return codes.Distinct().ToList();
		}

		/// <summary>
		/// Phát hiện các pattern nghi ngờ
		/// </summary>
		private List<string> DetectSuspiciousPatterns(string solutionName)
		{
			var patterns = new List<string>();
			if (string.IsNullOrWhiteSpace(solutionName)) return patterns;

			var lowerName = solutionName.ToLower();

			// Pattern 1: Chứa từ "copy", "clone", "backup"
			if (lowerName.Contains("copy") || lowerName.Contains("clone") || lowerName.Contains("backup"))
			{
				patterns.Add("tên chứa 'copy/clone/backup'");
			}

			// Pattern 2: Chứa nhiều dấu gạch dưới hoặc số liên tiếp
			if (Regex.IsMatch(solutionName, @"_{3,}"))
			{
				patterns.Add("format tên bất thường");
			}

			// Pattern 3: Chứa tên generic như "test", "demo", "sample"
			if (Regex.IsMatch(lowerName, @"\b(test|demo|sample|example)\b"))
			{
				patterns.Add("tên generic");
			}

			return patterns;
		}

		/// <summary>
		/// Xác minh toàn bộ danh sách submissions
		/// </summary>
		public void VerifyAllSubmissions(List<Submission> submissions)
		{
			foreach (var submission in submissions)
			{
				// Lấy solution name từ file name hoặc file path
				var solutionName = GetSolutionName(submission);

				var comment = VerifySolutionName(
					submission.StudentId,
					solutionName,
					submission.IsSuspicious
				);

				// Cập nhật comment vào submission
				if (!string.IsNullOrEmpty(comment))
				{
					submission.ViolationReason = string.IsNullOrWhiteSpace(submission.ViolationReason)
						? comment
						: $"{submission.ViolationReason}; {comment}";
				}
			}
		}

		/// <summary>
		/// Lấy solution name từ submission
		/// </summary>
		private string GetSolutionName(Submission submission)
		{
			// Ưu tiên lấy từ FileName
			if (!string.IsNullOrWhiteSpace(submission.FileName))
			{
				return System.IO.Path.GetFileNameWithoutExtension(submission.FileName);
			}

			// Fallback: lấy từ FilePath
			if (!string.IsNullOrWhiteSpace(submission.FilePath))
			{
				return System.IO.Path.GetFileName(submission.FilePath);
			}

			return string.Empty;
		}
	}
}