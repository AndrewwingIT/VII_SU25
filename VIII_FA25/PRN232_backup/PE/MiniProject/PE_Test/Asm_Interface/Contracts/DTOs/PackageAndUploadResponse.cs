namespace Asm_Interface.Contracts.DTOs
{
    public class PackageAndUploadResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string DriveLink { get; set; } = string.Empty;
        public string PackageFilePath { get; set; } = string.Empty;
        public double FileSizeMB { get; set; }
    }
}
