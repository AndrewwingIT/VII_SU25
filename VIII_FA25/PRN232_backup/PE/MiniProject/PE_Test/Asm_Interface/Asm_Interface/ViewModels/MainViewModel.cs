using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Service.Checker;
using Asm_Interface.Commands;
using Asm_Interface.Models;
using Asm_Interface.Services;
using Asm_Interface.Views;
using Asm_Interface.Contracts.DTOs;

namespace Asm_Interface.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ApiClient _apiClient;
        private readonly Service.Services.IBannedKeywordScanner _bannedScanner;
        private readonly CompressionService _compressionService;
        private readonly ExamArchiveProcessorService _examArchiveProcessor;
        private readonly SolutionVerificationService _verificationService;
        private readonly ExcelCommentUpdaterService _excelCommentUpdater;
        private readonly ExamPackagingService _examPackaging;
        private readonly GitHubService _githubService;

		private ObservableCollection<Submission> _submissions;
        private Submission? _selectedSubmission;
        private string _statusMessage = "Sẵn sàng";
        private int _progressValue;
        private bool _isProcessing;
        private string _selectedFolderPath = string.Empty;
        private string _selectedExamArchivePath = string.Empty;
		private ExamArchiveInfo? _currentExamArchive;
        private string _namingTemplate = string.Empty;
        private string _namingTemplateExample = string.Empty;

		public ExaminerViewModel ExaminerViewModel { get; }
        public BannedWordViewModel BannedWordViewModel { get; }

        public ObservableCollection<Submission> Submissions
        {
            get => _submissions;
            set => SetProperty(ref _submissions, value);
        }

        public Submission? SelectedSubmission
        {
            get => _selectedSubmission;
            set
            {
                if (SetProperty(ref _selectedSubmission, value))
                {
                    // Cập nhật trạng thái CanExecute cho các command phụ thuộc
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                    _scanSingleExamSubmissionCommandImpl?.RaiseCanExecuteChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public int ProgressValue
        {
            get => _progressValue;
            set => SetProperty(ref _progressValue, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                if (SetProperty(ref _isProcessing, value))
                {
                    // Khi trạng thái xử lý thay đổi, cần yêu cầu WPF đánh giá lại CanExecute để bật/tắt các nút
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                    _scanSingleExamSubmissionCommandImpl?.RaiseCanExecuteChanged();
                }
            }
        }

        public string SelectedFolderPath
        {
            get => _selectedFolderPath;
            set => SetProperty(ref _selectedFolderPath, value);
        }

		public string SelectedExamArchivePath
		{
			get => _selectedExamArchivePath;
			set => SetProperty(ref _selectedExamArchivePath, value);
		}

        public string NamingTemplate
        {
            get => _namingTemplate;
            set => SetProperty(ref _namingTemplate, value);
        }

        public string NamingTemplateExample
        {
            get => _namingTemplateExample;
            set => SetProperty(ref _namingTemplateExample, value);
        }

		// Statistics
		public int TotalSubmissions => Submissions.Count;
        public int ValidSubmissions => Submissions.Count(s => s.IsValid && !s.IsDuplicate);
        public int DuplicateSubmissions => Submissions.Count(s => s.IsDuplicate);
        public int ViolationSubmissions => Submissions.Count(s => !s.IsValid);
        public int BannedWordSubmissions => Submissions.Count(s => s.HasBannedWords);

		// Exam Archive Statistics
		public int TotalStudentsInExam => _currentExamArchive?.TotalStudents ?? 0;
		public int ExtractedStudents => _currentExamArchive?.ExtractedStudents ?? 0;
		public int StudentsWithSolution => _currentExamArchive?.StudentsWithSolution ?? 0;


		// Commands
		public ICommand SelectFolderCommand { get; }
        public ICommand ScanSubmissionsCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand CompressAndUploadCommand { get; }
        public ICommand ClearResultsCommand { get; }
        public ICommand ScanAllSolutionsCommand { get; }

		// NEW COMMANDS
		public ICommand SelectExamArchiveCommand { get; }
		public ICommand ProcessExamArchiveCommand { get; }
		public ICommand ScanAllExamSubmissionsCommand { get; }
		public ICommand FastScan { get; }
        public ICommand ScanSingleExamSubmissionCommand { get; }
        public ICommand ConfirmNamingTemplateCommand { get; }
		public ICommand UpdateExcelCommentsCommand { get; }
		public ICommand PackageAndUploadCommand { get; }
		public ICommand GitHubUploadCommand { get; }


		// Concrete command reference to actively raise CanExecuteChanged
		private readonly RelayCommand _scanSingleExamSubmissionCommandImpl;

		public MainViewModel()
        {
            _apiClient = new ApiClient();
            _bannedScanner = new Service.Services.BannedKeywordScanner();
            _compressionService = new CompressionService();
            _examArchiveProcessor = new ExamArchiveProcessorService();
            _verificationService = new SolutionVerificationService();
			_excelCommentUpdater = new ExcelCommentUpdaterService();
            _examPackaging = new ExamPackagingService();
            _githubService = new GitHubService();

			_submissions = new ObservableCollection<Submission>();
            ExaminerViewModel = new ExaminerViewModel();
            BannedWordViewModel = new BannedWordViewModel();

            SelectFolderCommand = new RelayCommand(SelectFolder);
            ScanSubmissionsCommand = new RelayCommand(ScanSubmissions, CanScan);
            ExportToExcelCommand = new RelayCommand(ExportToExcel, CanExport);
            CompressAndUploadCommand = new RelayCommand(CompressAndUpload, CanCompressAndUpload);
            ClearResultsCommand = new RelayCommand(ClearResults, CanClearResults);
            ScanAllSolutionsCommand = new RelayCommand(ScanAllSolutions, CanScanAllSolutions);

			// NEW COMMANDS
			SelectExamArchiveCommand = new RelayCommand(SelectExamArchive);
			ProcessExamArchiveCommand = new RelayCommand(ProcessExamArchive, CanProcessExamArchive);
            ScanAllExamSubmissionsCommand = new RelayCommand(ScanAllExamSubmissions, CanScanAllExamSubmissions);
            FastScan = new RelayCommand(FastTest, CanScanAllExamSubmissions);
            _scanSingleExamSubmissionCommandImpl = new RelayCommand(ScanSingleExamSubmission, CanScanSingleExamSubmission);
            ScanSingleExamSubmissionCommand = _scanSingleExamSubmissionCommandImpl;
            ConfirmNamingTemplateCommand = new RelayCommand(ConfirmNamingTemplate, CanConfirmNamingTemplate);
            UpdateExcelCommentsCommand = new RelayCommand(UpdateExcelComments, CanUpdateExcelComments);
			PackageAndUploadCommand = new RelayCommand(PackageAndUpload, CanPackageAndUpload);
			GitHubUploadCommand = new RelayCommand(GitHubUpload, CanGitHubUpload);

			// Clean up old temp folders on startup
			CleanupOldTempFolders();
		}

		#region NEW METHODS - Exam Archive Processing

		/// <summary>
		/// Chọn file RAR/ZIP thi
		/// </summary>
		private void SelectExamArchive(object? parameter)
		{
			var dialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Chọn file RAR/ZIP bài thi",
				Filter = "Archive files (*.rar;*.zip)|*.rar;*.zip|RAR files (*.rar)|*.rar|ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
				CheckFileExists = true
			};

			if (dialog.ShowDialog() == true)
			{
				SelectedExamArchivePath = dialog.FileName;
				StatusMessage = $"Đã chọn file thi: {Path.GetFileName(dialog.FileName)}";
                // Cập nhật lại trạng thái nút "Xử lý file thi"
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
			}
		}

        /// <summary>
        /// Chỉ phân tích và giải nén file thi (KHÔNG quét/đánh giá). Phần quét sẽ được chuyển sang nút "Quét bài nộp".
        /// </summary>
        private async void ProcessExamArchive(object? parameter)
        {
            try
            {
                IsProcessing = true;
                StatusMessage = "Đang phân tích file thi...";
                ProgressValue = 0;

                // 1) Phân tích cấu trúc file nén
                _currentExamArchive = await Task.Run(() =>
                    _examArchiveProcessor.AnalyzeExamArchive(SelectedExamArchivePath));

                ProgressValue = 30;
                StatusMessage = $"Tìm thấy {_currentExamArchive.TotalStudents} sinh viên. Đang giải nén...";

                // 2) Giải nén toàn bộ bài làm sinh viên
                var progress = new Progress<(int current, int total, string message)>(p =>
                {
                    ProgressValue = 30 + (p.current * 70 / Math.Max(1, p.total));
                    StatusMessage = p.message;
                });
                int successCount = await _examArchiveProcessor.ExtractAllStudentSolutions(_currentExamArchive, progress);

                // 3) Cập nhật thống kê và thông báo hướng dẫn quét
                UpdateExamStatistics();
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                ProgressValue = 100;
                StatusMessage = $"Đã giải nén xong cho {successCount}/{_currentExamArchive.TotalStudents} sinh viên. Nhấn 'Quét bài nộp' để tiếp tục quét.";

                System.Windows.MessageBox.Show(
                    $"Giải nén hoàn tất!\n\n" +
                    $"Tổng số sinh viên: {_currentExamArchive.TotalStudents}\n" +
                    $"Đã giải nén: {successCount}\n\n" +
                    $"Tiếp theo: Nhấn 'Quét bài nộp' để quét từ cấm và kiểm tra build.",
                    "Giải nén xong",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi xử lý file thi:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

		private bool CanProcessExamArchive(object? parameter)
		{
			return !string.IsNullOrEmpty(SelectedExamArchivePath) &&
				   File.Exists(SelectedExamArchivePath) &&
				   !IsProcessing;
		}

        private async void FastTest(object? parameter)
        {
            if (_currentExamArchive == null)
            {
                System.Windows.MessageBox.Show("Vui lòng xử lý file thi trước!", "Thông báo",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                IsProcessing = true;
                // Chạy toàn bộ chuỗi: quét từ cấm -> build/clean -> đánh giá mô hình
                await FastScanner();
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi quét:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private async Task FastScanner()
        {
            if (_currentExamArchive == null)
                return;

            StatusMessage = "Đang quét từ cấm và build bài làm...";
            ProgressValue = 0;

            var extracted = _currentExamArchive.Students.Where(s => s.IsExtracted).ToList();
            int total = extracted.Count;
            int processed = 0;

            var bannedWords = BannedWordViewModel.GetBannedWordsList();
            Submissions.Clear();

            foreach (var student in extracted)
            {
                processed++;
                StatusMessage = $"Đang xử lý {student.StudentId}... ({processed}/{total})";

				// Kiểm tra có source code không
				bool hasSourceCode = student.HasSlnFile && Directory.GetFiles(student.ExtractedSolutionPath, "*.sln", SearchOption.AllDirectories).Length > 0;

				// 1) Scan banned keywords (chỉ quét nếu có source code)
				bool hasAnyForbidden = false;
				var distinctKeywords = new List<string>();

				if (hasSourceCode)
				{
					var scanResult = await Task.Run(() =>
						_bannedScanner.ScanFolder(student.ExtractedSolutionPath, bannedWords));

					hasAnyForbidden = scanResult.Matches.Any();
					distinctKeywords = scanResult.Matches
						.SelectMany(m => m.MatchedKeywords)
						.Distinct(StringComparer.OrdinalIgnoreCase)
						.ToList();
				}

				// 2) Build if no banned keywords

				int projectCount = Directory.GetFiles(student.ExtractedSolutionPath, "*.csproj", SearchOption.AllDirectories).Length;
                bool modelViolation = projectCount > 0 && projectCount < 3;
                bool suspicious = projectCount > 3;

                // 3) Naming check (không build ở chế độ nhanh)
                bool namingViolation = false;
                string expectedName = string.Empty;
                if (!string.IsNullOrWhiteSpace(NamingTemplate))
                {
                    expectedName = ExpandNamingTemplate(NamingTemplate, student.StudentId, student.FolderName);
                    namingViolation = !CheckNaming(student.ExtractedSolutionPath, expectedName);
                }

                var submission = new Submission
                {
                    StudentId = student.StudentId,
                    StudentName = student.FolderName,
                    FilePath = student.ExtractedSolutionPath,
                    FileName = Path.GetFileName(student.SolutionZipPath),
                    HasSourceCode = hasSourceCode,
					HasBannedWords = hasAnyForbidden,
                    IsValid = hasSourceCode && !hasAnyForbidden && !modelViolation,
                    IsSuspicious = suspicious || namingViolation,
                    ViolationReason = ComposeViolation(hasSourceCode, hasAnyForbidden, distinctKeywords, true, projectCount),
                    BannedWordsFound = distinctKeywords
                };
                if (namingViolation)
                {
                    submission.ViolationReason = AppendReason(submission.ViolationReason, $"Sai mẫu tên: cần '{expectedName}'");
                }

                Submissions.Add(submission);

                ProgressValue = processed * 100 / Math.Max(1, total);
            }

            // **MỚI: Cập nhật comment vào file Excel marking sheet**
            if (!string.IsNullOrEmpty(_currentExamArchive.ExcelFilePath) &&
                File.Exists(_currentExamArchive.ExcelFilePath))
            {
                try
                {
                    StatusMessage = "Đang cập nhật comment vào Excel...";
                    await Task.Run(() => _excelCommentUpdater.UpdateCommentsToExcel(
                        _currentExamArchive.ExcelFilePath,
                        Submissions.ToList()));

                    StatusMessage = "Đã cập nhật comment vào Excel thành công!";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Lỗi khi cập nhật Excel: {ex.Message}";
                }
            }

            UpdateStatistics();
            StatusMessage = $"Hoàn tất! Tổng: {TotalSubmissions}, Hợp lệ: {ValidSubmissions}, Vi phạm: {ViolationSubmissions}";

            System.Windows.MessageBox.Show(
                $"Xử lý và quét hoàn tất!\n\n" +
                $"Tổng số bài: {TotalSubmissions}\n" +
                $"Hợp lệ: {ValidSubmissions}\n" +
                $"Vi phạm: {ViolationSubmissions}\n" +
                $"Có từ cấm: {BannedWordSubmissions}",
                "Kết quả",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        /// <summary>
        /// Quét bài nộp sau khi đã giải nén: quét từ cấm, thử build, kiểm tra mô hình và tổng hợp kết quả
        /// </summary>
        private async void ScanAllExamSubmissions(object? parameter)
		{
            if (_currentExamArchive == null)
            {
                System.Windows.MessageBox.Show("Vui lòng xử lý file thi trước!", "Thông báo",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                IsProcessing = true;
                // Chạy toàn bộ chuỗi: quét từ cấm -> build/clean -> đánh giá mô hình
                await ScanBuildCleanExtractedExamAsync();
            }
			catch (Exception ex)
			{
				StatusMessage = "Lỗi: " + ex.Message;
				System.Windows.MessageBox.Show($"Lỗi khi quét:\n{ex.Message}", "Lỗi",
					System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
			}
			finally
			{
				IsProcessing = false;
			}
		}

        private bool CanScanAllExamSubmissions(object? parameter)
        {
            return _currentExamArchive != null &&
                   _currentExamArchive.Students.Any(s => s.IsExtracted) &&
                   !IsProcessing;
		}

        private bool CanScanSingleExamSubmission(object? parameter)
        {
            // Nới điều kiện: chỉ cần có mục được chọn và không đang xử lý.
            // Trường hợp đường dẫn không hợp lệ sẽ được xử lý an toàn trong hàm thực thi.
            return SelectedSubmission != null && !IsProcessing;
        }

        private async void ScanSingleExamSubmission(object? parameter)
        {
            if (SelectedSubmission == null)
                return;

            try
            {
                IsProcessing = true;
                StatusMessage = $"Đang quét lại bài của {(!string.IsNullOrWhiteSpace(SelectedSubmission.StudentId) ? SelectedSubmission.StudentId : SelectedSubmission.StudentName)}...";
                ProgressValue = 0;

                // Chuẩn hóa đường dẫn mục tiêu (nếu là file chuyển sang thư mục gốc)
                string targetPath = SelectedSubmission.FilePath;
                if (File.Exists(targetPath))
                {
                    var dir = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrEmpty(dir))
                        targetPath = dir;
                }

                var bannedWords = BannedWordViewModel.GetBannedWordsList();

                // 1) Quét từ cấm
                var scanResult = await Task.Run(() => _bannedScanner.ScanFolder(targetPath, bannedWords));
                var hasAnyForbidden = scanResult.Matches.Any();
                var distinctKeywords = scanResult.Matches
                    .SelectMany(m => m.MatchedKeywords)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // 2) Build nếu không có từ cấm
                string buildRoot = targetPath;
                var slns = Directory.GetFiles(targetPath, "*.sln", SearchOption.AllDirectories);
                if (slns.Length > 0)
                {
                    buildRoot = Path.GetDirectoryName(slns[0]) ?? targetPath;
                }

                bool buildOk = true;
                if (!hasAnyForbidden)
                {
                    buildOk = await Task.Run(() => BuildChecker.TryBuild(buildRoot));
                    await Task.Run(() => BuildChecker.Clean(buildRoot));
                }

                // 3) Kiểm tra mô hình
                int projectCount = Directory.GetFiles(targetPath, "*.csproj", SearchOption.AllDirectories).Length;
                bool modelViolation = projectCount > 0 && projectCount < 3;
                bool suspicious = projectCount > 3;

                // 4) Kiểm tra mẫu tên
                bool namingViolation = false;
                string expectedName = string.Empty;
                if (!string.IsNullOrWhiteSpace(NamingTemplate))
                {
                    expectedName = ExpandNamingTemplate(NamingTemplate, SelectedSubmission.StudentId, SelectedSubmission.StudentName);
                    namingViolation = !CheckNaming(targetPath, expectedName);
                    if (namingViolation)
                    {
                        // Thu thập các tên thực tế để hiển thị cho người dùng
                        bool expectWithExtension = expectedName.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
                                                   || expectedName.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
                        var actualNames = new List<string>();
                        try
                        {
                            if (expectWithExtension)
                            {
                                var slnFiles = Directory.GetFiles(targetPath, "*.sln", SearchOption.AllDirectories)
                                    .Select(Path.GetFileName)
                                    .Where(f => f != null);
                                var projFiles = Directory.GetFiles(targetPath, "*.csproj", SearchOption.AllDirectories)
                                    .Select(Path.GetFileName)
                                    .Where(f => f != null);
                                actualNames.AddRange(slnFiles!);
                                actualNames.AddRange(projFiles!);
                            }
                            else
                            {
                                var rootFolderName = Path.GetFileName(targetPath);
                                if (!string.IsNullOrEmpty(rootFolderName)) actualNames.Add(rootFolderName);
                                var slnBases = Directory.GetFiles(targetPath, "*.sln", SearchOption.AllDirectories)
                                    .Select(f => Path.GetFileNameWithoutExtension(f))
                                    .Where(f => f != null);
                                var projBases = Directory.GetFiles(targetPath, "*.csproj", SearchOption.AllDirectories)
                                    .Select(f => Path.GetFileNameWithoutExtension(f))
                                    .Where(f => f != null);
                                actualNames.AddRange(slnBases!);
                                actualNames.AddRange(projBases!);
                            }
                        }
                        catch { /* ignore IO errors */ }

                        var distinctActual = actualNames
                            .Where(n => !string.IsNullOrWhiteSpace(n))
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .Where(n => !n.Equals(expectedName, StringComparison.OrdinalIgnoreCase))
                            .Take(5) // tránh quá dài
                            .ToList();
                        if (distinctActual.Count == 0)
                        {
                            distinctActual.Add("(Không tìm thấy project/solution phù hợp)");
                        }

                        SelectedSubmission.ExpectedName = expectedName;
                        SelectedSubmission.ActualNames = distinctActual;
                        SelectedSubmission.ViolationReason = AppendReason(SelectedSubmission.ViolationReason, $"Sai mẫu tên: cần '{expectedName}' | Tên hiện tại: {string.Join(", ", distinctActual)}");
                    }
                }

                // 5) Cập nhật kết quả vào Submission
                SelectedSubmission.HasSourceCode = slns.Length > 0;
				SelectedSubmission.HasBannedWords = hasAnyForbidden;
                SelectedSubmission.IsValid = slns.Length > 0 && !hasAnyForbidden && !modelViolation;
                SelectedSubmission.IsSuspicious = (!buildOk) || suspicious || namingViolation;
                SelectedSubmission.BannedWordsFound = distinctKeywords;
                if (!namingViolation) // nếu đã thêm lý do sai tên ở trên thì không ghi đè
                {
                    SelectedSubmission.ViolationReason = ComposeViolation(slns.Length > 0, hasAnyForbidden, distinctKeywords, buildOk, projectCount);
                }
                else
                {
                    // Trộn các lý do khác (từ cấm, mô hình, build) vào ViolationReason đã có phần tên
                    var other = ComposeViolation(slns.Length > 0, hasAnyForbidden, distinctKeywords, buildOk, projectCount);
                    SelectedSubmission.ViolationReason = AppendReason(SelectedSubmission.ViolationReason, other);
                }

                // Refresh collection để UI update
                Submissions = new ObservableCollection<Submission>(Submissions.ToList());
                UpdateStatistics();

                // 6) Popup kết quả chi tiết file chứa từ cấm
                var fileMatches = scanResult.Matches
                    .Select(m => new Views.FileMatchRow
                    {
                        FilePath = SafeRelativePath(targetPath, m.FilePath),
                        Keywords = string.Join(", ", m.MatchedKeywords.Distinct(StringComparer.OrdinalIgnoreCase))
                    })
                    .ToList();

                var resultWindow = new ScanResultWindow(new List<Submission> { SelectedSubmission }, fileMatches)
                {
                    Owner = System.Windows.Application.Current?.MainWindow
                };
                resultWindow.ShowDialog();

                StatusMessage = "Quét 1 bài làm hoàn tất";
                ProgressValue = 100;
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi quét 1 bài làm:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private static string SafeRelativePath(string root, string fullPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(root) && !string.IsNullOrEmpty(fullPath))
                {
                    var rel = Path.GetRelativePath(root, fullPath);
                    return string.IsNullOrWhiteSpace(rel) ? fullPath : rel;
                }
            }
            catch { }
            return fullPath;
        }

        private void UpdateExamStatistics()
        {
            OnPropertyChanged(nameof(TotalStudentsInExam));
            OnPropertyChanged(nameof(ExtractedStudents));
            OnPropertyChanged(nameof(StudentsWithSolution));
		}

		#endregion

        /// <summary>
        /// Scan all extracted student solutions for banned keywords, then try build and clean.
        /// Updates Submissions and overall statistics.
        /// </summary>
        private async Task ScanBuildCleanExtractedExamAsync()
        {
            if (_currentExamArchive == null)
                return;

            StatusMessage = "Đang quét từ cấm và build bài làm...";
            ProgressValue = 0;
            var studentsExtracted = _currentExamArchive.Students.Where(s => s.IsExtracted).ToList();
            int total = studentsExtracted.Count;
            int processed = 0;

            var bannedWords = BannedWordViewModel.GetBannedWordsList();
            Submissions.Clear();

            foreach (var student in studentsExtracted)
            {
                processed++;
                StatusMessage = $"Đang xử lý {student.StudentId}... ({processed}/{total})";

				// Kiểm tra có source code không
				bool hasSourceCode = student.HasSlnFile && Directory.GetFiles(student.ExtractedSolutionPath, "*.sln", SearchOption.AllDirectories).Length > 0;

				// 1) Scan banned keywords (chỉ quét nếu có source code)
				bool hasAnyForbidden = false;
				var distinctKeywords = new List<string>();

				if (hasSourceCode)
				{
					var scanResult = await Task.Run(() =>
						_bannedScanner.ScanFolder(student.ExtractedSolutionPath, bannedWords));

					hasAnyForbidden = scanResult.Matches.Any();
					distinctKeywords = scanResult.Matches
						.SelectMany(m => m.MatchedKeywords)
						.Distinct(StringComparer.OrdinalIgnoreCase)
						.ToList();
				}

				// 2) Build if no banned keywords
				string buildRoot = student.ExtractedSolutionPath;
                var slns = Directory.GetFiles(buildRoot, "*.sln", SearchOption.AllDirectories);
                if (slns.Length > 0)
                {
                    buildRoot = Path.GetDirectoryName(slns[0]) ?? buildRoot;
                }
                bool buildOk = true;
                if (hasSourceCode && !hasAnyForbidden)
                {
                    buildOk = await Task.Run(() => BuildChecker.TryBuild(buildRoot));
                    await Task.Run(() => BuildChecker.Clean(buildRoot));
                }

                // 3) Model count checks
                int projectCount = Directory.GetFiles(student.ExtractedSolutionPath, "*.csproj", SearchOption.AllDirectories).Length;
                bool modelViolation = projectCount > 0 && projectCount < 3;
                bool suspicious = projectCount > 3;

                // 4) Naming template check
                bool namingViolation = false;
                string expectedName = string.Empty;
                if (!string.IsNullOrWhiteSpace(NamingTemplate))
                {
                    expectedName = ExpandNamingTemplate(NamingTemplate, student.StudentId, student.FolderName);
                    namingViolation = !CheckNaming(student.ExtractedSolutionPath, expectedName);
                }

                var submission = new Submission
                {
                    StudentId = student.StudentId,
                    StudentName = student.FolderName,
                    FilePath = student.ExtractedSolutionPath,
                    FileName = Path.GetFileName(student.SolutionZipPath),
					HasSourceCode = hasSourceCode && slns.Length > 0,
					HasBannedWords = hasAnyForbidden,
                    IsValid = hasSourceCode && !hasAnyForbidden && !modelViolation,
                    IsSuspicious = (!buildOk) || suspicious || namingViolation,
                    ViolationReason = ComposeViolation(hasSourceCode && slns.Length > 0, hasAnyForbidden, distinctKeywords, buildOk, projectCount),
                    BannedWordsFound = distinctKeywords
                };
                if (namingViolation)
                {
                    submission.ViolationReason = AppendReason(submission.ViolationReason, $"Sai mẫu tên: cần '{expectedName}'");
                }

                Submissions.Add(submission);
                ProgressValue = processed * 100 / Math.Max(1, total);
            }

			// **MỚI: Cập nhật comment vào file Excel marking sheet**
			if (!string.IsNullOrEmpty(_currentExamArchive.ExcelFilePath) &&
				File.Exists(_currentExamArchive.ExcelFilePath))
			{
				try
				{
					StatusMessage = "Đang cập nhật comment vào Excel...";
					await Task.Run(() => _excelCommentUpdater.UpdateCommentsToExcel(
						_currentExamArchive.ExcelFilePath,
						Submissions.ToList()));

					StatusMessage = "Đã cập nhật comment vào Excel thành công!";
				}
				catch (Exception ex)
				{
					StatusMessage = $"Lỗi khi cập nhật Excel: {ex.Message}";
				}
			}

			UpdateStatistics();
            StatusMessage = $"Hoàn tất! Tổng: {TotalSubmissions}, Hợp lệ: {ValidSubmissions}, Vi phạm: {ViolationSubmissions}";

            System.Windows.MessageBox.Show(
                $"Xử lý và quét hoàn tất!\n\n" +
                $"Tổng số bài: {TotalSubmissions}\n" +
                $"Hợp lệ: {ValidSubmissions}\n" +
                $"Vi phạm: {ViolationSubmissions}\n" +
                $"Có từ cấm: {BannedWordSubmissions}",
                "Kết quả",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

		private void SelectFolder(object? parameter)
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Chọn thư mục chứa project C#",
                ShowNewFolderButton = false
            };

            var result = dialog.ShowDialog();
            if (result == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                SelectedFolderPath = dialog.SelectedPath;
                StatusMessage = $"Đã chọn thư mục: {SelectedFolderPath}";
            }
        }

        private async void ScanSubmissions(object? parameter)
        {
            try
            {
                IsProcessing = true;
                StatusMessage = "Đang quét dự án...";
                ProgressValue = 0;

                var folder = SelectedFolderPath;
                if (!Directory.Exists(folder))
                {
                    throw new DirectoryNotFoundException($"Thư mục không tồn tại: {folder}");
                }

                // Validate: chế độ 1 dự án nhưng phát hiện nhiều bài làm (nhiều thư mục con có .sln/.csproj)
                var childDirs = Directory.GetDirectories(folder, "*", SearchOption.TopDirectoryOnly);
                int childProjectDirs = childDirs.Count(d => 
                    Directory.GetFiles(d, "*.sln", SearchOption.AllDirectories).Length > 0 ||
                    Directory.GetFiles(d, "*.csproj", SearchOption.AllDirectories).Length > 0);
                if (childProjectDirs >= 2)
                {
                    System.Windows.MessageBox.Show(
                        "Bạn đang ở chế độ quét 1 dự án nhưng phát hiện nhiều bài làm trong thư mục này.\nHãy dùng 'Quét nhiều dự án'.",
                        "Phát hiện nhiều bài làm",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Warning);
                    return;
                }

                var bannedWords = BannedWordViewModel.GetBannedWordsList();

                var scanResult = await Task.Run(() => _bannedScanner.ScanFolder(folder, bannedWords));

                // Map results to UI model
                Submissions.Clear();
                var matchLookup = scanResult.Matches.ToDictionary(m => m.FilePath, m => m.MatchedKeywords);

                int totalFiles = scanResult.AllCsFiles.Count;
                int processed = 0;
                foreach (var file in scanResult.AllCsFiles)
                {
                    processed++;
                    var fileName = Path.GetFileName(file);
                    var hasMatch = matchLookup.TryGetValue(file, out var words) && words != null && words.Count > 0;
                    var sub = new Submission
                    {
                        FilePath = file,
                        FileName = fileName,
                        StudentId = "-",
                        StudentName = Path.GetFileNameWithoutExtension(fileName),
                        HasBannedWords = hasMatch,
                        IsValid = !hasMatch,
                        BannedWordsFound = hasMatch ? words! : new List<string>(),
                        ViolationReason = hasMatch ? $"Chứa từ cấm: {string.Join(", ", words!)}" : string.Empty
                    };
                    Submissions.Add(sub);

                    // Update progress roughly
                    ProgressValue = 10 + (processed * 90 / Math.Max(1, totalFiles));
                    StatusMessage = $"Đang quét... {ProgressValue}%";
                }

                // Tối ưu: nếu đã có từ cấm trong bất kỳ file nào thì bỏ qua build (đã là vi phạm)
                bool buildOk = true;
                if (BannedWordSubmissions == 0)
                {
                    string buildRoot = folder;
                    var slnInSingle = Directory.GetFiles(folder, "*.sln", SearchOption.AllDirectories);
                    if (slnInSingle.Length > 0)
                    {
                        buildRoot = Path.GetDirectoryName(slnInSingle[0]) ?? folder;
                    }

                    buildOk = await Task.Run(() => BuildChecker.TryBuild(buildRoot));
                    await Task.Run(() => BuildChecker.Clean(buildRoot));
                }

                // Kiểm tra mô hình 3 lớp bằng cách đếm số .csproj
                int projectCount = Directory.GetFiles(folder, "*.csproj", SearchOption.AllDirectories).Length;
                bool modelViolation = projectCount > 0 && projectCount < 3;
                bool suspicious = projectCount > 3;

                foreach (var s in Submissions)
                {
                    if (modelViolation)
                    {
                        s.IsValid = false;
                        s.ViolationReason = AppendReason(s.ViolationReason, $"Mô hình 3 lớp: hiện tại {projectCount} lớp");
                    }
                    if (!buildOk)
                    {
                        s.IsSuspicious = true;
                        s.ViolationReason = AppendReason(s.ViolationReason, "Build thất bại");
                    }
                    if (suspicious)
                    {
                        s.IsSuspicious = true;
                        s.ViolationReason = AppendReason(s.ViolationReason, $"Mô hình 3 lớp: hiện tại {projectCount} lớp (khả nghi)");
                    }
                }

                // Refresh collection to ensure UI updates
                Submissions = new ObservableCollection<Submission>(Submissions.ToList());

                UpdateStatistics();

                StatusMessage = $"Quét hoàn tất! Tổng file .cs: {TotalSubmissions}. Hợp lệ: {ValidSubmissions}, Vi phạm: {ViolationSubmissions}";

                System.Windows.MessageBox.Show(
                    $"Quét hoàn tất!\n\n" +
                    $"Tổng số file .cs: {TotalSubmissions}\n" +
                    $"Hợp lệ: {ValidSubmissions}\n" +
                    $"Vi phạm: {ViolationSubmissions}\n" +
                    $"Có từ cấm: {BannedWordSubmissions}",
                    "Kết quả quét",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi quét:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private bool CanScan(object? parameter)
        {
            return !string.IsNullOrEmpty(SelectedFolderPath) && Directory.Exists(SelectedFolderPath) && !IsProcessing;
        }

        private bool CanScanAllSolutions(object? parameter)
        {
            return !IsProcessing;
        }

        private async void ScanAllSolutions(object? parameter)
        {
            try
            {
                using var dialog = new System.Windows.Forms.FolderBrowserDialog
                {
                    Description = "Chọn thư mục A (chứa các thư mục con B của thí sinh)",
                    ShowNewFolderButton = false
                };

                var result = dialog.ShowDialog();
                if (result != System.Windows.Forms.DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
                    return;

                var rootA = dialog.SelectedPath;
                SelectedFolderPath = rootA; // hiển thị đường dẫn thư mục A lên TextBox
                IsProcessing = true;
                StatusMessage = "Đang quét toàn bộ...";
                ProgressValue = 0;

                var bannedWords = BannedWordViewModel.GetBannedWordsList();
                var studentFolders = Directory.GetDirectories(rootA, "*", SearchOption.TopDirectoryOnly).ToList();
                // Chỉ lấy các thư mục con B có .sln hoặc .csproj bên trong
                var candidateFolders = studentFolders
                    .Where(b => Directory.GetFiles(b, "*.sln", SearchOption.AllDirectories).Length > 0 
                             || Directory.GetFiles(b, "*.csproj", SearchOption.AllDirectories).Length > 0)
                    .ToList();

                if (candidateFolders.Count <= 1)
                {
                    System.Windows.MessageBox.Show(
                        "Bạn đang ở chế độ quét nhiều dự án nhưng chỉ phát hiện 1 (hoặc 0) bài làm.\nHãy dùng 'Quét một dự án'.",
                        "Không đủ bài để quét nhiều",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Warning);
                    return;
                }

                Submissions.Clear();

                int total = candidateFolders.Count;
                int processed = 0;
                var results = new System.Collections.Concurrent.ConcurrentBag<Submission>();
                var maxConcurrent = Math.Max(1, Environment.ProcessorCount - 1);
                using var sem = new System.Threading.SemaphoreSlim(maxConcurrent);

                var tasks = candidateFolders.Select(async bFolder =>
                {
                    await sem.WaitAsync();
                    try
                    {
                        var studentName = Path.GetFileName(bFolder);

                        var scanResult = await Task.Run(() => _bannedScanner.ScanFolder(bFolder, bannedWords));
                        var hasSourceCode = Directory.GetFiles(bFolder, "*.sln", SearchOption.AllDirectories).Length > 0;

						var hasAnyForbidden = scanResult.Matches.Any();
                        var distinctKeywords = scanResult.Matches
                            .SelectMany(m => m.MatchedKeywords)
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

                        // Try pick solution name if exists
                        string fileName = "";
                        var slns = Directory.GetFiles(bFolder, "*.sln", SearchOption.AllDirectories);
                        string buildRoot = bFolder;
                        bool buildOk = true;
                        if (slns.Length > 0)
                        {
                            fileName = Path.GetFileName(slns[0]);
                            buildRoot = Path.GetDirectoryName(slns[0]) ?? bFolder;
                        }

                        // Tối ưu: nếu đã có từ cấm thì bỏ qua build (đã là vi phạm)
                        if (!hasAnyForbidden)
                        {
                            buildOk = await Task.Run(() => BuildChecker.TryBuild(buildRoot));
                            await Task.Run(() => BuildChecker.Clean(buildRoot));
                        }

                        int projectCount = Directory.GetFiles(bFolder, "*.csproj", SearchOption.AllDirectories).Length;
                        bool modelViolation = projectCount > 0 && projectCount < 3;
                        bool suspicious = projectCount > 3;

                        results.Add(new Submission
                        {
                            StudentId = "-",
                            StudentName = studentName,
                            FilePath = bFolder,
                            FileName = string.IsNullOrEmpty(fileName) ? studentName : fileName,
                            HasSourceCode = hasSourceCode && slns.Length > 0,
							HasBannedWords = hasAnyForbidden,
                            IsValid = hasSourceCode && !hasAnyForbidden && !modelViolation,
                            IsSuspicious = (!buildOk) || suspicious,
                            ViolationReason = ComposeViolation(hasSourceCode, hasAnyForbidden, distinctKeywords, buildOk, projectCount),
                            BannedWordsFound = distinctKeywords
                        });
                    }
                    finally
                    {
                        System.Threading.Interlocked.Increment(ref processed);
                        var percent = processed * 100 / Math.Max(1, total);
                        System.Windows.Application.Current?.Dispatcher?.Invoke(() =>
                        {
                            ProgressValue = percent;
                            StatusMessage = $"Đang quét toàn bộ... {ProgressValue}%";
                        });
                        sem.Release();
                    }
                }).ToList();

                await System.Threading.Tasks.Task.WhenAll(tasks);

                foreach (var sub in results.OrderBy(s => s.StudentName))
                {
                    Submissions.Add(sub);
                }

                UpdateStatistics();
                StatusMessage = $"Hoàn tất quét: {Submissions.Count} bài (theo thư mục thí sinh).";
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi quét toàn bộ:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private static string ComposeViolation(bool hasSourceCode, bool hasForbidden, List<string> keywords, bool buildOk, int projectCount)
        {
            var reasons = new List<string>();

			// Kiểm tra không nộp source code
			if (!hasSourceCode)
			{
				reasons.Add("KHÔNG NỘP SOURCE CODE (không tìm thấy file .sln)");
				return string.Join("; ", reasons); // Trả về ngay vì không cần kiểm tra thêm
			}

			if (hasForbidden && keywords.Count > 0)
            {
                reasons.Add($"Chứa từ cấm: {string.Join(", ", keywords)}");
            }
            if (!buildOk)
            {
                reasons.Add("Build thất bại");
            }
            if (projectCount > 0)
            {
                if (projectCount < 3)
                    reasons.Add($"Mô hình 3 lớp: hiện tại {projectCount} lớp");
                else if (projectCount > 3)
                    reasons.Add($"Mô hình 3 lớp: hiện tại {projectCount} lớp (khả nghi)");
            }
            return string.Join("; ", reasons);
        }

        private static string AppendReason(string original, string add)
        {
            if (string.IsNullOrWhiteSpace(add)) return original;
            if (string.IsNullOrWhiteSpace(original)) return add;
            // Tránh thêm trùng lặp
            if (original.Split(';').Select(s => s.Trim()).Contains(add)) return original;
            return original + "; " + add;
        }

        private bool CanConfirmNamingTemplate(object? parameter) => true;

        private void ConfirmNamingTemplate(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(NamingTemplate))
            {
                NamingTemplateExample = "Chưa có mẫu tên.";
                return;
            }
            var example = ExpandNamingTemplate(NamingTemplate, "SE123456", "Nguyen Van A");
            NamingTemplateExample = $"Ví dụ: {example}";
            System.Windows.MessageBox.Show(
                $"Mẫu đã lưu: {NamingTemplate}\n\nVí dụ kiểm tra với SE123456, Nguyen Van A:\n{example}",
                "Xác nhận mẫu tên",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        private string ExpandNamingTemplate(string template, string studentId, string studentName)
        {
            if (string.IsNullOrWhiteSpace(template)) return string.Empty;
            var sanitizedName = SanitizeName(studentName);
            return template
                .Replace("{ID6}", studentId)
                .Replace("{NAME}", sanitizedName);
        }

        private string SanitizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return string.Empty;
            name = name.Trim();
            // Remove diacritics
            var normalized = name.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (var c in normalized)
            {
                var uc = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            var noDiacritics = sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
            // Remove spaces and non-alphanumerics
            var filtered = new string(noDiacritics.Where(ch => char.IsLetterOrDigit(ch)).ToArray());
            return filtered;
        }

        private bool CheckNaming(string rootPath, string expectedName)
        {
            // Chỉ kiểm tra tên project/solution: .sln, .csproj hoặc thư mục gốc.
            if (string.IsNullOrWhiteSpace(expectedName) || !Directory.Exists(rootPath)) return true;
            try
            {
                bool expectWithExtension = expectedName.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
                                           || expectedName.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);

                // Chuyển template thành Regex: '#' -> \d (một chữ số), các ký tự khác escape
                string regexPattern = TemplateToRegex(expectedName);
                var regex = new Regex("^" + regexPattern + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

                var allSln = Directory.GetFiles(rootPath, "*.sln", SearchOption.AllDirectories)
                    .Select(Path.GetFileName)
                    .Where(f => f != null)
                    .ToList();
                var allProj = Directory.GetFiles(rootPath, "*.csproj", SearchOption.AllDirectories)
                    .Select(Path.GetFileName)
                    .Where(f => f != null)
                    .ToList();

                if (expectWithExtension)
                {
                    // So khớp bao gồm extension
                    return allSln.Any(f => regex.IsMatch(f!)) || allProj.Any(f => regex.IsMatch(f!));
                }
                else
                {
                    // So khớp base name và tên thư mục gốc
                    var slnBases = allSln.Select(f => Path.GetFileNameWithoutExtension(f)).Where(f => f != null).ToList();
                    var projBases = allProj.Select(f => Path.GetFileNameWithoutExtension(f)).Where(f => f != null).ToList();
                    var rootFolderName = Path.GetFileName(rootPath) ?? string.Empty;

                    return regex.IsMatch(rootFolderName)
                           || slnBases.Any(f => regex.IsMatch(f!))
                           || projBases.Any(f => regex.IsMatch(f!));
                }
            }
            catch
            {
                return true; // tránh gây fail toàn bộ nếu lỗi IO
            }
        }

        private static string TemplateToRegex(string template)
        {
            if (string.IsNullOrEmpty(template)) return string.Empty;
            var sb = new System.Text.StringBuilder(template.Length * 2);
            foreach (var ch in template)
            {
                if (ch == '#')
                {
                    sb.Append("\\d");
                }
                else
                {
                    sb.Append(Regex.Escape(ch.ToString()));
                }
            }
            return sb.ToString();
        }

        private async void ExportToExcel(object? parameter)
        {
            try
            {
                IsProcessing = true;
                StatusMessage = "Đang xuất Excel...";
                ProgressValue = 0;

                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "Lưu file Excel",
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"Submissions_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Convert to DTOs
                    var submissionDtos = Submissions.Select(s => new SubmissionDto
                    {
                        FilePath = s.FilePath,
                        FileName = s.FileName,
                        StudentId = s.StudentId,
                        StudentName = s.StudentName,
                        IsValid = s.IsValid,
                        IsDuplicate = s.IsDuplicate,
                        HasBannedWords = s.HasBannedWords,
                        BannedWordsFound = s.BannedWordsFound,
                        ViolationReason = s.ViolationReason,
                        Status = s.Status,
                        ContentHash = s.ContentHash
                    }).ToList();

                    var request = new ExportExcelRequest
                    {
                        Submissions = submissionDtos,
                        OutputPath = saveDialog.FileName,
                        ValidOnly = false
                    };

                    var response = await _apiClient.ExportToExcelAsync(request);

                    if (!response.Success)
                    {
                        throw new Exception(response.Message);
                    }

                    var filePath = response.FilePath;

                    ProgressValue = 100;
                    StatusMessage = "Xuất Excel thành công!";

                    System.Windows.MessageBox.Show($"Đã xuất file Excel thành công!\n{filePath}", "Thành công",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

                    // Open file
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi khi xuất Excel:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
                ProgressValue = 0;
            }
        }

        private bool CanExport(object? parameter)
        {
            return Submissions.Any() && !IsProcessing;
        }

        private async void UpdateExcelComments(object? parameter)
        {
            if (_currentExamArchive == null || string.IsNullOrEmpty(_currentExamArchive.ExcelFilePath))
            {
                System.Windows.MessageBox.Show(
                    "Không tìm thấy file Excel marking sheet!",
                    "Thông báo",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                IsProcessing = true;
                StatusMessage = "Đang cập nhật comment vào Excel...";
                ProgressValue = 50;

                // Convert Submissions to SubmissionDto
                var submissionDtos = Submissions.Select(s => new SubmissionDto
                {
                    FilePath = s.FilePath,
                    FileName = s.FileName,
                    StudentId = s.StudentId,
                    StudentName = s.StudentName,
                    IsValid = s.IsValid,
                    IsDuplicate = s.IsDuplicate,
                    IsSuspicious = s.IsSuspicious,
                    HasBannedWords = s.HasBannedWords,
                    HasSourceCode = s.HasSourceCode,
                    BannedWordsFound = s.BannedWordsFound.ToList(),
                    ViolationReason = s.ViolationReason,
                    Status = s.Status,
                    ContentHash = s.ContentHash
                }).ToList();

                var request = new UpdateExcelCommentsRequest
                {
                    ExcelFilePath = _currentExamArchive.ExcelFilePath,
                    Submissions = submissionDtos
                };

                var response = await _apiClient.UpdateExcelCommentsAsync(request);

                if (!response.Success)
                {
                    throw new Exception(response.Message);
                }

                ProgressValue = 100;
                StatusMessage = "Cập nhật Excel thành công!";
                var result = System.Windows.MessageBox.Show(
            $"Đã cập nhật comment thành công vào:\n{Path.GetFileName(_currentExamArchive.ExcelFilePath)}\n\n" +
            $"Bạn có muốn mở file Excel không?",
            "Thành công",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Information);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = _currentExamArchive.ExcelFilePath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show(
                    $"Lỗi khi cập nhật Excel:\n{ex.Message}",
                    "Lỗi",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

		private bool CanUpdateExcelComments(object? parameter)
		{
			return _currentExamArchive != null &&
				   !string.IsNullOrEmpty(_currentExamArchive.ExcelFilePath) &&
				   File.Exists(_currentExamArchive.ExcelFilePath) &&
				   Submissions.Any() &&
				   !IsProcessing;
		}

        /// <summary>
        /// Đóng gói và upload bài thi hợp lệ + Excel lên Google Drive
        /// </summary>
        private async void PackageAndUpload(object? parameter)
        {
            if (_currentExamArchive == null)
            {
                System.Windows.MessageBox.Show(
                    "Vui lòng xử lý file thi trước!",
                    "Thông báo",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            // Lọc các bài hợp lệ
            var validSubmissions = Submissions.Where(s => s.IsValid && !s.IsDuplicate).ToList();

            if (validSubmissions.Count == 0)
            {
                System.Windows.MessageBox.Show(
                    "Không có bài làm hợp lệ nào để upload!",
                    "Thông báo",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            // Xác nhận với người dùng
            var confirmResult = System.Windows.MessageBox.Show(
                $"Bạn có muốn đóng gói và upload lên Google Drive?\n\n" +
                $"Nội dung package:\n" +
                $"  • {validSubmissions.Count} bài làm HỢP LỆ (từ {Submissions.Count} bài)\n" +
                $"  • File Excel marking sheet (đã cập nhật comment)\n" +
                $"  • File README tổng hợp\n\n" +
                $"Lưu ý: Chỉ bài làm hợp lệ (không vi phạm) mới được upload.",
                "Xác nhận upload",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirmResult != System.Windows.MessageBoxResult.Yes)
                return;

            try
            {
                IsProcessing = true;
                StatusMessage = "Đang đóng gói bài thi hợp lệ...";
                ProgressValue = 0;

                // Convert Submissions to SubmissionDto
                var validSubmissionDtos = validSubmissions.Select(s => new SubmissionDto
                {
                    FilePath = s.FilePath,
                    FileName = s.FileName,
                    StudentId = s.StudentId,
                    StudentName = s.StudentName,
                    IsValid = s.IsValid,
                    IsDuplicate = s.IsDuplicate,
                    IsSuspicious = s.IsSuspicious,
                    HasBannedWords = s.HasBannedWords,
                    HasSourceCode = s.HasSourceCode,
                    BannedWordsFound = s.BannedWordsFound.ToList(),
                    ViolationReason = s.ViolationReason,
                    Status = s.Status,
                    ContentHash = s.ContentHash
                }).ToList();

                var studentDtos = _currentExamArchive.Students.Select(s => new StudentInfoDto
                {
                    StudentId = s.StudentId,
                    StudentName = s.FolderName,
                    SolutionZipPath = s.SolutionZipPath,
                    IsExtracted = s.IsExtracted
                }).ToList();

                var request = new PackageAndUploadRequest
                {
                    ExamName = _currentExamArchive.ExamName,
                    ExcelFilePath = _currentExamArchive.ExcelFilePath,
                    TotalStudents = _currentExamArchive.TotalStudents,
                    ValidSubmissions = validSubmissionDtos,
                    Students = studentDtos
                };

                ProgressValue = 25;
                StatusMessage = "Đang gửi request đến API...";

                // Call API to package and upload
                var response = await _apiClient.PackageAndUploadAsync(request);

                if (!response.Success)
                {
                    throw new Exception(response.Message);
                }

                ProgressValue = 100;
                StatusMessage = "Upload thành công!";

                var successMessage =
                    $"✓ Upload thành công lên Google Drive!\n\n" +
                    $"Package: {response.PackageFilePath}\n" +
                    $"Kích thước: {response.FileSizeMB:F2} MB\n" +
                    $"Bài hợp lệ: {validSubmissions.Count}/{Submissions.Count}\n" +
                    $"Link: {response.DriveLink}\n\n" +
                    $"Link đã được copy vào clipboard!";

                System.Windows.MessageBox.Show(
                    successMessage,
                    "Thành công",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);

                // Copy link to clipboard
                System.Windows.Clipboard.SetText(response.DriveLink);
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                    System.Windows.MessageBox.Show(
                        $"Lỗi khi đóng gói và upload:\n{ex.Message}",
                        "Lỗi",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

		private bool CanPackageAndUpload(object? parameter)
		{
			return _currentExamArchive != null &&
				   Submissions.Any(s => s.IsValid && !s.IsDuplicate) &&
				   !IsProcessing;
		}

		private async void GitHubUpload(object? parameter)
		{
			if (_currentExamArchive == null)
			{
				System.Windows.MessageBox.Show(
					"Vui lòng xử lý file thi trước!",
					"Thông báo",
					System.Windows.MessageBoxButton.OK,
					System.Windows.MessageBoxImage.Warning);
				return;
			}

			// Filter valid submissions
			var validSubmissions = Submissions.Where(s => s.IsValid && !s.IsDuplicate).ToList();

			if (validSubmissions.Count == 0)
			{
				System.Windows.MessageBox.Show(
					"Không có bài làm hợp lệ nào để upload!",
					"Thông báo",
					System.Windows.MessageBoxButton.OK,
					System.Windows.MessageBoxImage.Warning);
				return;
			}

			// Check GitHub CLI installation
			if (!_githubService.IsGitHubCliInstalled())
			{
				var installResult = System.Windows.MessageBox.Show(
					"GitHub CLI (gh) chưa được cài đặt!\n\n" +
					"GitHub CLI là công cụ cần thiết để tự động tạo repository và upload code.\n\n" +
					"Bạn có muốn mở trang tải về GitHub CLI không?",
					"Yêu cầu cài đặt",
					System.Windows.MessageBoxButton.YesNo,
					System.Windows.MessageBoxImage.Warning);

				if (installResult == System.Windows.MessageBoxResult.Yes)
				{
					System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
					{
						FileName = "https://cli.github.com/",
						UseShellExecute = true
					});
				}
				return;
			}

			// Check GitHub authentication
			if (!_githubService.IsAuthenticated())
			{
				var authResult = System.Windows.MessageBox.Show(
					"Chưa đăng nhập GitHub CLI!\n\n" +
					"Vui lòng chạy lệnh sau trong terminal:\n" +
					"gh auth login\n\n" +
					"Bạn có muốn mở terminal để đăng nhập không?",
					"Yêu cầu đăng nhập",
					System.Windows.MessageBoxButton.YesNo,
					System.Windows.MessageBoxImage.Warning);

				if (authResult == System.Windows.MessageBoxResult.Yes)
				{
					_githubService.Authenticate();
				}
				return;
			}

			// Check repository creation permission
			if (!_githubService.HasRepoPermission())
			{
				var permResult = System.Windows.MessageBox.Show(
					"GitHub CLI chưa có quyền tạo repository!\n\n" +
					"Vui lòng chạy lệnh sau để cấp quyền 'repo':\n" +
					"gh auth refresh -s repo\n\n" +
					"Bạn có muốn mở terminal để cấp quyền không?",
					"Thiếu quyền truy cập",
					System.Windows.MessageBoxButton.YesNo,
					System.Windows.MessageBoxImage.Warning);

				if (permResult == System.Windows.MessageBoxResult.Yes)
				{
					System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
					{
						FileName = "powershell.exe",
						Arguments = "-NoExit -Command \"Write-Host 'Chạy lệnh: gh auth refresh -s repo' -ForegroundColor Yellow\"",
						UseShellExecute = true
					});
				}
				return;
			}

			// Confirm with user
			var examName = _currentExamArchive.ExamName;
			var confirmResult = System.Windows.MessageBox.Show(
				$"Bạn có muốn tạo GitHub repository và upload code?\n\n" +
				$"Repository: {examName}\n" +
				$"Bài hợp lệ: {validSubmissions.Count}/{Submissions.Count}\n\n" +
				$"Nội dung:\n" +
				$"  • {validSubmissions.Count} bài làm hợp lệ (source code)\n" +
				$"  • README.md với bảng thống kê\n" +
				$"  • .gitignore cho C# projects\n\n" +
				$"Lưu ý: Chỉ source code được upload (không có bin/obj/.vs)",
				"Xác nhận tạo GitHub repo",
				System.Windows.MessageBoxButton.YesNo,
				System.Windows.MessageBoxImage.Question);

			if (confirmResult != System.Windows.MessageBoxResult.Yes)
				return;

			try
			{
				IsProcessing = true;
				StatusMessage = "Đang chuẩn bị upload lên GitHub...";
				ProgressValue = 0;

				var progress = new Progress<string>(msg =>
				{
					StatusMessage = msg;
					// Simulate progress
					if (msg.Contains("Đang copy"))
						ProgressValue = 20;
					else if (msg.Contains("Đang tạo README"))
						ProgressValue = 40;
					else if (msg.Contains("Đang khởi tạo Git"))
						ProgressValue = 60;
					else if (msg.Contains("Đang tạo repository"))
						ProgressValue = 80;
					else if (msg.Contains("Đang push"))
						ProgressValue = 90;
				});

				var repoUrl = await Task.Run(() =>
					_githubService.CreateRepoAndPushSubmissions(
						examName,
						validSubmissions,
						_currentExamArchive,
						progress));

				ProgressValue = 100;
				StatusMessage = "Upload GitHub thành công!";

				var successMessage =
					$"✓ Đã tạo GitHub repository thành công!\n\n" +
					$"Repository: {examName}\n" +
					$"Bài hợp lệ: {validSubmissions.Count}/{Submissions.Count}\n" +
					$"URL: {repoUrl}\n\n" +
					$"Link đã được copy vào clipboard!\n\n" +
					$"Bạn có thể review code trực tiếp trên GitHub.";

				System.Windows.MessageBox.Show(
					successMessage,
					"Thành công",
					System.Windows.MessageBoxButton.OK,
					System.Windows.MessageBoxImage.Information);

				// Copy link to clipboard
				System.Windows.Clipboard.SetText(repoUrl);

				// Open in browser
				var openBrowserResult = System.Windows.MessageBox.Show(
					"Bạn có muốn mở repository trong trình duyệt?",
					"Mở GitHub",
					System.Windows.MessageBoxButton.YesNo,
					System.Windows.MessageBoxImage.Question);

				if (openBrowserResult == System.Windows.MessageBoxResult.Yes)
				{
					System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
					{
						FileName = repoUrl,
						UseShellExecute = true
					});
				}
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi: " + ex.Message;
				System.Windows.MessageBox.Show(
					$"Lỗi khi upload lên GitHub:\n\n{ex.Message}\n\n" +
					$"Vui lòng kiểm tra:\n" +
					$"  • GitHub CLI đã được cài đặt (gh --version)\n" +
					$"  • Đã đăng nhập GitHub (gh auth status)\n" +
					$"  • Có quyền tạo repository",
					"Lỗi",
					System.Windows.MessageBoxButton.OK,
					System.Windows.MessageBoxImage.Error);
			}
			finally
			{
				IsProcessing = false;
			}
		}

		private bool CanGitHubUpload(object? parameter)
		{
			return _currentExamArchive != null &&
				   Submissions.Any(s => s.IsValid && !s.IsDuplicate) &&
				   !IsProcessing;
		}

		private async void CompressAndUpload(object? parameter)
        {
            try
            {
                IsProcessing = true;
                StatusMessage = "Đang chuẩn bị file để nén và upload...";
                ProgressValue = 0;

                // Create temp folder for valid submissions
                var validFolder = Path.Combine(Path.GetTempPath(), "ValidSubmissions_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                Directory.CreateDirectory(validFolder);

                // Copy valid submissions
                var validSubmissions = Submissions.Where(s => s.IsValid && !s.IsDuplicate).ToList();

                await Task.Run(() =>
                {
                    foreach (var submission in validSubmissions)
                    {
                        var destFile = Path.Combine(validFolder, submission.FileName);
                        File.Copy(submission.FilePath, destFile, true);
                    }
                });

                ProgressValue = 30;
                StatusMessage = "Đang nén file...";

                // Compress
                var zipPath = Path.Combine(Path.GetTempPath(), $"ValidSubmissions_{DateTime.Now:yyyyMMdd_HHmmss}.zip");
                await Task.Run(() => _compressionService.CompressFolder(validFolder, zipPath));

                ProgressValue = 60;
                StatusMessage = "Đang upload lên Google Drive...";

                // Upload to Drive
                var driveInitResponse = await _apiClient.InitializeGoogleDriveAsync();

                if (!driveInitResponse.Success)
                {
                    System.Windows.MessageBox.Show(
                        "Không thể kết nối Google Drive.\n" +
                        "Vui lòng tạo file credentials.json từ Google Cloud Console và đặt vào thư mục ứng dụng.",
                        "Thông báo",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Warning);

                    StatusMessage = "File đã được nén tại: " + zipPath;
                    ProgressValue = 100;

                    // Open folder
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{zipPath}\"");
                    return;
                }

                var progress = new Progress<int>(percent =>
                {
                    ProgressValue = 60 + (percent * 40 / 100);
                    StatusMessage = $"Đang upload... {percent}%";
                });

                var uploadRequest = new GoogleDriveUploadRequest
                {
                    FilePath = zipPath,
                    FileName = Path.GetFileName(zipPath)
                };
                
                var uploadResponse = await _apiClient.UploadToGoogleDriveAsync(uploadRequest);

                if (uploadResponse.Success && !string.IsNullOrEmpty(uploadResponse.WebViewLink))
                {
                    ProgressValue = 100;
                    StatusMessage = "Upload thành công!";

                    System.Windows.MessageBox.Show(
                        $"Upload thành công!\n\n" +
                        $"File: {Path.GetFileName(zipPath)}\n" +
                        $"Link: {uploadResponse.WebViewLink}\n\n" +
                        $"Số bài hợp lệ: {validSubmissions.Count}",
                        "Thành công",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Information);

                    // Copy link to clipboard
                    System.Windows.Clipboard.SetText(uploadResponse.WebViewLink);
                }
                else
                {
                    throw new Exception("Upload thất bại");
                }

                // Cleanup
                try
                {
                    Directory.Delete(validFolder, true);
                }
                catch { }
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi: " + ex.Message;
                System.Windows.MessageBox.Show($"Lỗi:\n{ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private bool CanCompressAndUpload(object? parameter)
        {
            return Submissions.Any(s => s.IsValid && !s.IsDuplicate) && !IsProcessing;
        }

        private void ClearResults(object? parameter)
        {
            // Nếu có exam archive đang được xử lý, hỏi xem có muốn xóa folder extracted không
            if (_currentExamArchive != null && Directory.Exists(_currentExamArchive.ExtractedRootPath))
            {
                try
                {
                    // Tính tổng dung lượng folder extracted
                    var dirInfo = new DirectoryInfo(_currentExamArchive.ExtractedRootPath);
                    var totalSize = dirInfo.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
                    var totalSizeMB = totalSize / (1024.0 * 1024.0);

                    var confirmResult = System.Windows.MessageBox.Show(
                        $"Bạn có muốn xóa toàn bộ folder đã giải nén không?\n\n" +
                        $"📦 File thi: {Path.GetFileName(_currentExamArchive.ArchivePath)}\n" +
                        $"📁 Folder extracted: {Path.GetFileName(_currentExamArchive.ExtractedRootPath)}\n" +
                        $"📊 Tổng dung lượng: {totalSizeMB:F2} MB\n" +
                        $"👥 Số sinh viên: {_currentExamArchive.TotalStudents}\n\n" +
                        $"⚠️ Lưu ý: Sau khi xóa, bạn cần chọn và xử lý lại file thi nếu muốn quét lại.",
                        "Xác nhận xóa folder extracted",
                        System.Windows.MessageBoxButton.YesNo,
                        System.Windows.MessageBoxImage.Question);

                    if (confirmResult == System.Windows.MessageBoxResult.Yes)
                    {
                        StatusMessage = "Đang xóa folder extracted...";

                        // Xóa toàn bộ folder đã giải nén
                        Directory.Delete(_currentExamArchive.ExtractedRootPath, recursive: true);

                        StatusMessage = $"Đã xóa folder extracted (tiết kiệm {totalSizeMB:F2} MB)";

                        System.Windows.MessageBox.Show(
                            $"✓ Đã xóa toàn bộ folder extracted thành công!\n\n" +
                            $"Tiết kiệm: {totalSizeMB:F2} MB\n" +
                            $"Đã xóa: {_currentExamArchive.TotalStudents} bài làm sinh viên",
                            "Thành công",
                            System.Windows.MessageBoxButton.OK,
                            System.Windows.MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(
                        $"Lỗi khi xóa folder extracted:\n{ex.Message}\n\nCó thể folder đang được sử dụng bởi process khác.",
                        "Lỗi",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Error);
                }
            }

            // Xóa kết quả quét và reset UI
            Submissions.Clear();
            SelectedFolderPath = string.Empty;
            SelectedExamArchivePath = string.Empty;
            _currentExamArchive = null;

            UpdateStatistics();
            UpdateExamStatistics();

            StatusMessage = "Đã xóa kết quả và reset ứng dụng";
            ProgressValue = 0;
        }

        private bool CanClearResults(object? parameter)
        {
            return Submissions.Any() && !IsProcessing;
        }

		/// <summary>
		/// Clean up old temporary folders created by the application
		/// </summary>
		private void CleanupOldTempFolders()
		{
			try
			{
				var tempPath = Path.GetTempPath();
				var patterns = new[] { "ExamArchive_*", "ValidSubmissions_*", "Package_*" };
				
				int deletedCount = 0;
				long deletedSize = 0;

				foreach (var pattern in patterns)
				{
					var folders = Directory.GetDirectories(tempPath, pattern);
					foreach (var folder in folders)
					{
						try
						{
							// Only delete folders older than 1 hour
							var folderInfo = new DirectoryInfo(folder);
							if ((DateTime.Now - folderInfo.CreationTime).TotalHours > 1)
							{
								var size = folderInfo.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
								Directory.Delete(folder, true);
								deletedCount++;
								deletedSize += size;
							}
						}
						catch
						{
							// Ignore if folder is in use
						}
					}
				}

				if (deletedCount > 0)
				{
					var sizeMB = deletedSize / (1024.0 * 1024.0);
					System.Diagnostics.Debug.WriteLine($"Cleaned up {deletedCount} temp folders ({sizeMB:F2} MB)");
				}
			}
			catch
			{
				// Ignore cleanup errors
			}
		}

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(TotalSubmissions));
            OnPropertyChanged(nameof(ValidSubmissions));
            OnPropertyChanged(nameof(DuplicateSubmissions));
            OnPropertyChanged(nameof(ViolationSubmissions));
            OnPropertyChanged(nameof(BannedWordSubmissions));
        }
    }
}
