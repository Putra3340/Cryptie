using Avalonia.Threading;
using Cryptie.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Cryptie
{
    public static class PasswordManager
    {
        public static bool IsDescending = false;
        // Use list on this because i want to easily filtered it
        public static List<PasswordItem> passwordItems = new List<PasswordItem>();
        public static void AddOrUpdate(PasswordItem item)
        {
            // check if uid exist
            var x = passwordItems.FirstOrDefault(x => x.UID == item.UID);
            if (x != null)
            {
                // Edit
                x.Name = item.Name;
                x.Username = item.Username;
                x.Password = item.Password;
                x.Notes = item.Notes;
                x.Url = item.Url;
                RefreshBinding();
                return;
            }
            passwordItems.Add(item);
            Save();
            RefreshBinding();
        }
        public static void Remove(string uid)
        {
            var x = passwordItems.FirstOrDefault(x => x.UID == uid);
            if (x != null)
                passwordItems.Remove(x);
            Save();
            RefreshBinding();
        }
        public static void RefreshBinding()
        {
            if (IsDescending)
                passwordItems = passwordItems.OrderByDescending(x => x.Name).ToList();
            else
                passwordItems = passwordItems.OrderBy(x => x.Name).ToList();

            Dispatcher.UIThread.Invoke(() =>
            {
                StaticBinding.PasswordPageModel.PasswordItems.Clear();
                foreach (var item in passwordItems)
                {
                    StaticBinding.PasswordPageModel.PasswordItems.Add(item);
                }
            });
        }
        public static void Save()
        {
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
            string content = JsonSerializer.Serialize(passwordItems);
            File.WriteAllText(savepath, content);
        }
        public static void Load()
        {
            StaticBinding.PasswordPage.DataContext = StaticBinding.PasswordPageModel;
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
            string content = File.ReadAllText(savepath);
            var list = JsonSerializer.Deserialize<List<PasswordItem>>(content);
            if (list != null)
            {
                foreach (var item in list)
                {
                    passwordItems.Add(item);
                }
            }
            RefreshBinding();
        }
    }
}