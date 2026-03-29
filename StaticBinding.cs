using Cryptie.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cryptie
{
    public static class StaticBinding
    {
        public static SecurityVault SecurityVault { get; set; } = new();
        public static PasswordGen PasswordGen { get; set; } = new();
        public static PasswordPage PasswordPage { get; set; } = new();
        public static SettingsPage SettingsPage { get; set; } = new();

        public static PasswordPageModel PasswordPageModel { get; set; } = new();
    }
}
