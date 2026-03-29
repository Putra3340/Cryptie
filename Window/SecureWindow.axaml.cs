using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using System.Net.NetworkInformation;

namespace Cryptie;

public partial class SecureWindow : Window
{
    bool isSettingPIN = false; // True for setting, false for resetting
    bool isReSettingPIN = false; // True for setting, false for resetting
    public SecureWindow()
    {
        InitializeComponent();
    }
    public SecureWindow(string action = "set")
    {
        InitializeComponent();

        if (action == "set")
        {
            isSettingPIN = true;
            Lbl_Title.Text = "Set your 6-digit PIN";
            Lbl_SubmitPrompt.Text = "Submit to save your PIN";
            Btn_Forget.IsVisible = false;
        }
        else if (action == "reset")
        {
            isSettingPIN = true;
            Lbl_Title.Text = "Enter your new 6-digit PIN";
            Lbl_SubmitPrompt.Text = "Submit to save your new PIN";
            Btn_Forget.IsVisible = false;
            isReSettingPIN = true;
        }
        else // Reset also wipe out the data
        {
            isSettingPIN = false;
            Lbl_Title.Text = "Enter your current PIN";
            Lbl_SubmitPrompt.Text = "Unlock";
            Btn_Forget.IsVisible = true;
        }
    }

    private void SubmitPIN()
    {
        string combinedPIN = $"{Pin1.Text}{Pin2.Text}{Pin3.Text}{Pin4.Text}{Pin5.Text}{Pin6.Text}";

        if (isSettingPIN)
        {
            PasswordManager.SavePIN(combinedPIN);
            PasswordManager.LoadPIN();
            isSettingPIN = false;
            SubmitPIN();
        }
        else
        {
            if (PasswordManager.VerifyPIN(combinedPIN))
            {
                if (!isReSettingPIN)
                {
                    var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;

                    if (lifetime != null)
                    {
                        lifetime.MainWindow = new MainWindow();
                        lifetime.MainWindow.Show();
                    }
                }
                this.Close();
            }
            else
            {
                ShowError("Incorrect PIN. Please try again.");
            }
        }
    }
    public void ShowError(string message)
    {
        Lbl_Notif.Text = message;
        Lbl_Notif.IsVisible = true;
    }

    private void Pin_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (sender is Avalonia.Controls.TextBox tb)
        {
            // Gracefully dance forward
            if (tb.Text?.Length == 1 && e.Key != Avalonia.Input.Key.Back)
            {
                if (tb == Pin1) Pin2.Focus();
                else if (tb == Pin2) Pin3.Focus();
                else if (tb == Pin3) Pin4.Focus();
                else if (tb == Pin4) Pin5.Focus();
                else if (tb == Pin5)
                {
                    Pin6.Focus();

                }
                else if (tb == Pin6)
                {
                    SubmitPIN();
                }
            }
            // Softly step backward to correct a tiny mistake
            else if (e.Key == Avalonia.Input.Key.Back && string.IsNullOrEmpty(tb.Text))
            {
                if (tb == Pin6) Pin5.Focus();
                else if (tb == Pin5) Pin4.Focus();
                else if (tb == Pin4) Pin3.Focus();
                else if (tb == Pin3) Pin2.Focus();
                else if (tb == Pin2) Pin1.Focus();
            }
        }
    }

    private void Submit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SubmitPIN();
    }

    private void Forget_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ShowError("Contact @Putra3340 or if you wish to RESET PIN AND WIPE OUT ALL DATA then DELETE pin.cry");
    }
}