using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Asm_Interface.Models;

namespace Asm_Interface.Services
{
    public class GitHubService
    {
        /// <summary>
        /// Create a new GitHub repository and push all valid submissions
        /// </summary>
        public async Task<string> CreateRepoAndPushSubmissions(
            string examName,
            List<Submission> validSubmissions,
            ExamArchiveInfo examArchive,
            IProgress<string>? progress = null)
        {
            try
            {
                // Sanitize repo name
                var repoName = SanitizeRepoName(examName);
                progress?.Report($"Đang chuẩn bị tạo repository: {repoName}");

                // Create temp folder for git repo in C:\Temp (shorter path to avoid Windows 260 char limit)
                var tempRepoPath = Path.Combine(@"C:\Temp", $"GitRepo_{DateTime.Now:yyyyMMdd_HHmmss}");
                if (Directory.Exists(tempRepoPath))
                    Directory.Delete(tempRepoPath, true);
                Directory.CreateDirectory(tempRepoPath);
                progress?.Report($"Đã tạo thư mục tạm: {tempRepoPath}");

                try
                {
                    // Initialize git repository
                    progress?.Report("Đang khởi tạo Git repository...");
                    await RunGitCommand(tempRepoPath, "init");
                    progress?.Report("Đang tạo branch main...");
                    await RunGitCommand(tempRepoPath, "branch -M main");

                    // Copy all student projects to repository (parallel for speed)
                    progress?.Report("Đang copy bài làm của sinh viên...");
                    var submissionsFolder = Path.Combine(tempRepoPath, "submissions");
                    Directory.CreateDirectory(submissionsFolder);

                    int copied = 0;
                    var copyLock = new object();
                    
                    await Task.Run(() => 
                    {
                        Parallel.ForEach(validSubmissions, new ParallelOptions { MaxDegreeOfParallelism = 4 }, submission =>
                        {
                            var studentFolder = Path.Combine(submissionsFolder, $"{submission.StudentId}_{submission.StudentName}");
                            Directory.CreateDirectory(studentFolder);

                            try
                            {
                                // Check if FilePath is a directory or file
                                if (Directory.Exists(submission.FilePath))
                                {
                                    // Copy entire project directory
                                    CopyDirectory(submission.FilePath, studentFolder);
                                }
                                else if (File.Exists(submission.FilePath))
                                {
                                    // Copy single file
                                    var destFile = Path.Combine(studentFolder, submission.FileName);
                                    File.Copy(submission.FilePath, destFile, true);
                                }
                                
                                lock (copyLock)
                                {
                                    copied++;
                                    if (copied % 10 == 0 || copied == validSubmissions.Count)
                                        progress?.Report($"Đã copy {copied}/{validSubmissions.Count} bài làm");
                                }
                            }
                            catch (Exception ex)
                            {
                                progress?.Report($"⚠ Lỗi copy {submission.StudentId}: {ex.Message}");
                            }
                        });
                    });
                    progress?.Report($"✓ Đã copy {copied} bài làm");

                    // CRITICAL: Clean up bin/obj/.vs folders before adding to git (parallel)
                    progress?.Report("Đang xóa bin/obj/.vs folders...");
                    await Task.Run(() =>
                    {
                        var foldersToDelete = new[] { "bin", "obj", ".vs", "packages" };
                        Parallel.ForEach(foldersToDelete, folder =>
                        {
                            var foundDirs = Directory.GetDirectories(submissionsFolder, folder, SearchOption.AllDirectories);
                            Parallel.ForEach(foundDirs, dir =>
                            {
                                try { Directory.Delete(dir, true); } catch { }
                            });
                        });
                    });
                    progress?.Report("✓ Đã xóa build artifacts");

                    // Create README.md and .gitignore in parallel
                    progress?.Report("Đang tạo README.md và .gitignore...");
                    await Task.WhenAll(
                        CreateReadme(tempRepoPath, examName, validSubmissions, examArchive),
                        CreateGitIgnore(tempRepoPath)
                    );

                    // Simple and fast: add everything at once with .gitignore in place
                    progress?.Report("Đang thêm files vào git (có thể mất vài phút)...");
                    await RunGitCommand(tempRepoPath, "add . -v", 15, progress); // -v for verbose output
                    progress?.Report("✓ Đã thêm tất cả files");

                    // Git commit
                    progress?.Report("Đang commit files...");
                    var commitMessage = $"Add {validSubmissions.Count} valid submissions for {examName}";
                    await RunGitCommand(tempRepoPath, $"commit -m \"{commitMessage}\"", 10, progress);
                    progress?.Report("✓ Commit thành công");

                    // Let GitHub CLI handle repo creation and push
                    progress?.Report("Đang tạo GitHub repository và upload (có thể mất vài phút)...");
                    var createRepoResult = await RunGitHubCliCommand(
                        $"repo create {repoName} --public --source=. --remote=origin --push", tempRepoPath, 20, progress);

                    progress?.Report("Đang kiểm tra kết quả...");

                    if (createRepoResult.Contains("error") || createRepoResult.Contains("failed"))
                    {
                        throw new Exception($"Failed to create GitHub repo: {createRepoResult}");
                    }

                    // Get the repo URL
                    var remoteUrl = await RunGitCommand(tempRepoPath, "remote get-url origin");
                    var repoUrl = remoteUrl.Trim().Replace(".git", "");

                    progress?.Report($"✓ Repository created successfully!");
                    
                    // Cleanup extracted student files after successful upload
                    progress?.Report("Đang xóa files local...");
                    await Task.Run(() =>
                    {
                        int deleted = 0;
                        foreach (var submission in validSubmissions)
                        {
                            try
                            {
                                if (Directory.Exists(submission.FilePath))
                                {
                                    Directory.Delete(submission.FilePath, true);
                                    deleted++;
                                }
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to delete {submission.FilePath}: {ex.Message}");
                            }
                        }
                        progress?.Report($"✓ Đã xóa {deleted} thư mục local");
                    });
                    
                    return repoUrl;
                }
                finally
                {
                    // Cleanup temp folder
                    try
                    {
                        if (Directory.Exists(tempRepoPath))
                            Directory.Delete(tempRepoPath, true);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"GitHub upload failed: {ex.Message}", ex);
            }
        }

        private string? _ghPath;

        /// <summary>
        /// Get GitHub CLI executable path
        /// </summary>
        private string GetGitHubCliPath()
        {
            if (_ghPath != null) return _ghPath;

            // Check common installation paths
            var possiblePaths = new[]
            {
                "gh", // In PATH
                @"C:\Program Files\GitHub CLI\gh.exe",
                @"C:\Program Files (x86)\GitHub CLI\gh.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\GitHub CLI\gh.exe")
            };

            foreach (var path in possiblePaths)
            {
                try
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = path,
                        Arguments = "--version",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using var process = Process.Start(startInfo);
                    if (process != null)
                    {
                        var output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit();

                        if (output.Contains("gh version"))
                        {
                            _ghPath = path;
                            return path;
                        }
                    }
                }
                catch { }
            }

            return "gh"; // Fallback
        }

        /// <summary>
        /// Check if GitHub CLI is installed
        /// </summary>
        public bool IsGitHubCliInstalled()
        {
            try
            {
                var ghPath = GetGitHubCliPath();
                var startInfo = new ProcessStartInfo
                {
                    FileName = ghPath,
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null) return false;

                var output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                return output.Contains("gh version");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if user is authenticated with GitHub CLI
        /// </summary>
        public bool IsAuthenticated()
        {
            try
            {
                var ghPath = GetGitHubCliPath();
                var startInfo = new ProcessStartInfo
                {
                    FileName = ghPath,
                    Arguments = "auth status",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null) return false;

                var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
                process.WaitForExit();

                return output.Contains("Logged in");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if GitHub CLI has permission to create repositories
        /// </summary>
        public bool HasRepoPermission()
        {
            try
            {
                var ghPath = GetGitHubCliPath();
                var startInfo = new ProcessStartInfo
                {
                    FileName = ghPath,
                    Arguments = "auth status",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process == null) return false;

                var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
                process.WaitForExit();

                // Check if 'repo' scope is included
                return output.Contains("repo") || output.Contains("public_repo");
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Authenticate with GitHub CLI
        /// </summary>
        public void Authenticate()
        {
            var ghPath = GetGitHubCliPath();
            var startInfo = new ProcessStartInfo
            {
                FileName = ghPath,
                Arguments = "auth login",
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }

        private string SanitizeRepoName(string name)
        {
            // Remove invalid characters for GitHub repo names
            var sanitized = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            
            // Ensure it doesn't start with special chars
            if (!char.IsLetterOrDigit(sanitized[0]))
                sanitized = "Exam-" + sanitized;

            // Max length 100 chars
            if (sanitized.Length > 100)
                sanitized = sanitized.Substring(0, 100);

            return sanitized;
        }

        private async Task CreateReadme(string repoPath, string examName, List<Submission> submissions, ExamArchiveInfo examArchive)
        {
            var readme = $@"# {examName}

## 📊 Exam Statistics

- **Total Submissions**: {examArchive.TotalStudents}
- **Valid Submissions**: {submissions.Count}
- **Exam Date**: {DateTime.Now:yyyy-MM-dd}

## ✅ Valid Submissions

| Student ID | Student Name | File | Status |
|------------|--------------|------|--------|
";

            foreach (var sub in submissions.OrderBy(s => s.StudentId))
            {
                readme += $"| {sub.StudentId} | {sub.StudentName} | {sub.FileName} | ✓ Valid |\n";
            }

            readme += $@"

## 📁 Repository Structure

```
submissions/
├── SE123456_StudentName1/
│   ├── Program.cs
│   ├── *.csproj
│   └── [Other project files]
├── SE123457_StudentName2/
│   └── [Project files]
└── ...
```

Each folder contains the complete student submission with all source code and project files.

## ℹ️ Notes

- ✅ All submissions have been validated
- ✅ No banned keywords found
- ✅ Build successful
- ✅ Model validation passed
- 📦 All project files included (bin/obj/vs excluded)

---
*Generated automatically on {DateTime.Now:yyyy-MM-dd HH:mm:ss}*
";

            await File.WriteAllTextAsync(Path.Combine(repoPath, "README.md"), readme);
        }

        private async Task CreateGitIgnore(string repoPath)
        {
            var gitignore = @"# Build results
[Dd]ebug/
[Rr]elease/
x64/
x86/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/

# Visual Studio
.vs/
*.user
*.suo
*.userosscache
*.sln.docstates

# NuGet
*.nupkg
**/packages/*
!**/packages/build/

# Others
*.log
*.cache
*.dll
*.exe
*.pdb
";
            await File.WriteAllTextAsync(Path.Combine(repoPath, ".gitignore"), gitignore);
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            if (!Directory.Exists(sourceDir))
                return;

            Directory.CreateDirectory(destDir);

            // Copy all files
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var fileName = Path.GetFileName(file);
                var destFile = Path.Combine(destDir, fileName);
                File.Copy(file, destFile, true);
            }

            // Copy all subdirectories
            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                var dirName = Path.GetFileName(subDir);
                
                // Skip bin, obj, .vs folders
                if (dirName.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                    dirName.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
                    dirName.Equals(".vs", StringComparison.OrdinalIgnoreCase))
                    continue;

                var destSubDir = Path.Combine(destDir, dirName);
                CopyDirectory(subDir, destSubDir);
            }
        }

        private async Task<string> RunGitCommand(string workingDirectory, string arguments, int timeoutMinutes = 5, IProgress<string>? progress = null)
        {
            return await RunCommand("git", arguments, workingDirectory, timeoutMinutes, progress);
        }

        private async Task<string> RunGitHubCliCommand(string arguments, string? workingDirectory = null, int timeoutMinutes = 5, IProgress<string>? progress = null)
        {
            var ghPath = GetGitHubCliPath();
            return await RunCommand(ghPath, arguments, workingDirectory, timeoutMinutes, progress);
        }

        private async Task<string> RunCommand(string command, string arguments, string? workingDirectory = null, int timeoutMinutes = 5, IProgress<string>? progress = null)
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = workingDirectory ?? Environment.CurrentDirectory
            };

            using var process = new Process { StartInfo = processStartInfo };
            
            // Capture output in real-time
            var outputBuilder = new System.Text.StringBuilder();
            var errorBuilder = new System.Text.StringBuilder();
            
            process.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    outputBuilder.AppendLine(e.Data);
                    progress?.Report(e.Data);
                }
            };
            
            process.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    errorBuilder.AppendLine(e.Data);
                    progress?.Report(e.Data);
                }
            };
            
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // Add timeout (default 5 minutes, but configurable for large operations)
            var timeoutTask = Task.Delay(TimeSpan.FromMinutes(timeoutMinutes));
            var processTask = process.WaitForExitAsync();

            var completedTask = await Task.WhenAny(processTask, timeoutTask);
            
            if (completedTask == timeoutTask)
            {
                process.Kill(true);
                throw new TimeoutException($"Command '{command} {arguments}' timed out after {timeoutMinutes} minutes");
            }

            var output = outputBuilder.ToString();
            var error = errorBuilder.ToString();

            if (process.ExitCode != 0 && !string.IsNullOrEmpty(error))
            {
                throw new Exception($"Command failed: {error}");
            }

            return output + error;
        }
    }
}
