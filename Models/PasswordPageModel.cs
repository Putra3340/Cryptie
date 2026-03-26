using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Cryptie.Models
{
    public class PasswordPageModel
    {
        public ObservableCollection<PasswordItem> PasswordItems { get; set; } = new();
        public string ItemCount { get { return $"{PasswordItems.Count} Passwords saved"; }}
    }

    public class PasswordItem
    {
        public string UID { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Notes { get; set; }
    }
}
