using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class SubjectListViewModel : INotifyPropertyChanged
    {
        private readonly ISubjectService _subjectService;
        private ObservableCollection<Subject> _subjects;
        private bool _isLoading;

        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set
            {
                _subjects = value;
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

        public SubjectListViewModel(ISubjectService subjectService)
        {
            _subjectService = subjectService;
            _subjects = new ObservableCollection<Subject>();
        }

        public async Task LoadSubjectsAsync()
        {
            try
            {
                IsLoading = true;
                Subjects.Clear();
                var subjects = await _subjectService.GetSubjectsAsync();
                foreach (var subject in subjects)
                {
                    Subjects.Add(subject);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading subjects: {ex.Message}");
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
