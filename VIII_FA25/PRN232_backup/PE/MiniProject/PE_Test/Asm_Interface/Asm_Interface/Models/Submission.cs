namespace Asm_Interface.Models
{
    public class Submission
    {
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public bool HasSourceCode { get; set; } = true; // Mặc định là có
        public bool IsDuplicate { get; set; }
        public bool HasBannedWords { get; set; }
        public bool IsValid { get; set; } = true;
        public bool IsSuspicious { get; set; }
        public string ViolationReason { get; set; } = string.Empty;
        public string DuplicateWith { get; set; } = string.Empty;
        public string ContentHash { get; set; } = string.Empty;
        public List<string> BannedWordsFound { get; set; } = new List<string>();
        // Naming template info (optional)
        public string ExpectedName { get; set; } = string.Empty;
        public List<string> ActualNames { get; set; } = new List<string>();

        public string Status
        {
            get
            {
                if (!HasSourceCode)
                    return "Không nộp source"; // Trạng thái đặc biệt khi không có source code
                           
                // Thứ tự ưu tiên hiển thị trạng thái
                if (HasBannedWords)
                    return "Vi phạm"; // Từ cấm luôn coi là vi phạm
                if (!IsValid)
                    return "Vi phạm"; // Vi phạm mô hình (hoặc các lỗi logic khác)
                if (IsDuplicate)
                    return "Trùng lặp";
                if (IsSuspicious)
                    return "Khả nghi"; // Build thất bại / quá nhiều project / các dấu hiệu bất thường
                return "Hợp lệ";
            }
        }
    }
}
