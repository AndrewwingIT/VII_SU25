using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Asm_Interface.Commands;
using Asm_Interface.Models;

namespace Asm_Interface.ViewModels
{
    public class ExaminerViewModel : BaseViewModel
    {
        private ObservableCollection<Examiner> _examiners;
        private Examiner? _selectedExaminer;

        public ObservableCollection<Examiner> Examiners
        {
            get => _examiners;
            set => SetProperty(ref _examiners, value);
        }

        public Examiner? SelectedExaminer
        {
            get => _selectedExaminer;
            set => SetProperty(ref _selectedExaminer, value);
        }

        public ICommand AddExaminerCommand { get; }
        public ICommand RemoveExaminerCommand { get; }
        public ICommand ToggleAssignmentCommand { get; }

        public ExaminerViewModel()
        {
            _examiners = new ObservableCollection<Examiner>();
            
            // Initialize with sample examiners
            InitializeSampleExaminers();

            AddExaminerCommand = new RelayCommand(AddExaminer);
            RemoveExaminerCommand = new RelayCommand(RemoveExaminer, CanRemoveExaminer);
            ToggleAssignmentCommand = new RelayCommand(ToggleAssignment, CanToggleAssignment);
        }

        private void InitializeSampleExaminers()
        {
            Examiners.Add(new Examiner("EX001", "Nguyễn Văn A", "nguyenvana@fpt.edu.vn"));
            Examiners.Add(new Examiner("EX002", "Trần Thị B", "tranthib@fpt.edu.vn"));
            Examiners.Add(new Examiner("EX003", "Lê Văn C", "levanc@fpt.edu.vn"));
            Examiners.Add(new Examiner("EX004", "Phạm Thị D", "phamthid@fpt.edu.vn"));
            Examiners.Add(new Examiner("EX005", "Hoàng Văn E", "hoangvane@fpt.edu.vn"));
        }

        private void AddExaminer(object? parameter)
        {
            var newExaminer = new Examiner
            {
                Id = $"EX{Examiners.Count + 1:D3}",
                Name = "Giáo viên mới",
                Email = "newexaminer@fpt.edu.vn"
            };
            Examiners.Add(newExaminer);
        }

        private void RemoveExaminer(object? parameter)
        {
            if (SelectedExaminer != null)
            {
                Examiners.Remove(SelectedExaminer);
            }
        }

        private bool CanRemoveExaminer(object? parameter)
        {
            return SelectedExaminer != null;
        }

        private void ToggleAssignment(object? parameter)
        {
            if (SelectedExaminer != null)
            {
                SelectedExaminer.IsAssigned = !SelectedExaminer.IsAssigned;
                OnPropertyChanged(nameof(Examiners));
            }
        }

        private bool CanToggleAssignment(object? parameter)
        {
            return SelectedExaminer != null;
        }

        public List<Examiner> GetAssignedExaminers()
        {
            return Examiners.Where(e => e.IsAssigned).ToList();
        }
    }
}
