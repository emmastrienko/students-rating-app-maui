using Microsoft.Extensions.Logging;
using StudentRatingMongo.Data;
using StudentRatingMongo.Services;
using MongoDB.Driver;
using DotNetEnv;
using Microsoft.Maui.LifecycleEvents;
using Microsoft.Extensions.DependencyInjection;

namespace StudentRatingMongo;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		var logger = LoggerFactory.Create(builder => builder.AddDebug()).CreateLogger<MauiApp>();

		try
		{
			// logger.LogInformation("Attempting to load .env file."); // Commented out for diagnosis
			// LoadEnv(logger); // Commented out for diagnosis
			// logger.LogInformation(".env file loaded successfully."); // Commented out for diagnosis

			var connectionString = Environment.GetEnvironmentVariable("MongoDbConnection");
			// logger.LogInformation($"MongoDB Connection String: {connectionString}"); // Commented out for diagnosis

			if (string.IsNullOrEmpty(connectionString))
			{
				throw new InvalidOperationException("MongoDB connection string 'MongoDbConnection' is not set in .env file.");
			}

			// logger.LogInformation("Attempting to create MongoClient."); // Commented out for diagnosis
			var client = new MongoClient(connectionString);
			// logger.LogInformation("MongoClient created successfully. Attempting to get database."); // Commented out for diagnosis
			var database = client.GetDatabase("student_ratings");
			// logger.LogInformation("Database 'student_ratings' retrieved successfully."); // Commented out for diagnosis
			
			builder.Services.AddSingleton(database);
			builder.Services.AddSingleton<AppDbContext>();

			// Register Services
			builder.Services.AddScoped<IStudentService, StudentService>();
			builder.Services.AddScoped<ITeacherService, TeacherService>();
			builder.Services.AddScoped<ISubjectService, SubjectService>();
			builder.Services.AddScoped<IRatingService, RatingService>();
		}
		catch (Exception ex)
		{
			logger.LogCritical(ex, "An unhandled exception occurred during application startup.");
		}

		return builder.Build();
	}

	private static void LoadEnv(ILogger logger)
	{
		try
		{
			logger.LogInformation("Attempting to load .env file from app package.");
#if WINDOWS
			var envFilePath = Path.Combine(AppContext.BaseDirectory, ".env");
			using var stream = new FileStream(envFilePath, FileMode.Open, FileAccess.Read);
#else
			using var stream = FileSystem.OpenAppPackageFileAsync(".env").Result;
#endif
			DotNetEnv.Env.Load(stream);
			logger.LogInformation(".env file loaded successfully.");
		}
		catch (Exception ex)
		{
			logger.LogCritical(ex, "Failed to load .env file.");
		}
	}
}