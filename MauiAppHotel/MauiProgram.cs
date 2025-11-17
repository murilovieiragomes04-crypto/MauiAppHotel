using Microsoft.Extensions.Logging;

namespace MauiAppHotel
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
                    fonts.AddFont("Ubuntu-Bold.ttf", "Ubuntu-Bold");
                    fonts.AddFont("Ubuntu-Italic.ttf", "Ubuntu-Italic");
                    fonts.AddFont("Ubuntu-Light.ttf", "Ubuntu-Light");
                    fonts.AddFont("Ubuntu-LightItalic.ttf", "Ubuntu-LightItalic");
                    fonts.AddFont("Ubuntu-Medium.ttf", "Ubuntu-Medium");
                    fonts.AddFont("Ubuntu-MediumItalic.ttf", "Ubuntu-MediumItalic");
                    fonts.AddFont("Ubuntu-Regular.ttf", "Ubuntu-Regular");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
