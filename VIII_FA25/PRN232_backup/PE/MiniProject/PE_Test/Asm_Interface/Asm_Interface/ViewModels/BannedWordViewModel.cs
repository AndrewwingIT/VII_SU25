using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Asm_Interface.Commands;
using Asm_Interface.Models;
using Asm_Interface.Services;
using Asm_Interface.Contracts.DTOs;

namespace Asm_Interface.ViewModels
{
    public class BannedWordViewModel : BaseViewModel
    {
        private readonly ApiClient _apiClient;
        private ObservableCollection<BannedWord> _bannedWords;
        private BannedWord? _selectedBannedWord;
        private string _newWord = string.Empty;

        public ObservableCollection<BannedWord> BannedWords
        {
            get => _bannedWords;
            set => SetProperty(ref _bannedWords, value);
        }

        public BannedWord? SelectedBannedWord
        {
            get => _selectedBannedWord;
            set => SetProperty(ref _selectedBannedWord, value);
        }

        public string NewWord
        {
            get => _newWord;
            set => SetProperty(ref _newWord, value);
        }

        public ICommand AddWordCommand { get; }
        public ICommand RemoveWordCommand { get; }
    public ICommand ImportWordsCommand { get; }
    public ICommand GenerateSamplesCommand { get; }

        public BannedWordViewModel()
        {
            _apiClient = new ApiClient();
            _bannedWords = new ObservableCollection<BannedWord>();
            
            // Initialize with sample banned words
            InitializeSampleBannedWords();

            AddWordCommand = new RelayCommand(AddWord, CanAddWord);
            RemoveWordCommand = new RelayCommand(RemoveWord, CanRemoveWord);
            ImportWordsCommand = new RelayCommand(async o => await ImportWords(o));
            GenerateSamplesCommand = new RelayCommand(async o => await GenerateSamples(o));
        }

        private void InitializeSampleBannedWords()
        {
            BannedWords.Add(new BannedWord("cheat"));
            BannedWords.Add(new BannedWord("copy"));
            BannedWords.Add(new BannedWord("stackoverflow"));
            BannedWords.Add(new BannedWord("chatgpt"));
        }

        private void AddWord(object? parameter)
        {
            if (!string.IsNullOrWhiteSpace(NewWord))
            {
                var trimmedWord = NewWord.Trim().ToLower();
                if (!BannedWords.Any(w => w.Word.Equals(trimmedWord, StringComparison.OrdinalIgnoreCase)))
                {
                    BannedWords.Add(new BannedWord(trimmedWord));
                    NewWord = string.Empty;
                }
                else
                {
                    System.Windows.MessageBox.Show("Từ này đã tồn tại trong danh sách!", "Thông báo", 
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            }
        }

        private bool CanAddWord(object? parameter)
        {
            return !string.IsNullOrWhiteSpace(NewWord);
        }

        private void RemoveWord(object? parameter)
        {
            if (SelectedBannedWord != null)
            {
                BannedWords.Remove(SelectedBannedWord);
            }
        }

        private bool CanRemoveWord(object? parameter)
        {
            return SelectedBannedWord != null;
        }

        public List<string> GetBannedWordsList()
        {
            return BannedWords.Select(w => w.Word).ToList();
        }

        private async Task ImportWords(object? parameter)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Chọn file import từ cấm",
                Filter = "Text (*.txt)|*.txt|Excel (*.xlsx)|*.xlsx|Word (*.docx)|*.docx|Tất cả (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var request = new LoadBannedWordsRequest { FilePath = dialog.FileName };
                    var response = await _apiClient.LoadBannedWordsAsync(request);
                    
                    if (!response.Success)
                    {
                        System.Windows.MessageBox.Show($"Lỗi: {response.Message}", "Lỗi",
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        return;
                    }

                    var words = response.BannedWords;
                    if (words.Count == 0)
                    {
                        System.Windows.MessageBox.Show("Không tìm thấy từ hợp lệ để import.", "Thông báo",
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                        return;
                    }

                    int before = BannedWords.Count;
                    foreach (var w in words)
                    {
                        if (!BannedWords.Any(x => x.Word.Equals(w, StringComparison.OrdinalIgnoreCase)))
                        {
                            BannedWords.Add(new BannedWord(w));
                        }
                    }
                    int added = BannedWords.Count - before;
                    int skipped = words.Count - added;

                    System.Windows.MessageBox.Show($"Đã import {added} từ mới. Bỏ qua {skipped} từ trùng hoặc không hợp lệ.", "Kết quả",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Lỗi import: {ex.Message}", "Lỗi",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private async Task GenerateSamples(object? parameter)
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Chọn thư mục để lưu 3 file mẫu (TXT/DOCX/XLSX)",
                ShowNewFolderButton = true
            };

            var result = dialog.ShowDialog();
            if (result != System.Windows.Forms.DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
                return;

            try
            {
                string folder = dialog.SelectedPath;
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                var txtPath = System.IO.Path.Combine(folder, $"banned_words_sample_{timestamp}.txt");
                var xlsxPath = System.IO.Path.Combine(folder, $"banned_words_sample_{timestamp}.xlsx");
                var docxPath = System.IO.Path.Combine(folder, $"banned_words_sample_{timestamp}.docx");

                await _apiClient.CreateSampleTxtAsync(txtPath);
                await _apiClient.CreateSampleExcelAsync(xlsxPath);
                await _apiClient.CreateSampleDocxAsync(docxPath);

                System.Windows.MessageBox.Show(
                    $"Đã tạo 3 file mẫu:\n- {txtPath}\n- {xlsxPath}\n- {docxPath}",
                    "Thành công",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Lỗi khi tạo file mẫu: {ex.Message}", "Lỗi",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
