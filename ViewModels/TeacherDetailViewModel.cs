using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class TeacherDetailViewModel : INotifyPropertyChanged
    {
        private readonly ITeacherService _teacherService;
        private Teacher _teacher;
        private bool _isLoading;

        public Teacher Teacher
        {
            get => _teacher;
            set
            {
                _teacher = value;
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

        public TeacherDetailViewModel(ITeacherService teacherService)
        {
            _teacherService = teacherService;
            _teacher = new Teacher();
        }

        public async Task LoadTeacherAsync(string teacherId)
        {
            try
            {
                IsLoading = true;
                if (!string.IsNullOrEmpty(teacherId))
                {
                    Teacher = await _teacherService.GetTeacherAsync(teacherId) ?? new Teacher();
                }
                else
                {
                    Teacher = new Teacher();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading teacher: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SaveTeacherAsync()
        {
            try
            {
                IsLoading = true;
                await _teacherService.SaveTeacherAsync(Teacher);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving teacher: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteTeacherAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(Teacher.Id))
                {
                    IsLoading = true;
                    await _teacherService.DeleteTeacherAsync(Teacher);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting teacher: {ex.Message}");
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
