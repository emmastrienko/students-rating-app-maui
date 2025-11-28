using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class StudentDetailViewModel : INotifyPropertyChanged
    {
        private readonly IStudentService _studentService;
        private Student _student;
        private bool _isLoading;

        public Student Student
        {
            get => _student;
            set
            {
                _student = value;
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

        public StudentDetailViewModel(IStudentService studentService)
        {
            _studentService = studentService;
            _student = new Student();
        }

        public async Task LoadStudentAsync(string studentId)
        {
            try
            {
                IsLoading = true;
                if (!string.IsNullOrEmpty(studentId))
                {
                    Student = await _studentService.GetStudentAsync(studentId) ?? new Student();
                }
                else
                {
                    Student = new Student { BirthDate = DateTime.Now.AddYears(-18) };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading student: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SaveStudentAsync()
        {
            try
            {
                IsLoading = true;
                await _studentService.SaveStudentAsync(Student);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving student: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteStudentAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(Student.Id))
                {
                    IsLoading = true;
                    await _studentService.DeleteStudentAsync(Student);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting student: {ex.Message}");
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
