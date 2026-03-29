using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Cryptie;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void Import_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PasswordManager.LoadCSV();
    }

    private void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PasswordManager.DeleteAllPassword();
    }

    private void Reset_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var sw = new SecureWindow("reset");
        sw.ShowDialog(MainWindow.Instance);
    }
}