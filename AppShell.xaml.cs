using StudentRatingMongo.Views;

namespace StudentRatingMongo;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(StudentDetailPage), typeof(StudentDetailPage));
		Routing.RegisterRoute(nameof(TeacherDetailPage), typeof(TeacherDetailPage));
		Routing.RegisterRoute(nameof(SubjectDetailPage), typeof(SubjectDetailPage));
		Routing.RegisterRoute(nameof(RatingDetailPage), typeof(RatingDetailPage));
	}
}
