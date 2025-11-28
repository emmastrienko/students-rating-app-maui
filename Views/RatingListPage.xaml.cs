using StudentRatingMongo.ViewModels;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentRatingMongo.Views;

public partial class RatingListPage : ContentPage
{
    private readonly RatingListViewModel _viewModel;

    public RatingListPage(RatingListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadRatingsAsync();
    }

    private async void OnAddRatingClicked(object sender, EventArgs e)
    {
        var ratingService = Handler?.MauiContext?.Services?.GetService<IRatingService>();
        var studentService = Handler?.MauiContext?.Services?.GetService<IStudentService>();
        var subjectService = Handler?.MauiContext?.Services?.GetService<ISubjectService>();
        if (ratingService != null && studentService != null && subjectService != null)
        {
            var viewModel = new RatingDetailViewModel(ratingService, studentService, subjectService);
            var detailPage = new RatingDetailPage(viewModel);
            await Navigation.PushAsync(detailPage);
        }
    }

    private async void OnEditRatingClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Rating rating)
        {
            var ratingService = Handler?.MauiContext?.Services?.GetService<IRatingService>();
            var studentService = Handler?.MauiContext?.Services?.GetService<IStudentService>();
            var subjectService = Handler?.MauiContext?.Services?.GetService<ISubjectService>();
            if (ratingService != null && studentService != null && subjectService != null && rating.Id != null)
            {
                var viewModel = new RatingDetailViewModel(ratingService, studentService, subjectService);
                await viewModel.LoadRatingAsync(rating.Id);
                var detailPage = new RatingDetailPage(viewModel);
                await Navigation.PushAsync(detailPage);
            }
        }
    }
}
