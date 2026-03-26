using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Cryptie.Models;
using System.Diagnostics;
using System.Text.Json;

namespace Cryptie;

public partial class PasswordInputWindow : Window
{
    public PasswordInputWindow()
    {
        InitializeComponent();
        this.DataContext = new PasswordItem();
    }

    // from generate pass
    public PasswordInputWindow(string pass)
    {
        InitializeComponent();
        this.DataContext = new PasswordItem() { Password = pass };
    }
    // Overload, if edit mode
    public PasswordInputWindow(PasswordItem? item = null)
    {
        InitializeComponent();

        // If Edit
        if (item != null)
        {
            this.DataContext = item;
        }
        else
        {
            this.DataContext = new PasswordItem();
        }
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is not PasswordItem item) return;
        PasswordManager.AddOrUpdate(item);
        Close();
    }

    private void Close_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}