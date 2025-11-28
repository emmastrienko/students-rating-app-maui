using StudentRatingMongo.ViewModels;

namespace StudentRatingMongo.Views;

public partial class RatingDetailPage : ContentPage
{
    private readonly RatingDetailViewModel _viewModel;

    public RatingDetailPage(RatingDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private async void OnSaveClicked(object sender, System.EventArgs e)
    {
        await _viewModel.SaveRatingAsync();
        await Navigation.PopAsync();
    }

    private async void OnDeleteClicked(object sender, System.EventArgs e)
    {
        await _viewModel.DeleteRatingAsync();
        await Navigation.PopAsync();
    }
}
