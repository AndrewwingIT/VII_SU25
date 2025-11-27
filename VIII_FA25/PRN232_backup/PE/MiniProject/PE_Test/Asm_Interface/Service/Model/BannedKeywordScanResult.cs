namespace Service.Model
{
    public class BannedKeywordScanResult
    {
        public string BaseFolder { get; set; } = string.Empty;
        public List<string> AllCsFiles { get; set; } = new();
        public List<FileScanMatch> Matches { get; set; } = new();

        public bool HasAnyForbidden => Matches.Count > 0;
    }
}
