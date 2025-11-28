using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class SubjectDetailViewModel : INotifyPropertyChanged
    {
        private readonly ISubjectService _subjectService;
        private readonly ITeacherService _teacherService;
        private Subject _subject;
        private ObservableCollection<Teacher> _teachers;
        private Teacher? _selectedTeacher;
        private bool _isLoading;

        public Subject Subject
        {
            get => _subject;
            set
            {
                _subject = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Teacher> Teachers
        {
            get => _teachers;
            set
            {
                _teachers = value;
                OnPropertyChanged();
            }
        }

        public Teacher? SelectedTeacher
        {
            get => _selectedTeacher;
            set
            {
                _selectedTeacher = value;
                if (value != null)
                {
                    Subject.TeacherId = value.Id;
                }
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

        public SubjectDetailViewModel(ISubjectService subjectService, ITeacherService teacherService)
        {
            _subjectService = subjectService;
            _teacherService = teacherService;
            _subject = new Subject();
            _teachers = new ObservableCollection<Teacher>();
        }

        public async Task LoadSubjectAsync(string subjectId)
        {
            try
            {
                IsLoading = true;
                
                var teachers = await _teacherService.GetTeachersAsync();
                Teachers.Clear();
                foreach (var teacher in teachers)
                {
                    Teachers.Add(teacher);
                }

                if (!string.IsNullOrEmpty(subjectId))
                {
                    Subject = await _subjectService.GetSubjectAsync(subjectId) ?? new Subject();
                    SelectedTeacher = Teachers.FirstOrDefault(t => t.Id == Subject.TeacherId);
                }
                else
                {
                    Subject = new Subject();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading subject: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SaveSubjectAsync()
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(Subject.SubjectName))
                {
                    // Handle Validation error
                    return;
                }

                if (SelectedTeacher == null)
                {
                    // Handle Validation error
                    return;
                }
                if (Subject.TeacherId == null) Subject.TeacherId = SelectedTeacher.Id;

                IsLoading = true;
                await _subjectService.SaveSubjectAsync(Subject);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving subject: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteSubjectAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(Subject.Id))
                {
                    IsLoading = true;
                    await _subjectService.DeleteSubjectAsync(Subject);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting subject: {ex.Message}");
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
