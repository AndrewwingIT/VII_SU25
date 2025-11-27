namespace Service.Checker
{
    public class FileScanner
    {
        public static IEnumerable<Service.Model.FileScanMatch> FindForbiddenKeywordMatches(string folderPath, List<string> forbiddenKeywords)
        {
            if (!Directory.Exists(folderPath))
            {
                Console.Error.WriteLine($"Thư mục không tồn tại: {folderPath}");
                return Enumerable.Empty<Service.Model.FileScanMatch>();
            }

            var csFiles = Directory.GetFiles(folderPath, "*.cs", SearchOption.AllDirectories);
            if (forbiddenKeywords == null || forbiddenKeywords.Count == 0 || csFiles.Length == 0)
            {
                return Enumerable.Empty<Service.Model.FileScanMatch>();
            }

            var loweredKeywords = forbiddenKeywords
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Select(k => k.Trim().ToLowerInvariant())
                .Distinct()
                .ToArray();

            var bag = new System.Collections.Concurrent.ConcurrentBag<Service.Model.FileScanMatch>();
            var options = new System.Threading.Tasks.ParallelOptions
            {
                MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1)
            };

            System.Threading.Tasks.Parallel.ForEach(csFiles, options, file =>
            {
                try
                {
                    var content = File.ReadAllText(file);
                    var contentLower = content.ToLowerInvariant();
                    var found = new List<string>();

                    foreach (var keyword in loweredKeywords)
                    {
                        if (contentLower.Contains(keyword))
                        {
                            found.Add(keyword);
                        }
                    }

                    if (found.Count > 0)
                    {
                        bag.Add(new Service.Model.FileScanMatch
                        {
                            FilePath = file,
                            MatchedKeywords = found
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Không đọc được file {file}: {ex.Message}");
                }
            });

            return bag;
        }

        public static bool ContainsForbiddenKeyword(string folderPath, List<string> forbiddenKeywords)
            => FindForbiddenKeywordMatches(folderPath, forbiddenKeywords).Any();

        public static int CountCsFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return 0;
            return Directory.GetFiles(folderPath, "*.cs", SearchOption.AllDirectories).Length;
        }
    }
}
