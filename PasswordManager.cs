using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Cryptie.Helpers;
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
        public static string PIN = "696969";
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
        public static void AddOrUpdateManual(PasswordItem item)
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
        }
        public static void Search(string query)
        {
            RefreshBinding(passwordItems.Where(x=>x.Name.Contains(query) || x.Username.Contains(query) || x.Url.Contains(query) || x.Notes.Contains(query)).ToList());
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
        // dont change static data when filtering
        public static void RefreshBinding(List<PasswordItem> data)
        {
            if (IsDescending)
                data = data.OrderByDescending(x => x.Name).ToList();
            else
                data = data.OrderBy(x => x.Name).ToList();

            Dispatcher.UIThread.Invoke(() =>
            {
                StaticBinding.PasswordPageModel.PasswordItems.Clear();
                foreach (var item in data)
                {
                    StaticBinding.PasswordPageModel.PasswordItems.Add(item);
                }
            });
        }
        public static void Save()
        {
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
            string content = JsonSerializer.Serialize(passwordItems);

            string encrypted = CryptoHelper.Encrypt(content,PIN);

            File.WriteAllText(savepath, encrypted);
        }
        public static void SavePIN(string pin)
        {
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "pin.cry");

            string encrypted = CryptoHelper.Encrypt(pin,"FUCK YOU REVERSE ENGINEER");
            PIN = pin;
            File.WriteAllText(savepath, encrypted);
            Save();
        }
        public static void Load()
        {
            try
            {

                StaticBinding.PasswordPage.DataContext = StaticBinding.PasswordPageModel;
                var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
                if (!File.Exists(savepath)) return;
                string content = File.ReadAllText(savepath);
                string decrypted = CryptoHelper.Decrypt(content, PIN);
                var list = JsonSerializer.Deserialize<List<PasswordItem>>(decrypted);
                if (list != null)
                {
                    foreach (var item in list)
                    {
                        passwordItems.Add(item);
                    }
                }
                RefreshBinding();
            }
            catch (Exception ex) {
                DeleteAllPassword(); // i dont care, its your fault that you change the data
            }
        }
        public static bool LoadPIN()
        {
            try
            {

                StaticBinding.PasswordPage.DataContext = StaticBinding.PasswordPageModel;
                var savepath = Path.Combine(Directory.GetCurrentDirectory(), "pin.cry");
                if (!File.Exists(savepath)) return false;
                string content = File.ReadAllText(savepath);
                PIN = CryptoHelper.Decrypt(content, "FUCK YOU REVERSE ENGINEER");
                return true;
            }
            catch (Exception ex) {
                DeleteAllDataWithPIN(); // i dont care, its your fault that you change the data
                return false;
            }
        }
        public static bool VerifyPIN(string pin)
        {
            try
            {
                StaticBinding.PasswordPage.DataContext = StaticBinding.PasswordPageModel;
                var savepath = Path.Combine(Directory.GetCurrentDirectory(), "pin.cry");
                if (!File.Exists(savepath)) return false;
                string content = File.ReadAllText(savepath);
                if(pin == CryptoHelper.Decrypt(content, "FUCK YOU REVERSE ENGINEER")){
                    return true;
                }
                else { return false; }
            }
            catch (Exception ex) {
                return false;
            }
        }
        public static void DeleteAllPassword()
        {
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
            if (!File.Exists(savepath)) return;
            File.Delete(savepath);
            Environment.Exit(0);
        }
        public static void DeleteAllDataWithPIN()
        {
            var savepath = Path.Combine(Directory.GetCurrentDirectory(), "data.cry");
            if (!File.Exists(savepath)) return;
            File.Delete(savepath);
            var savepath2 = Path.Combine(Directory.GetCurrentDirectory(), "pin.cry");
            if (!File.Exists(savepath2)) return;
            File.Delete(savepath2);
            Environment.Exit(0);
        }
        public async static void LoadCSV()
        {
            var topLevel = TopLevel.GetTopLevel(MainWindow.Instance);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Open Run File",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                new FilePickerFileType("Chrome Exported Password")
                {
                    Patterns = new[] { "*.csv" }
                }
                    }
                });
            if (files.Count == 0) return;
            var path = files[0].Path.LocalPath;

            var lines = File.ReadAllLines(path);
            foreach (var line in lines.Skip(1))
            {
                var value = line.Split(",");
                AddOrUpdate(new PasswordItem() { Name = value[0], Url = value[1], Username = value[2], Password = value[3], Notes = value[4] });
            }
            Save();
            RefreshBinding();
        }
    }
}