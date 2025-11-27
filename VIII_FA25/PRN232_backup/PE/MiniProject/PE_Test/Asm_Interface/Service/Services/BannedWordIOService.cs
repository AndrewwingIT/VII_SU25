using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;

namespace Service.Services
{
    public class BannedWordIOService
    {
        private static readonly string[] CommentPrefixes = new[] { "#", "//" };

        public List<string> LoadWordsFromFile(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            return ext switch
            {
                ".txt" => LoadFromTxt(filePath),
                ".xlsx" => LoadFromExcel(filePath),
                ".docx" => LoadFromDocx(filePath),
                _ => LoadFromTxt(filePath)
            };
        }

        private List<string> LoadFromTxt(string path)
        {
            var lines = File.ReadAllLines(path);
            return NormalizeLines(lines);
        }

        private List<string> LoadFromExcel(string path)
        {
            var list = new List<string>();
            using var package = new ExcelPackage(new FileInfo(path));
            var sheet = package.Workbook.Worksheets.FirstOrDefault();
            if (sheet == null) return list;
            var rows = sheet.Dimension?.Rows ?? 0;
            for (int r = 1; r <= rows; r++)
            {
                var val = sheet.Cells[r, 1].Text?.Trim();
                if (!string.IsNullOrWhiteSpace(val)) list.Add(val);
            }
            return NormalizeLines(list);
        }

        private List<string> LoadFromDocx(string path)
        {
            var list = new List<string>();
            using var doc = WordprocessingDocument.Open(path, false);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return list;
            foreach (var para in body.Elements<Paragraph>())
            {
                var text = para.InnerText?.Trim();
                if (!string.IsNullOrWhiteSpace(text)) list.Add(text);
            }
            return NormalizeLines(list);
        }

        private List<string> NormalizeLines(IEnumerable<string> lines)
        {
            return lines
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Where(l => !CommentPrefixes.Any(p => l.StartsWith(p)))
                .Select(l => l.ToLowerInvariant())
                .Distinct()
                .ToList();
        }

        public void CreateSampleTxt(string path)
        {
            var lines = new List<string>();
            lines.Add(SampleHeader());
            lines.AddRange(SampleNamingHelpLines());
            lines.AddRange(SampleWords());
            var content = string.Join("\n", lines);
            File.WriteAllText(path, content);
        }

        public void CreateSampleExcel(string path)
        {
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("BannedWords");
            int row = 1;
            sheet.Cells[row++, 1].Value = SampleHeader();
            foreach (var help in SampleNamingHelpLines())
            {
                sheet.Cells[row++, 1].Value = help;
            }
            var words = SampleWords().ToList();
            foreach (var w in words)
            {
                sheet.Cells[row++, 1].Value = w;
            }
            package.SaveAs(new FileInfo(path));
        }

        public void CreateSampleDocx(string path)
        {
            using var doc = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body!;

            void AddParagraph(string text)
            {
                var para = new Paragraph(new Run(new Text(text)));
                body.AppendChild(para);
            }

            AddParagraph(SampleHeader());
            foreach (var help in SampleNamingHelpLines())
            {
                AddParagraph(help);
            }
            foreach (var w in SampleWords())
            {
                AddParagraph(w);
            }
            mainPart.Document.Save();
        }

        private string SampleHeader()
        {
            return "# HƯỚNG DẪN: Mỗi dòng một từ cấm. Dòng bắt đầu bằng # hoặc // sẽ bị bỏ qua khi import. Không viết trùng. Ví dụ:";
        }

        private IEnumerable<string> SampleWords()
        {
            return new[] { "cheat", "copy", "chatgpt", "stackoverflow" };
        }

        private IEnumerable<string> SampleNamingHelpLines()
        {
            return new[]
            {
                "# HƯỚNG DẪN KIỂM TRA TÊN (KHÔNG NHẬP NHỮNG DÒNG NÀY)",
                "# Token: {ID6} = Mã SV (VD: SE123456), {NAME} = Tên SV chuẩn hóa (bỏ dấu, không khoảng trắng)",
                "# Ký tự '#' đại diện cho MỘT chữ số (### = đúng 3 chữ số), hệ thống chỉ kiểm tra có phải là 1 số hay không tại kí tự '#'",
                "# Ví dụ mẫu: PE_PRN23#_FA25_{ID6}_{NAME}_BE",
                "# Nếu muốn khớp đúng tên solution (.sln) hoặc project (.csproj), hãy thêm phần mở rộng vào mẫu"
            };
        }
    }
}
