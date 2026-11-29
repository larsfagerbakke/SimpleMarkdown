using Avalonia;

namespace SimpleMarkdown;

class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().With(new X11PlatformOptions { WmClass = "SimpleMarkdown" }).WithInterFont().LogToTrace();
}
