using System.Diagnostics;

namespace Service.Checker
{
    public class BuildChecker
    {
        public static bool TryBuild(string projectPath)
        {
            if (!Directory.Exists(projectPath))
            {
                Console.Error.WriteLine($"Thư mục không tồn tại: {projectPath}");
                return false;
            }

            Console.WriteLine($"Đang build project tại: {projectPath}");

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "build --configuration Release --verbosity quiet",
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
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                bool success = process.ExitCode == 0;

                if (success)
                {
                    Console.WriteLine("Build thành công");
                }
                else
                {
                    Console.WriteLine("Build thất bại:");
                    if (!string.IsNullOrWhiteSpace(error))
                        Console.WriteLine(error);
                }

                return success;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Lỗi khi build: {ex.Message}");
                return false;
            }
        }

        public static void Clean(string projectPath)
        {
            if (!Directory.Exists(projectPath))
            {
                return;
            }

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "clean --verbosity quiet",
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
                process.WaitForExit();
            }
            catch
            {
                // ignore clean failures
            }

            // Deep cleanup bin/obj (Debug/Release) to avoid size bloat
            try
            {
                foreach (var dir in Directory.EnumerateDirectories(projectPath, "*", SearchOption.AllDirectories))
                {
                    var name = Path.GetFileName(dir)?.ToLowerInvariant();
                    if (name == "bin" || name == "obj")
                    {
                        try { Directory.Delete(dir, true); } catch { /* ignore */ }
                    }
                }
            }
            catch { /* ignore */ }
        }
    }
}
