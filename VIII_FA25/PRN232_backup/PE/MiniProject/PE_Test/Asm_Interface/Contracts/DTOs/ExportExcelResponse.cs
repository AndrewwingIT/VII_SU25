namespace Asm_Interface.Contracts.DTOs
{
    public class ExportExcelResponse
    {
        public string FilePath { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
