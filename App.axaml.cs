using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Cryptie
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                if(PasswordManager.LoadPIN())
                {
                    desktop.MainWindow = new SecureWindow();
                }
                else
                    desktop.MainWindow = new SecureWindow("set");
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}