namespace Asm_Interface.Contracts.DTOs
{
    public class BannedWordDto
    {
        public string Word { get; set; } = string.Empty;
    }

    public class LoadBannedWordsRequest
    {
        public string FilePath { get; set; } = string.Empty;
    }

    public class LoadBannedWordsResponse
    {
        public List<string> BannedWords { get; set; } = new();
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
