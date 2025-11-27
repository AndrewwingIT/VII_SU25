using Service.Model;

namespace Service.Services
{
    public interface IBannedKeywordScanner
    {
        BannedKeywordScanResult ScanFolder(string folderPath, List<string> bannedKeywords);
    }
}
