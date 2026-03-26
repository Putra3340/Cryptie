using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Cryptie.Helpers;
using System;
using System.Text;

namespace Cryptie;

public partial class PasswordGen : UserControl
{
    public PasswordGen()
    {
        InitializeComponent();
    }

    private void Generate_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // RandomLoop - By Putra3340
        // Its not fast but it works
        Random random = new Random();
        byte[] buffer = new byte[16];
        string result = string.Empty;
        int target = (int)Slider_PassLength.Value;

        // check
        if (SwitchUpper.IsChecked != true &&
            SwitchLower.IsChecked != true &&
            SwitchNumber.IsChecked != true &&
            SwitchSymbol.IsChecked != true)
        {
            return;
        }

        while (true)
        {
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = (byte)random.Next(32, 127);
            }
            result += Encoding.ASCII.GetString(buffer).Replace(" ", "");

            // filter
            if (!SwitchLower.IsChecked ?? true)
            {
                result = result.ReplaceByEmpty("qwertyuiopasdfghjklzxcvbnm");
            }
            if (!SwitchUpper.IsChecked ?? true)
            {
                result = result.ReplaceByEmpty("QWERTYUIOPASDFGHJKLZXCVBNM");
            }
            if (!SwitchNumber.IsChecked ?? true)
            {
                result = result.ReplaceByEmpty("1234567890");
            }
            if (!SwitchSymbol.IsChecked ?? true)
            {
                result = result.ReplaceByEmpty("`~!@#$%^&*()-=_+[]\\{}|;':\",./<>?");
            }

            // if exceed
            if (result.Length > target)
            {
                result = result.Substring(0, target);
                break;
            }
            else if (result.Length == target)
                break;
        }
        Tblk_Generated.Text = result;

        // Password Rating
        // 80 - 100 Very Strong
        // 60 - 80 Strong
        // 40 - 60 Average
        // 20 - 40 Weak
        // 0 - 10 Very Weak
        int rating = 0;
        if (SwitchLower.IsChecked ?? true)
            rating += 10;
        if (SwitchUpper.IsChecked ?? true)
            rating += 10;
        if (SwitchNumber.IsChecked ?? true)
            rating += 10;
        if (SwitchSymbol.IsChecked ?? true)
            rating += 10;

        if (target < 8)
            rating += 5;
        else if (target <= 12)
            rating += 20;
        else if (target <= 16)
            rating += 30;
        else if (target <= 32)
            rating += 40;
        else
            rating += 60;

        Lbl_PassPower.Text = rating.ToString();
    }

    private void Slider_PassLength_ValueChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        Lbl_PassLength.Text = ((int)Slider_PassLength.Value).ToString();
    }

    private async void Copy_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

        if (clipboard != null)
        {
            await clipboard.SetTextAsync(Tblk_Generated.Text);
        }
    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        PasswordInputWindow piw = new(Tblk_Generated.Text);
        piw.ShowDialog(MainWindow.Instance);
    }
}