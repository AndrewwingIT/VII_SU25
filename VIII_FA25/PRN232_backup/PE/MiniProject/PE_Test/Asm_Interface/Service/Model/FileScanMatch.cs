namespace Service.Model
{
    public class FileScanMatch
    {
        public string FilePath { get; set; } = string.Empty;
        public List<string> MatchedKeywords { get; set; } = new();
    }
}
