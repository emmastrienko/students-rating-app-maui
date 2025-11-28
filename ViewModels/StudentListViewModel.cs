using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;

namespace StudentRatingMongo.ViewModels
{
    public class StudentListViewModel : INotifyPropertyChanged
    {
        private readonly IStudentService _studentService;
        private ObservableCollection<Student> _students;
        private bool _isLoading;

        public ObservableCollection<Student> Students
        {
            get => _students;
            set
            {
                _students = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public StudentListViewModel(IStudentService studentService)
        {
            _studentService = studentService;
            _students = new ObservableCollection<Student>();
        }

        public async Task LoadStudentsAsync()
        {
            try
            {
                IsLoading = true;
                Students.Clear();
                var students = await _studentService.GetStudentsAsync();
                foreach (var student in students)
                {
                    Students.Add(student);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading students: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
