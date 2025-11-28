using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class RatingDetailViewModel : INotifyPropertyChanged
    {
        private readonly IRatingService _ratingService;
        private readonly IStudentService _studentService;
        private readonly ISubjectService _subjectService;
        private Rating _rating;
        private ObservableCollection<Student> _students;
        private ObservableCollection<Subject> _subjects;
        private Student? _selectedStudent;
        private Subject? _selectedSubject;
        private bool _isLoading;

        public Rating Rating
        {
            get => _rating;
            set
            {
                _rating = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Student> Students
        {
            get => _students;
            set
            {
                _students = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set
            {
                _subjects = value;
                OnPropertyChanged();
            }
        }

        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                _selectedStudent = value;
                if (value != null)
                {
                    Rating.StudentId = value.Id;
                }
                OnPropertyChanged();
            }
        }

        public Subject? SelectedSubject
        {
            get => _selectedSubject;
            set
            {
                _selectedSubject = value;
                if (value != null)
                {
                    Rating.SubjectId = value.Id;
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

        public RatingDetailViewModel(IRatingService ratingService, IStudentService studentService, ISubjectService subjectService)
        {
            _ratingService = ratingService;
            _studentService = studentService;
            _subjectService = subjectService;
            _rating = new Rating();
            _students = new ObservableCollection<Student>();
            _subjects = new ObservableCollection<Subject>();
        }

        public async Task LoadRatingAsync(string ratingId)
        {
            try
            {
                IsLoading = true;
                
                var students = await _studentService.GetStudentsAsync();
                Students.Clear();
                foreach (var student in students)
                {
                    Students.Add(student);
                }

                var subjects = await _subjectService.GetSubjectsAsync();
                Subjects.Clear();
                foreach (var subject in subjects)
                {
                    Subjects.Add(subject);
                }

                if (!string.IsNullOrEmpty(ratingId))
                {
                    Rating = await _ratingService.GetRatingAsync(ratingId) ?? new Rating();
                    SelectedStudent = Students.FirstOrDefault(s => s.Id == Rating.StudentId);
                    SelectedSubject = Subjects.FirstOrDefault(s => s.Id == Rating.SubjectId);
                }
                else
                {
                    Rating = new Rating();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading rating: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task SaveRatingAsync()
        {
            try
            {
                // Validation
                if (SelectedStudent == null)
                {
                    Console.WriteLine("Validation Error: Please select a student.");
                    return;
                }

                if (SelectedSubject == null)
                {
                    Console.WriteLine("Validation Error: Please select a subject.");
                    return;
                }

                if (Rating.StudentId == null) Rating.StudentId = SelectedStudent.Id;
                if (Rating.SubjectId == null) Rating.SubjectId = SelectedSubject.Id;

                IsLoading = true;
                await _ratingService.SaveRatingAsync(Rating);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving rating: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteRatingAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(Rating.Id))
                {
                    IsLoading = true;
                    await _ratingService.DeleteRatingAsync(Rating);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting rating: {ex.Message}");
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
