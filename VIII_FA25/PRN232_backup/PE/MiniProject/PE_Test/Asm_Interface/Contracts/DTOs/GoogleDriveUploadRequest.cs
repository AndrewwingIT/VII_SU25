namespace Asm_Interface.Contracts.DTOs
{
    public class GoogleDriveUploadRequest
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }

    public class GoogleDriveUploadResponse
    {
        public string? FileId { get; set; }
        public string? WebViewLink { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class GoogleDriveInitResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
