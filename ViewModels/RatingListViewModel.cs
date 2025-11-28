using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using System;
using System.Threading.Tasks;

namespace StudentRatingMongo.ViewModels
{
    public class RatingListViewModel : INotifyPropertyChanged
    {
        private readonly IRatingService _ratingService;
        private ObservableCollection<Rating> _ratings;
        private bool _isLoading;

        public ObservableCollection<Rating> Ratings
        {
            get => _ratings;
            set
            {
                _ratings = value;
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

        public RatingListViewModel(IRatingService ratingService)
        {
            _ratingService = ratingService;
            _ratings = new ObservableCollection<Rating>();
        }

        public async Task LoadRatingsAsync()
        {
            try
            {
                IsLoading = true;
                Ratings.Clear();
                var ratings = await _ratingService.GetRatingsAsync();
                foreach (var rating in ratings)
                {
                    Ratings.Add(rating);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ratings: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadRatingsByStudentAsync(string studentId)
        {
            try
            {
                IsLoading = true;
                Ratings.Clear();
                var ratings = await _ratingService.GetRatingsByStudentAsync(studentId);
                foreach (var rating in ratings)
                {
                    Ratings.Add(rating);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ratings: {ex.Message}");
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
