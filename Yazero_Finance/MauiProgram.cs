using Microsoft.Extensions.Logging;
<<<<<<< HEAD
<<<<<<< HEAD
using Yazero_Finance.Services;
using Yazero_Finance.ViewModels;
using Yazero_Finance.Views;
=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb

namespace Yazero_Finance
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
<<<<<<< HEAD
<<<<<<< HEAD

=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
<<<<<<< HEAD
<<<<<<< HEAD
            builder.Logging.AddDebug();
#endif

            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddSingleton<DatabaseService>();

            return builder.Build();
        }
    }
}
=======
=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
<<<<<<< HEAD
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
=======
>>>>>>> 553cbfedeea5f04744454f9dfb9c19b5f7c64cdb
