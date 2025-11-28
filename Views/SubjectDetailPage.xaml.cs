using StudentRatingMongo.ViewModels;

namespace StudentRatingMongo.Views;

public partial class SubjectDetailPage : ContentPage
{
    private readonly SubjectDetailViewModel _viewModel;

    public SubjectDetailPage(SubjectDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private async void OnSaveClicked(object sender, System.EventArgs e)
    {
        await _viewModel.SaveSubjectAsync();
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, System.EventArgs e)
    {
        await _viewModel.DeleteSubjectAsync();
        await Navigation.PopAsync();
    }
}
