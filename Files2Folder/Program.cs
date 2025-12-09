using System;
using System.Windows.Forms;

namespace Files2Folder
{
    /// <summary>
    /// Files2Folder - Seçili dosyaları yeni klasöre taşıyan uygulama
    ///
    /// Kullanım:
    ///   Files2Folder.exe                    → Kurulum modu
    ///   Files2Folder.exe -uninstall         → Kaldırma modu
    ///   Files2Folder.exe dosya1 dosya2 ...  → Taşıma modu
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (args.Length == 0)
                {
                    // Kurulum modu
                    RunInstallMode();
                }
                else if (args.Length == 1 && args[0].Equals("-uninstall", StringComparison.OrdinalIgnoreCase))
                {
                    // Kaldırma modu
                    RunUninstallMode();
                }
                else
                {
                    // Taşıma modu
                    RunMoveMode(args);
                }
            }
            catch (Exception ex)
            {
                ShowError(Strings.UnexpectedErrorTitle, ex.Message);
            }
        }

        /// <summary>
        /// Kurulum modunu çalıştırır.
        /// </summary>
        private static void RunInstallMode()
        {
            var result = SendToInstaller.Install();

            if (result.Success)
            {
                ShowInfo(Strings.InstallSuccessTitle, result.Message);
            }
            else
            {
                ShowError(Strings.InstallErrorTitle, result.Message);
            }
        }

        /// <summary>
        /// Kaldırma modunu çalıştırır.
        /// </summary>
        private static void RunUninstallMode()
        {
            var confirmResult = MessageBox.Show(
                Strings.UninstallConfirm,
                Strings.UninstallTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            var result = SendToInstaller.Uninstall();

            if (result.Success)
            {
                ShowInfo(Strings.UninstallTitle, result.Message);
            }
            else
            {
                ShowError(Strings.UninstallErrorTitle, result.Message);
            }
        }

        /// <summary>
        /// Taşıma modunu çalıştırır.
        /// </summary>
        private static void RunMoveMode(string[] paths)
        {
            var mover = new SafeFileMover();
            var result = mover.MoveItems(paths);

            if (!result.Success)
            {
                ShowError(Strings.ErrorTitle, result.ErrorMessage);
            }
            else if (result.HasWarnings)
            {
                ShowWarning(Strings.WarningTitle, result.ErrorMessage);
            }
            // Başarılı ve uyarı yoksa sessizce kapat
        }

        /// <summary>
        /// Bilgi mesajı gösterir.
        /// </summary>
        private static void ShowInfo(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Uyarı mesajı gösterir.
        /// </summary>
        private static void ShowWarning(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Hata mesajı gösterir.
        /// </summary>
        private static void ShowError(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
