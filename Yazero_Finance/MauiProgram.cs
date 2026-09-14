using Microsoft.Extensions.Logging;

using Yazero_Finance.Services;
using Yazero_Finance.ViewModels;
using Yazero_Finance.Views;
using LiveChartsCore.SkiaSharpView.Maui;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace Yazero_Finance
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLiveCharts()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();

            builder.Services.AddSingleton<DatabaseService>();

            builder.Services.AddTransient<AccountsPage>();
            builder.Services.AddTransient<AccountsViewModel>();

            builder.Services.AddTransient<AddAccountPage>();
            builder.Services.AddTransient<AddAccountViewModel>();

            builder.Services.AddTransient<AccountDetailsPage>();
            builder.Services.AddTransient<AccountDetailsViewModel>();

            builder.Services.AddTransient<TransactionsPage>();
            builder.Services.AddTransient<TransactionsViewModel>();

            builder.Services.AddTransient<AddTransactionPage>();
            builder.Services.AddTransient<AddTransactionViewModel>();

            builder.Services.AddTransient<CategoriesPage>();
            builder.Services.AddTransient<CategoriesViewModel>();

            builder.Services.AddTransient<TransactionSeriesPage>();
            builder.Services.AddTransient<TransactionSeriesViewModel>();

            builder.Services.AddTransient<AddTransactionSeriesPage>();
            builder.Services.AddTransient<AddTransactionSeriesViewModel>();

            return builder.Build();
        }
    }
}