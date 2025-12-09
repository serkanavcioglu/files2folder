using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace Files2Folder
{
    /// <summary>
    /// SendTo klasörüne kısayol kurulum ve kaldırma işlemleri.
    /// COM interop ile Windows kısayolu oluşturur.
    /// </summary>
    public static class SendToInstaller
    {
        /// <summary>
        /// SendTo klasörünün yolunu döndürür.
        /// </summary>
        private static string GetSendToPath()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.SendTo);
        }

        /// <summary>
        /// Uygulamayı kurar:
        /// 1. SendTo klasörüne kısayol ekler
        /// 2. Exe klasörüne kaldırma kısayolu ekler
        /// </summary>
        public static InstallResult Install()
        {
            var result = new InstallResult();

            try
            {
                // Single file publish için Environment.ProcessPath kullan
                string exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath))
                {
                    exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                }

                string exeDir = Path.GetDirectoryName(exePath);
                string sendToPath = GetSendToPath();

                // 1. SendTo kısayolu oluştur
                string sendToShortcut = Path.Combine(sendToPath, Strings.ShortcutName);
                CreateShortcut(sendToShortcut, exePath, "", Strings.ShortcutDescription);

                // 2. Kaldırma kısayolu oluştur (exe'nin yanına)
                string uninstallShortcut = Path.Combine(exeDir, Strings.UninstallShortcutName);
                CreateShortcut(uninstallShortcut, exePath, "-uninstall", Strings.UninstallShortcutDescription);

                result.Success = true;
                result.Message = Strings.InstallSuccessMessage(
                    Strings.ShortcutName.Replace(".lnk", ""),
                    Strings.UninstallShortcutName.Replace(".lnk", ""));
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = Strings.InstallError(ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Uygulamayı kaldırır:
        /// 1. SendTo kısayolunu siler
        /// 2. Kaldırma kısayolunu siler
        /// </summary>
        public static InstallResult Uninstall()
        {
            var result = new InstallResult();

            try
            {
                // Single file publish için Environment.ProcessPath kullan
                string exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath))
                {
                    exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                }

                string exeDir = Path.GetDirectoryName(exePath);
                string sendToPath = GetSendToPath();

                // 1. SendTo kısayolunu sil (her iki dilde de dene)
                DeleteShortcutIfExists(Path.Combine(sendToPath, "Öğelerle Yeni Klasör.lnk"));
                DeleteShortcutIfExists(Path.Combine(sendToPath, "New Folder with Selection.lnk"));

                // 2. Kaldırma kısayolunu sil (her iki dilde de dene)
                DeleteShortcutIfExists(Path.Combine(exeDir, "Kaldır - Files2Folder.lnk"));
                DeleteShortcutIfExists(Path.Combine(exeDir, "Uninstall - Files2Folder.lnk"));

                result.Success = true;
                result.Message = Strings.UninstallSuccessMessage;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = Strings.UninstallError(ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Kısayol dosyasını siler (varsa).
        /// </summary>
        private static void DeleteShortcutIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        /// <summary>
        /// Windows kısayolu (.lnk) oluşturur.
        /// COM interop kullanarak IShellLink arayüzü ile kısayol oluşturur.
        /// </summary>
        private static void CreateShortcut(string shortcutPath, string targetPath, string arguments, string description)
        {
            IShellLink link = (IShellLink)new ShellLink();

            link.SetPath(targetPath);
            link.SetArguments(arguments);
            link.SetDescription(description);
            link.SetWorkingDirectory(Path.GetDirectoryName(targetPath));
            link.SetIconLocation(targetPath, 0); // Exe'nin ikonunu kullan

            IPersistFile file = (IPersistFile)link;
            file.Save(shortcutPath, false);
        }

        /// <summary>
        /// Uygulamanın kurulu olup olmadığını kontrol eder.
        /// </summary>
        public static bool IsInstalled()
        {
            string sendToPath = GetSendToPath();
            // Her iki dildeki kısayolu kontrol et
            return File.Exists(Path.Combine(sendToPath, "Öğelerle Yeni Klasör.lnk")) ||
                   File.Exists(Path.Combine(sendToPath, "New Folder with Selection.lnk"));
        }

        #region COM Interop

        [ComImport]
        [Guid("00021401-0000-0000-C000-000000000046")]
        private class ShellLink
        {
        }

        [ComImport]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        [Guid("000214F9-0000-0000-C000-000000000046")]
        private interface IShellLink
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cchMaxPath, out IntPtr pfd, int fFlags);
            void GetIDList(out IntPtr ppidl);
            void SetIDList(IntPtr pidl);
            void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cchMaxName);
            void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
            void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cchMaxPath);
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
            void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cchMaxPath);
            void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
            void GetHotkey(out short pwHotkey);
            void SetHotkey(short wHotkey);
            void GetShowCmd(out int piShowCmd);
            void SetShowCmd(int iShowCmd);
            void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cchIconPath, out int piIcon);
            void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
            void Resolve(IntPtr hwnd, int fFlags);
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
        }

        #endregion
    }

    /// <summary>
    /// Kurulum/kaldırma işleminin sonucu
    /// </summary>
    public class InstallResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
