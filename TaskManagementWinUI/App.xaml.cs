using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Globalization;
using System.Net.Http;
using TaskManagementWinUI.Infrastructure.Localization;
using TaskManagementWinUI.Services;
using TaskManagementWinUI.Services.Http;
using TaskManagementWinUI.Services.Interfaces;
using TaskManagementWinUI.UI.ViewModels;
using TaskManagementWinUI.UI.ViewModels.Dialogs;
using TaskManagementWinUI.UI.Views.Pages;

namespace TaskManagementWinUI
{
    // Provides application-specific behavior.
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; private set; }
        public static Window? MainWindow { get; private set; }

        public const string ApiBaseUrl = "https://localhost:7142";


        // Initializes the singleton application object.
        public App()
        {
            InitializeComponent();
            TranslationSource.Instance.CurrentCulture = new CultureInfo("en-EN");
            ServiceProvider = ConfigureServices;
        }

        // Invoked when the application is launched.
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            MainWindow = new MainWindow();

            var rootFrame = new Frame();
            MainWindow.Content = rootFrame;

            var navigationService = ServiceProvider!.GetRequiredService<INavigationService>();
            navigationService.Initialize(rootFrame);
            navigationService.NavigateTo(typeof(LoginPage));

            MainWindow.Activate();
        }

        // Configures services for dependency injection.
        private static IServiceProvider ConfigureServices
        {
            get
            {
                var services = new ServiceCollection();

                // Register AuthHeaderHandler which will be used by other HttpClients
                services.AddTransient<AuthHeaderHandler>();
                services.AddSingleton<IAuthService, AuthService>(provider =>
                {
                    var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
                    var authClient = httpClientFactory.CreateClient("AuthClient");
                    return new AuthService(authClient);
                });

                // Configure the HttpClient specifically for AuthService.
                services.AddHttpClient("AuthClient", client =>
                {
                    client.BaseAddress = new Uri(ApiBaseUrl);
                });

                // Configure other HttpClients. 
                services.AddHttpClient<IUserService, UserService>(client => client.BaseAddress = new Uri(ApiBaseUrl)).AddHttpMessageHandler<AuthHeaderHandler>();
                services.AddHttpClient<ITaskService, TaskService>(client => client.BaseAddress = new Uri(ApiBaseUrl)).AddHttpMessageHandler<AuthHeaderHandler>();
                services.AddHttpClient<IProjectService, ProjectService>(client => client.BaseAddress = new Uri(ApiBaseUrl)).AddHttpMessageHandler<AuthHeaderHandler>();

                // Register application services
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<NotificationService>();
                services.AddSingleton<ISettingsService, SettingsService>();


                // Register ViewModels
                services.AddTransient<LoginViewModel>();
                services.AddTransient<MainViewModel>();
                services.AddTransient<CalendarViewModel>();
                services.AddTransient<AdminViewModel>();
                services.AddTransient<UserRegistrationViewModel>();
                services.AddTransient<TaskDetailsViewModel>();
                services.AddTransient<UserTaskViewViewModel>();
                services.AddTransient<TaskAssignmentViewModel>();
                services.AddTransient<TaskListViewModel>(provider => new TaskListViewModel(
                                                        provider.GetRequiredService<ITaskService>(),
                                                        provider.GetRequiredService<IAuthService>(),
                                                        provider.GetRequiredService<IDialogService>()));

                // Register Pages
                services.AddTransient<LoginPage>();
                services.AddTransient<MainPage>();
                services.AddTransient<CalendarPage>();
                services.AddTransient<AdminPage>();
                services.AddTransient<TaskListPage>();

                return services.BuildServiceProvider();
            }
        }
    }
}