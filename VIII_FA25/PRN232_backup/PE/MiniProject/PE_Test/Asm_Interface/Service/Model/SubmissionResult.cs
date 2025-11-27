namespace Service.Model
{
    public class SubmissionResult
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public bool IsValid { get; set; } = true;
        public bool IsDuplicate { get; set; } = false;
        public bool HasBannedWords { get; set; } = false;
        public bool HasSourceCode { get; set; } = true;
        public List<string> BannedWordsFound { get; set; } = new();
        public string ViolationReason { get; set; } = string.Empty;
        public string Status { get; set; } = "Valid";
        public string ContentHash { get; set; } = string.Empty;
        public string DuplicateWith { get; set; } = string.Empty;
        
        // Legacy fields
        public bool HasForbiddenKeyword { get; set; }
        public bool BuildSuccess { get; set; }
        public Dictionary<string, string> QuestionResults { get; set; } = new();
        public double TotalScore { get; set; }
        public bool IsSuspicious { get; set; } = false;
    }

}
