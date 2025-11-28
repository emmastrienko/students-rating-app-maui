using StudentRatingMongo.ViewModels;

namespace StudentRatingMongo.Views;

public partial class TeacherDetailPage : ContentPage
{
    private readonly TeacherDetailViewModel _viewModel;

    public TeacherDetailPage(TeacherDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private async void OnSaveClicked(object sender, System.EventArgs e)
    {
        await _viewModel.SaveTeacherAsync();
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, System.EventArgs e)
    {
        await _viewModel.DeleteTeacherAsync();
        await Navigation.PopAsync();
    }
}
