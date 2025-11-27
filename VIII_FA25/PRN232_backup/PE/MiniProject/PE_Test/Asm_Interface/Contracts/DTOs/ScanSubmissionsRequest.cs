namespace Asm_Interface.Contracts.DTOs
{
    public class ScanSubmissionsRequest
    {
        public string FolderPath { get; set; } = string.Empty;
        public List<string> BannedWords { get; set; } = new();
    }
}
