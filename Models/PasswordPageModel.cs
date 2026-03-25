using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Cryptie.Models
{
    public class PasswordPageModel
    {
        public ObservableCollection<PasswordItem> PasswordItems { get; set; }
    }

    public class PasswordItem
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Notes { get; set; }
    }
}
