namespace ASM_Apis.Models
{
    public class Submission
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public bool IsValid { get; set; } = true;
        public bool IsDuplicate { get; set; } = false;
        public bool HasBannedWords { get; set; } = false;
        public List<string> BannedWordsFound { get; set; } = new();
        public string ViolationReason { get; set; } = string.Empty;
        public string Status { get; set; } = "Valid";
        public string ContentHash { get; set; } = string.Empty;
        public string DuplicateWith { get; set; } = string.Empty;
    }
}
