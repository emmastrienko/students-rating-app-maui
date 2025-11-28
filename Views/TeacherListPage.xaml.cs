using StudentRatingMongo.ViewModels;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentRatingMongo.Views;

public partial class TeacherListPage : ContentPage
{
    private readonly TeacherListViewModel _viewModel;

    public TeacherListPage(TeacherListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadTeachersAsync();
    }

    private async void OnAddTeacherClicked(object sender, EventArgs e)
    {
        var teacherService = Handler?.MauiContext?.Services?.GetService<ITeacherService>();
        if (teacherService != null)
        {
            var viewModel = new TeacherDetailViewModel(teacherService);
            var detailPage = new TeacherDetailPage(viewModel);
            await Navigation.PushAsync(detailPage);
        }
    }

    private async void OnEditTeacherClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Teacher teacher)
        {
            var teacherService = Handler?.MauiContext?.Services?.GetService<ITeacherService>();
            if (teacherService != null && teacher.Id != null)
            {
                var viewModel = new TeacherDetailViewModel(teacherService);
                await viewModel.LoadTeacherAsync(teacher.Id);
                var detailPage = new TeacherDetailPage(viewModel);
                await Navigation.PushAsync(detailPage);
            }
        }
    }
}
