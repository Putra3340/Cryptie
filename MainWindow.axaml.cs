using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using System.Collections.Generic;

namespace Cryptie
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }
        public List<Button> navbuttons = new();
        public MainWindow()
        {
            InitializeComponent();
            Instance = this;

            PasswordManager.Load();
            navbuttons.Add(Btn_Gen);
            navbuttons.Add(Btn_Main);
            navbuttons.Add(Btn_Pass);
            navbuttons.Add(Btn_Settings);
        }

        private void Nav_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            switch (btn.Name)
            {
                case "Btn_Main":
                    Page_Control.Content = StaticBinding.SecurityVault;
                    break;
                case "Btn_Pass":
                    Page_Control.Content = StaticBinding.PasswordPage;
                    break;
                case "Btn_Gen":
                    Page_Control.Content = StaticBinding.PasswordGen;
                    break;
                case "Btn_Settings":
                    Page_Control.Content = StaticBinding.SettingsPage;
                    break;

                default: break;

            }
            foreach (var x in navbuttons)
            {
                x.Classes.Remove("Active");
                x.Classes.Add("NonActive");
            }
            btn.Classes.Remove("NonActive");
            btn.Classes.Add("Active");
        }

        private void Tbx_Search_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox tbx) return;
            Nav_Click(Btn_Pass, e);

            PasswordManager.Search(Tbx_Search.Text ?? "");
        }

        private void Lock_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;

            if (lifetime != null)
            {
                lifetime.MainWindow = new SecureWindow();
                lifetime.MainWindow.Show();
            }
            this.Close();
        }
    }
}