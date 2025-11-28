using StudentRatingMongo.ViewModels;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentRatingMongo.Views;

public partial class SubjectListPage : ContentPage
{
    private readonly SubjectListViewModel _viewModel;

    public SubjectListPage(SubjectListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadSubjectsAsync();
    }

    private async void OnAddSubjectClicked(object sender, EventArgs e)
    {
        var subjectService = Handler?.MauiContext?.Services?.GetService<ISubjectService>();
        var teacherService = Handler?.MauiContext?.Services?.GetService<ITeacherService>();
        if (subjectService != null && teacherService != null)
        {
            var viewModel = new SubjectDetailViewModel(subjectService, teacherService);
            var detailPage = new SubjectDetailPage(viewModel);
            await Navigation.PushAsync(detailPage);
        }
    }

    private async void OnEditSubjectClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Subject subject)
        {
            var subjectService = Handler?.MauiContext?.Services?.GetService<ISubjectService>();
            var teacherService = Handler?.MauiContext?.Services?.GetService<ITeacherService>();
            if (subjectService != null && teacherService != null && subject.Id != null)
            {
                var viewModel = new SubjectDetailViewModel(subjectService, teacherService);
                await viewModel.LoadSubjectAsync(subject.Id);
                var detailPage = new SubjectDetailPage(viewModel);
                await Navigation.PushAsync(detailPage);
            }
        }
    }
}
