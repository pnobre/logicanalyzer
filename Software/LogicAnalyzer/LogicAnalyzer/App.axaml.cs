using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LogicAnalyzer.Dialogs;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaEdit.Utils;

namespace LogicAnalyzer
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override async void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                
                var splash = new SplashScreen();
                desktop.MainWindow = splash;
                splash.Show();

                await Task.Delay(2000);

                var main = new MainWindow();

                desktop.MainWindow = main;
                main.Show();
                splash.Close();
            }

            base.OnFrameworkInitializationCompleted();
        }

        private async void NativeMenuItem_OnClick(object? sender, EventArgs e)
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var aboutDialog = new AboutDialog();
                if (desktop.MainWindow != null) 
                    await aboutDialog.ShowDialog(desktop.MainWindow);
            }
        }
    }
}