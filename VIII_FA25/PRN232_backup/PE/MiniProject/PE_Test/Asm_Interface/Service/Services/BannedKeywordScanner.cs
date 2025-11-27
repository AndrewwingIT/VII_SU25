using Service.Checker;
using Service.Model;

namespace Service.Services
{
    public class BannedKeywordScanner : IBannedKeywordScanner
    {
        public BannedKeywordScanResult ScanFolder(string folderPath, List<string> bannedKeywords)
        {
            var result = new BannedKeywordScanResult
            {
                BaseFolder = folderPath
            };

            if (!Directory.Exists(folderPath))
            {
                return result; // empty result
            }

            result.AllCsFiles = Directory.GetFiles(folderPath, "*.cs", SearchOption.AllDirectories).ToList();
            var matches = FileScanner.FindForbiddenKeywordMatches(folderPath, bannedKeywords);
            result.Matches = matches.ToList();
            return result;
        }
    }
}
