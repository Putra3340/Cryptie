using Avalonia.Controls;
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
            foreach (var x in navbuttons) {
                x.Classes.Remove("Active");
                x.Classes.Add("NonActive");
            }
            btn.Classes.Remove("NonActive");
            btn.Classes.Add("Active");
        }
    }
}