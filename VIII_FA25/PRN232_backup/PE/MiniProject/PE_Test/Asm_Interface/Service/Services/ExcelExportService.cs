using OfficeOpenXml;
using Service.Model;
using System.IO;

namespace Service.Services
{
    public class ExcelExportService
    {
        public string ExportValidSubmissions(List<SubmissionResult> submissions, string outputPath)
        {
            var validSubmissions = submissions.Where(s => s.IsValid && !s.IsDuplicate).ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Valid Submissions");

                worksheet.Cells[1, 1].Value = "STT";
                worksheet.Cells[1, 2].Value = "Mã sinh viên";
                worksheet.Cells[1, 3].Value = "Tên sinh viên";
                worksheet.Cells[1, 4].Value = "Tên file";
                worksheet.Cells[1, 5].Value = "Đường dẫn";
                worksheet.Cells[1, 6].Value = "Trạng thái";
                worksheet.Cells[1, 7].Value = "Ghi chú";

                using (var range = worksheet.Cells[1, 1, 1, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                    range.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }

                int row = 2;
                int stt = 1;
                foreach (var submission in validSubmissions)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = submission.StudentId;
                    worksheet.Cells[row, 3].Value = submission.StudentName;
                    worksheet.Cells[row, 4].Value = submission.FileName;
                    worksheet.Cells[row, 5].Value = submission.FilePath;
                    worksheet.Cells[row, 6].Value = submission.Status;
                    worksheet.Cells[row, 7].Value = submission.HasBannedWords ? 
                        $"Cảnh báo: {string.Join(", ", submission.BannedWordsFound)}" : "";

                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                var summarySheet = package.Workbook.Worksheets.Add("Summary");
                summarySheet.Cells[1, 1].Value = "Tổng số bài nộp:";
                summarySheet.Cells[1, 2].Value = submissions.Count;
                
                summarySheet.Cells[2, 1].Value = "Bài hợp lệ:";
                summarySheet.Cells[2, 2].Value = validSubmissions.Count;
                
                summarySheet.Cells[3, 1].Value = "Bài trùng lặp:";
                summarySheet.Cells[3, 2].Value = submissions.Count(s => s.IsDuplicate);
                
                summarySheet.Cells[4, 1].Value = "Bài vi phạm:";
                summarySheet.Cells[4, 2].Value = submissions.Count(s => !s.IsValid);
                
                summarySheet.Cells[5, 1].Value = "Bài có từ cấm:";
                summarySheet.Cells[5, 2].Value = submissions.Count(s => s.HasBannedWords);

                summarySheet.Cells[1, 1, 5, 1].Style.Font.Bold = true;
                summarySheet.Columns[1].AutoFit();
                summarySheet.Columns[2].AutoFit();

                var fileInfo = new FileInfo(outputPath);
                package.SaveAs(fileInfo);

                return outputPath;
            }
        }

        public string ExportAllSubmissions(List<SubmissionResult> submissions, string outputPath)
        {
            using (var package = new ExcelPackage())
            {
                var allSheet = package.Workbook.Worksheets.Add("All Submissions");
                AddSubmissionsToSheet(allSheet, submissions, "Tất cả bài nộp");

                var validSheet = package.Workbook.Worksheets.Add("Valid");
                var validSubmissions = submissions.Where(s => s.IsValid && !s.IsDuplicate).ToList();
                AddSubmissionsToSheet(validSheet, validSubmissions, "Bài hợp lệ");

                var duplicateSheet = package.Workbook.Worksheets.Add("Duplicates");
                var duplicateSubmissions = submissions.Where(s => s.IsDuplicate).ToList();
                AddSubmissionsToSheet(duplicateSheet, duplicateSubmissions, "Bài trùng lặp");

                var violationSheet = package.Workbook.Worksheets.Add("Violations");
                var violationSubmissions = submissions.Where(s => !s.IsValid).ToList();
                AddSubmissionsToSheet(violationSheet, violationSubmissions, "Bài vi phạm");

                var summarySheet = package.Workbook.Worksheets.Add("Summary");
                AddSummarySheet(summarySheet, submissions);

                var fileInfo = new FileInfo(outputPath);
                package.SaveAs(fileInfo);

                return outputPath;
            }
        }

        private void AddSubmissionsToSheet(ExcelWorksheet worksheet, List<SubmissionResult> submissions, string title)
        {
            worksheet.Cells[1, 1].Value = "STT";
            worksheet.Cells[1, 2].Value = "Mã SV";
            worksheet.Cells[1, 3].Value = "Tên SV";
            worksheet.Cells[1, 4].Value = "Tên file";
            worksheet.Cells[1, 5].Value = "Solution";
            worksheet.Cells[1, 6].Value = "Trạng thái";
            worksheet.Cells[1, 7].Value = "Vi phạm";
            worksheet.Cells[1, 8].Value = "Comment";

            using (var range = worksheet.Cells[1, 1, 1, 8])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                range.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
            }

            int row = 2;
            int stt = 1;
            foreach (var submission in submissions)
            {
                worksheet.Cells[row, 1].Value = stt++;
                worksheet.Cells[row, 2].Value = submission.StudentId;
                worksheet.Cells[row, 3].Value = submission.StudentName;
                worksheet.Cells[row, 4].Value = submission.FileName;

                var solutionName = !string.IsNullOrWhiteSpace(submission.FileName)
                    ? Path.GetFileNameWithoutExtension(submission.FileName)
                    : Path.GetFileName(submission.FilePath);
                worksheet.Cells[row, 5].Value = solutionName;

                worksheet.Cells[row, 6].Value = submission.Status;
                worksheet.Cells[row, 7].Value = submission.ViolationReason;

                var commentCell = worksheet.Cells[row, 8];
                if (submission.IsSuspicious || !string.IsNullOrEmpty(submission.ViolationReason))
                {
                    commentCell.Value = submission.ViolationReason;

                    if (submission.IsSuspicious)
                    {
                        commentCell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        commentCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Yellow);
                    }
                }

                row++;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        }

        private void AddSummarySheet(ExcelWorksheet worksheet, List<SubmissionResult> submissions)
        {
            worksheet.Cells[1, 1].Value = "BÁO CÁO TỔNG KẾT";
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 14;

            int row = 3;
            worksheet.Cells[row, 1].Value = "Tổng số bài nộp:";
            worksheet.Cells[row++, 2].Value = submissions.Count;

            worksheet.Cells[row, 1].Value = "Bài hợp lệ:";
            worksheet.Cells[row++, 2].Value = submissions.Count(s => s.IsValid && !s.IsDuplicate);

            worksheet.Cells[row, 1].Value = "Bài trùng lặp:";
            worksheet.Cells[row++, 2].Value = submissions.Count(s => s.IsDuplicate);

            worksheet.Cells[row, 1].Value = "Bài vi phạm:";
            worksheet.Cells[row++, 2].Value = submissions.Count(s => !s.IsValid);

            worksheet.Cells[row, 1].Value = "Bài có từ cấm:";
            worksheet.Cells[row++, 2].Value = submissions.Count(s => s.HasBannedWords);

            worksheet.Column(1).Width = 25;
            worksheet.Column(2).Width = 15;
        }
    }
}
