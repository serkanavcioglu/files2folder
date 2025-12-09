using System.Globalization;

namespace Files2Folder
{
    /// <summary>
    /// Uygulama metinleri - Türkçe ve İngilizce dil desteği.
    /// Sistem diline göre otomatik seçim yapar.
    /// </summary>
    public static class Strings
    {
        private static bool IsTurkish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr";

        // Klasör adı
        public static string FolderName => IsTurkish
            ? "Öğelerle Yeni Klasör"
            : "New Folder with Selection";

        // Kısayol adları
        public static string ShortcutName => IsTurkish
            ? "Öğelerle Yeni Klasör.lnk"
            : "New Folder with Selection.lnk";

        public static string UninstallShortcutName => IsTurkish
            ? "Kaldır - Files2Folder.lnk"
            : "Uninstall - Files2Folder.lnk";

        // Kısayol açıklamaları
        public static string ShortcutDescription => IsTurkish
            ? "Seçili öğeleri yeni klasöre taşı"
            : "Move selected items to a new folder";

        public static string UninstallShortcutDescription => IsTurkish
            ? "Files2Folder'ı kaldır"
            : "Uninstall Files2Folder";

        // Kurulum mesajları
        public static string InstallSuccessTitle => IsTurkish
            ? "Files2Folder - Kurulum"
            : "Files2Folder - Installation";

        public static string InstallSuccessMessage(string shortcutDisplayName, string uninstallDisplayName) => IsTurkish
            ? $"Kurulum başarılı!\n\n" +
              $"Kullanım: Dosyaları seçin → Sağ tık → Gönder → \"{shortcutDisplayName}\"\n\n" +
              $"Kaldırmak için: \"{uninstallDisplayName}\" kısayolunu çalıştırın."
            : $"Installation successful!\n\n" +
              $"Usage: Select files → Right-click → Send to → \"{shortcutDisplayName}\"\n\n" +
              $"To uninstall: Run the \"{uninstallDisplayName}\" shortcut.";

        public static string InstallErrorTitle => IsTurkish
            ? "Files2Folder - Kurulum Hatası"
            : "Files2Folder - Installation Error";

        public static string InstallError(string message) => IsTurkish
            ? $"Kurulum hatası: {message}"
            : $"Installation error: {message}";

        // Kaldırma mesajları
        public static string UninstallTitle => IsTurkish
            ? "Files2Folder - Kaldırma"
            : "Files2Folder - Uninstall";

        public static string UninstallConfirm => IsTurkish
            ? "Files2Folder'ı kaldırmak istediğinizden emin misiniz?"
            : "Are you sure you want to uninstall Files2Folder?";

        public static string UninstallSuccessMessage => IsTurkish
            ? "Kaldırma başarılı!\n\n" +
              "SendTo menüsündeki kısayol ve kaldırma kısayolu silindi.\n\n" +
              "Not: Files2Folder.exe dosyasını manuel olarak silebilirsiniz."
            : "Uninstall successful!\n\n" +
              "The SendTo shortcut and uninstall shortcut have been removed.\n\n" +
              "Note: You can manually delete the Files2Folder.exe file.";

        public static string UninstallErrorTitle => IsTurkish
            ? "Files2Folder - Kaldırma Hatası"
            : "Files2Folder - Uninstall Error";

        public static string UninstallError(string message) => IsTurkish
            ? $"Kaldırma hatası: {message}"
            : $"Uninstall error: {message}";

        // Taşıma hataları
        public static string ErrorTitle => IsTurkish
            ? "Files2Folder - Hata"
            : "Files2Folder - Error";

        public static string WarningTitle => IsTurkish
            ? "Files2Folder - Uyarı"
            : "Files2Folder - Warning";

        public static string UnexpectedErrorTitle => IsTurkish
            ? "Beklenmeyen Hata"
            : "Unexpected Error";

        public static string NoItemsToMove => IsTurkish
            ? "Taşınacak öğe bulunamadı."
            : "No items to move.";

        public static string NoValidItems => IsTurkish
            ? "Geçerli dosya veya klasör bulunamadı."
            : "No valid files or folders found.";

        public static string CannotDetermineParent => IsTurkish
            ? "Üst klasör belirlenemedi."
            : "Could not determine parent folder.";

        public static string FolderCreateError(string message) => IsTurkish
            ? $"Klasör oluşturulamadı: {message}"
            : $"Could not create folder: {message}";

        public static string CopyError(string message) => IsTurkish
            ? $"Kopyalama hatası: {message}"
            : $"Copy error: {message}";

        public static string MaxFolderAttemptsError(int attempts) => IsTurkish
            ? $"{attempts} denemeden sonra benzersiz klasör adı bulunamadı."
            : $"Could not find a unique folder name after {attempts} attempts.";

        // Doğrulama hataları
        public static string DestinationNotFound(string fileName) => IsTurkish
            ? $"Hedef dosya bulunamadı: {fileName}"
            : $"Destination file not found: {fileName}";

        public static string SizeMismatch(string fileName, long sourceSize, long destSize) => IsTurkish
            ? $"Boyut uyuşmazlığı: {fileName} (Kaynak: {sourceSize} byte, Hedef: {destSize} byte)"
            : $"Size mismatch: {fileName} (Source: {sourceSize} bytes, Destination: {destSize} bytes)";

        public static string ChecksumMismatch(string fileName) => IsTurkish
            ? $"Checksum uyuşmazlığı: {fileName} (dosya bozulmuş olabilir)"
            : $"Checksum mismatch: {fileName} (file may be corrupted)";

        public static string DestinationFolderNotFound(string folderName) => IsTurkish
            ? $"Hedef klasör bulunamadı: {folderName}"
            : $"Destination folder not found: {folderName}";

        public static string DestinationSubfolderNotFound(string relativePath) => IsTurkish
            ? $"Hedef alt klasör bulunamadı: {relativePath}"
            : $"Destination subfolder not found: {relativePath}";

        public static string VerificationError(string errorMessage, string targetFolder) => IsTurkish
            ? $"Doğrulama hatası: {errorMessage}\n\n" +
              "Güvenlik nedeniyle kaynak dosyalar silinmedi.\n" +
              $"Kopyalanan dosyalar şurada: {targetFolder}"
            : $"Verification error: {errorMessage}\n\n" +
              "Source files were not deleted for safety reasons.\n" +
              $"Copied files are located at: {targetFolder}";

        public static string DeleteWarning(string errors) => IsTurkish
            ? $"Taşıma tamamlandı ancak bazı kaynak dosyalar silinemedi:\n{errors}"
            : $"Move completed but some source files could not be deleted:\n{errors}";

        // Kilitli dosya hataları
        public static string FilesInUse(string fileList) => IsTurkish
            ? "Aşağıdaki dosyalar başka bir program tarafından kullanılıyor:\n\n" +
              fileList +
              "\n\nLütfen ilgili programları kapatıp tekrar deneyin."
            : "The following files are in use by another program:\n\n" +
              fileList +
              "\n\nPlease close the related programs and try again.";
    }
}
