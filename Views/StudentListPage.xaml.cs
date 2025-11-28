using StudentRatingMongo.ViewModels;
using StudentRatingMongo.Models;
using StudentRatingMongo.Services;
using Microsoft.Extensions.DependencyInjection;

namespace StudentRatingMongo.Views;

public partial class StudentListPage : ContentPage
{
    private readonly StudentListViewModel _viewModel;

	public StudentListPage(StudentListViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadStudentsAsync();
    }

    private async void OnAddStudentClicked(object sender, EventArgs e)
    {
        var studentService = Handler?.MauiContext?.Services?.GetService<IStudentService>();
        if (studentService != null)
        {
            var viewModel = new StudentDetailViewModel(studentService);
            var detailPage = new StudentDetailPage(viewModel);
            await Navigation.PushAsync(detailPage);
        }
    }

    private async void OnEditStudentClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Student student)
        {
            var studentService = Handler?.MauiContext?.Services?.GetService<IStudentService>();
            if (studentService != null && student.Id != null)
            {
                var viewModel = new StudentDetailViewModel(studentService);
                await viewModel.LoadStudentAsync(student.Id);
                var detailPage = new StudentDetailPage(viewModel);
                await Navigation.PushAsync(detailPage);
            }
        }
    }
}
