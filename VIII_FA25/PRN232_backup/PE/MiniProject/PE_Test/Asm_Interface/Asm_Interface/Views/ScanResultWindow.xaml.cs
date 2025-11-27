using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Asm_Interface.Models;

namespace Asm_Interface.Views
{
    public partial class ScanResultWindow : Window, System.ComponentModel.INotifyPropertyChanged
    {
        public List<ScanResultRow> Results { get; }
        public List<FileMatchRow> FileMatches { get; }
        private ScanResultRow? _selectedResult;
        public ScanResultRow? SelectedResult
        {
            get => _selectedResult;
            set
            {
                if (_selectedResult != value)
                {
                    _selectedResult = value;
                    OnPropertyChanged(nameof(SelectedResult));
                }
            }
        }

        public ScanResultWindow(List<Submission> submissions)
        {
            InitializeComponent();
            Results = submissions.Select(s => new ScanResultRow(s)).ToList();
            FileMatches = new List<FileMatchRow>();
            SelectedResult = Results.FirstOrDefault();
            DataContext = this;
        }

        public ScanResultWindow(List<Submission> submissions, List<FileMatchRow> fileMatches)
        {
            InitializeComponent();
            Results = submissions.Select(s => new ScanResultRow(s)).ToList();
            FileMatches = fileMatches ?? new List<FileMatchRow>();
            SelectedResult = Results.FirstOrDefault();
            DataContext = this;
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class ScanResultRow
    {
        public string StudentId { get; set; }
        public string StudentName { get; set; }
        public string FileName { get; set; }
        public string Status { get; set; }
        public string ViolationReason { get; set; }
        public string BannedWordsSummary { get; set; }
        public string ExpectedName { get; set; } = string.Empty;
        public List<string> ActualNames { get; set; } = new List<string>();
        public bool HasNamingViolation => !string.IsNullOrEmpty(ExpectedName);

        public ScanResultRow(Submission s)
        {
            StudentId = s.StudentId;
            StudentName = s.StudentName;
            FileName = string.IsNullOrEmpty(s.FileName) ? System.IO.Path.GetFileName(s.FilePath) : s.FileName;
            Status = s.Status;
            ViolationReason = s.ViolationReason;
            BannedWordsSummary = (s.BannedWordsFound != null && s.BannedWordsFound.Count > 0)
                ? string.Join(", ", s.BannedWordsFound)
                : "-";
            ExpectedName = s.ExpectedName;
            ActualNames = s.ActualNames ?? new List<string>();
        }
    }

    public class FileMatchRow
    {
        public string FilePath { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
    }
}
