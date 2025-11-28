using StudentRatingMongo.ViewModels;

namespace StudentRatingMongo.Views;

public partial class StudentDetailPage : ContentPage
{
    private readonly StudentDetailViewModel _viewModel;

    public StudentDetailPage(StudentDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private async void OnSaveClicked(object sender, System.EventArgs e)
    {
        await _viewModel.SaveStudentAsync();
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, System.EventArgs e)
    {
        await _viewModel.DeleteStudentAsync();
        await Navigation.PopAsync();
    }
}
