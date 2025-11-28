using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System.Threading.Tasks;
using System;

namespace StudentRatingMongo.ViewModels
{
    public class TeacherListViewModel : INotifyPropertyChanged
    {
        private readonly ITeacherService _teacherService;
        private ObservableCollection<Teacher> _teachers;
        private bool _isLoading;

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set
            {
                _teachers = value;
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

        public TeacherListViewModel(ITeacherService teacherService)
        {
            _teacherService = teacherService;
            _teachers = new ObservableCollection<Teacher>();
        }

        public async Task LoadTeachersAsync()
        {
            try
            {
                IsLoading = true;
                Teachers.Clear();
                var teachers = await _teacherService.GetTeachersAsync();
                foreach (var teacher in teachers)
                {
                    Teachers.Add(teacher);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading teachers: {ex.Message}");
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
