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
}