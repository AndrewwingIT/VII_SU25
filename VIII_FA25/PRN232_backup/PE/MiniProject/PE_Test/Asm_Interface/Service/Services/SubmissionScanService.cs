using Service.Model;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Service.Services
{
    public class SubmissionScanService
    {
        public List<SubmissionResult> ScanSubmissions(string folderPath, List<string> bannedWords)
        {
            var submissions = new List<SubmissionResult>();

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
            }

            var supportedExtensions = new[] { ".txt", ".cs", ".java", ".cpp", ".c", ".py", ".js", ".html", ".css", ".doc", ".docx" };

            var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(f => supportedExtensions.Contains(Path.GetExtension(f).ToLower()))
                .ToList();

            foreach (var file in files)
            {
                var submission = new SubmissionResult
                {
                    FilePath = file,
                    FileName = Path.GetFileName(file),
                    StudentId = ExtractStudentId(Path.GetFileName(file)),
                    StudentName = ExtractStudentName(Path.GetFileName(file))
                };

                try
                {
                    string content = File.ReadAllText(file, Encoding.UTF8);
                    submission.ContentHash = CalculateHash(content);
                    CheckBannedWords(submission, content, bannedWords);
                }
                catch (Exception ex)
                {
                    submission.IsValid = false;
                    submission.ViolationReason = $"Lỗi đọc file: {ex.Message}";
                }

                submissions.Add(submission);
            }

            CheckDuplicates(submissions);
            return submissions;
        }

        private string ExtractStudentId(string fileName)
        {
            var parts = fileName.Split('_', '-');
            if (parts.Length > 0)
            {
                var firstPart = parts[0].Trim();
                if (firstPart.Length >= 6 && char.IsLetter(firstPart[0]))
                {
                    return firstPart;
                }
            }
            return "UNKNOWN";
        }

        private string ExtractStudentName(string fileName)
        {
            var parts = fileName.Split('_', '-');
            if (parts.Length > 1)
            {
                var namePart = Path.GetFileNameWithoutExtension(string.Join("_", parts.Skip(1)));
                return namePart.Trim();
            }
            return "Unknown";
        }

        private string CalculateHash(string content)
        {
            var normalized = new string(content.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLower();
            
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(normalized);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private void CheckBannedWords(SubmissionResult submission, string content, List<string> bannedWords)
        {
            var contentLower = content.ToLower();
            var foundWords = new List<string>();

            foreach (var word in bannedWords)
            {
                if (contentLower.Contains(word.ToLower()))
                {
                    foundWords.Add(word);
                }
            }

            if (foundWords.Any())
            {
                submission.HasBannedWords = true;
                submission.BannedWordsFound = foundWords;
                submission.ViolationReason = $"Chứa từ cấm: {string.Join(", ", foundWords)}";
            }
        }

        private void CheckDuplicates(List<SubmissionResult> submissions)
        {
            var hashGroups = submissions
                .GroupBy(s => s.ContentHash)
                .Where(g => g.Count() > 1);

            foreach (var group in hashGroups)
            {
                var duplicates = group.ToList();
                for (int i = 0; i < duplicates.Count; i++)
                {
                    duplicates[i].IsDuplicate = true;
                    var others = duplicates.Where((s, idx) => idx != i).Select(s => s.StudentId);
                    duplicates[i].DuplicateWith = string.Join(", ", others);
                }
            }
        }
    }
}
