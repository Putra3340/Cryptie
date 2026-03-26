using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Cryptie.Models;

namespace Cryptie;

public partial class PasswordPage : UserControl
{
    public PasswordPage()
    {
        InitializeComponent();
    }

    private void AddNew_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PasswordInputWindow piw = new();
        piw.ShowDialog(MainWindow.Instance);
    }

    private async void Copy_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.DataContext is not PasswordItem item) return;
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

        if (clipboard != null)
        {
            await clipboard.SetTextAsync(item.Password);
        }
    }

    private void Edit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.DataContext is not PasswordItem item) return;
        PasswordInputWindow piw = new(item);
        piw.ShowDialog(MainWindow.Instance);
    }

    private void Delete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.DataContext is not PasswordItem item) return;
        PasswordManager.Remove(item.UID);
    }

    private async void CopyUsername_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.DataContext is not PasswordItem item) return;
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

        if (clipboard != null)
        {
            await clipboard.SetTextAsync(item.Username);
        }
    }

    private void Sort_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PasswordManager.IsDescending = !PasswordManager.IsDescending;
        PasswordManager.RefreshBinding();

        if (!PasswordManager.IsDescending)
            Lbl_Sort.Text = "Sort: A-Z";
        else
            Lbl_Sort.Text = "Sort: Z-A";
    }
}