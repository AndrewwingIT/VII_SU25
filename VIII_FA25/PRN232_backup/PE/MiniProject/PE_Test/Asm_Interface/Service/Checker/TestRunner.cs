using System.Diagnostics;

namespace Service.Checker
{
    public class TestRunner
    {
        public static string RunTests(string projectPath)
        {
            if (!Directory.Exists(projectPath))
            {
                Console.Error.WriteLine($"Thư mục không tồn tại: {projectPath}");
                return string.Empty;
            }

            Console.WriteLine($"Đang chạy tests tại: {projectPath}");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "test --configuration Release --verbosity quiet --logger \"trx;LogFileName=testResults.trx\"",
                    WorkingDirectory = projectPath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            try
            {
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    Console.WriteLine("Tests passed");
                }
                else
                {
                    Console.WriteLine("Tests có lỗi hoặc failed");
                }

                return output;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Lỗi khi chạy tests: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
