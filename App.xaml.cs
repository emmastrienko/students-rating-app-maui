namespace StudentRatingMongo;

public partial class App : Application
{
	public App()
	{
		Console.WriteLine("*** Entering App constructor ***"); // Add this line
		InitializeComponent();

		// Handle unhandled exceptions from the main thread
		AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
		{
			var exception = args.ExceptionObject as Exception;
			System.Diagnostics.Debug.WriteLine($"Unhandled exception (AppDomain): {exception?.Message}\n{exception?.StackTrace}");
			System.Console.WriteLine($"Unhandled exception (AppDomain): {exception?.Message}\n{exception?.StackTrace}");
		};

		// Handle unobserved task exceptions
		TaskScheduler.UnobservedTaskException += (sender, args) =>
		{
			foreach (var ex in args.Exception.InnerExceptions)
			{
				System.Diagnostics.Debug.WriteLine($"Unobserved task exception: {ex.Message}\n{ex.StackTrace}");
				System.Console.WriteLine($"Unobserved task exception: {ex.Message}\n{ex.StackTrace}");
			}
			args.SetObserved(); // Mark the exception as observed to prevent the app from crashing
		};
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}