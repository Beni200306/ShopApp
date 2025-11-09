using Microsoft.Extensions.Logging;
using ShopApp.Data;
using ShopApp.Pages;
using ShopApp.ViewModels;

namespace ShopApp
{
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
            builder.Services.AddTransient<ProductsPage>();
            builder.Services.AddTransient<ProductsViewModel>();

            builder.Services.AddTransient<ProductEditPage>();
            builder.Services.AddTransient<ProductEditViewModel>();

            builder.Services.AddTransient<ProductDetailsPage>();
            builder.Services.AddTransient<ProductDetailsViewModel>();

            //builder.Services.AddSingleton<ProductService>();
            builder.Services.AddSingleton<IProductsDatabase, ProductsDatabase>();


#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
