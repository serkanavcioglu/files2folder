using System;
using System.Collections.Generic;
using System.IO;

namespace Files2Folder
{
    /// <summary>
    /// Güvenli dosya taşıma işlemleri.
    /// Kopyala -> Doğrula -> Sil mantığıyla çalışır.
    /// </summary>
    public class SafeFileMover
    {
        private const int MaxFolderAttempts = 1000;

        /// <summary>
        /// Seçilen öğeleri yeni bir klasöre güvenli şekilde taşır.
        /// </summary>
        public MoveResult MoveItems(string[] sourcePaths)
        {
            var result = new MoveResult();

            if (sourcePaths == null || sourcePaths.Length == 0)
            {
                result.Success = false;
                result.ErrorMessage = Strings.NoItemsToMove;
                return result;
            }

            // Geçerli yolları filtrele
            var validPaths = new List<string>();
            foreach (var path in sourcePaths)
            {
                if (File.Exists(path) || Directory.Exists(path))
                {
                    validPaths.Add(path);
                }
            }

            if (validPaths.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = Strings.NoValidItems;
                return result;
            }

            // Hedef klasörün konumunu belirle (ilk öğenin bulunduğu klasör)
            string parentDir = Path.GetDirectoryName(validPaths[0]);
            if (string.IsNullOrEmpty(parentDir))
            {
                result.Success = false;
                result.ErrorMessage = Strings.CannotDetermineParent;
                return result;
            }

            // 1. Ön kontroller - kilitli dosya var mı?
            var lockCheckResult = CheckForLockedFiles(validPaths);
            if (!lockCheckResult.Success)
            {
                return lockCheckResult;
            }

            // 2. Benzersiz klasör adı oluştur
            string targetFolder;
            try
            {
                targetFolder = CreateUniqueFolder(parentDir);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = Strings.FolderCreateError(ex.Message);
                return result;
            }

            // 3. Kopyalama
            var copiedItems = new List<CopiedItem>();
            try
            {
                foreach (var sourcePath in validPaths)
                {
                    string itemName = Path.GetFileName(sourcePath);
                    string destPath = Path.Combine(targetFolder, itemName);

                    if (File.Exists(sourcePath))
                    {
                        File.Copy(sourcePath, destPath, false);
                        copiedItems.Add(new CopiedItem { SourcePath = sourcePath, DestPath = destPath, IsDirectory = false });
                    }
                    else if (Directory.Exists(sourcePath))
                    {
                        CopyDirectory(sourcePath, destPath);
                        copiedItems.Add(new CopiedItem { SourcePath = sourcePath, DestPath = destPath, IsDirectory = true });
                    }
                }
            }
            catch (Exception ex)
            {
                // Kopyalama başarısız - temizlik yap
                CleanupCopiedItems(copiedItems);
                try { Directory.Delete(targetFolder, true); } catch { }

                result.Success = false;
                result.ErrorMessage = Strings.CopyError(ex.Message);
                return result;
            }

            // 4. Doğrulama
            foreach (var item in copiedItems)
            {
                VerificationResult verifyResult;
                if (item.IsDirectory)
                {
                    verifyResult = FileVerifier.VerifyDirectory(item.SourcePath, item.DestPath);
                }
                else
                {
                    verifyResult = FileVerifier.VerifyFile(item.SourcePath, item.DestPath);
                }

                if (!verifyResult.Success)
                {
                    // Doğrulama başarısız - kaynakları SİLME, kopyaları bırak
                    result.Success = false;
                    result.ErrorMessage = Strings.VerificationError(verifyResult.ErrorMessage, targetFolder);
                    return result;
                }
            }

            // 5. Silme (doğrulama başarılı)
            var deleteErrors = new List<string>();
            foreach (var item in copiedItems)
            {
                try
                {
                    if (item.IsDirectory)
                    {
                        Directory.Delete(item.SourcePath, true);
                    }
                    else
                    {
                        File.Delete(item.SourcePath);
                    }
                }
                catch (Exception ex)
                {
                    deleteErrors.Add($"{Path.GetFileName(item.SourcePath)}: {ex.Message}");
                }
            }

            if (deleteErrors.Count > 0)
            {
                result.Success = true;
                result.HasWarnings = true;
                result.ErrorMessage = Strings.DeleteWarning(string.Join("\n", deleteErrors));
            }
            else
            {
                result.Success = true;
            }

            result.TargetFolder = targetFolder;
            return result;
        }

        /// <summary>
        /// Kilitli dosya kontrolü yapar.
        /// </summary>
        private MoveResult CheckForLockedFiles(List<string> paths)
        {
            var result = new MoveResult { Success = true };
            var lockedFiles = new List<string>();

            foreach (var path in paths)
            {
                if (File.Exists(path))
                {
                    if (IsFileLocked(path))
                    {
                        lockedFiles.Add(Path.GetFileName(path));
                    }
                }
                else if (Directory.Exists(path))
                {
                    // Klasördeki tüm dosyaları kontrol et
                    foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                    {
                        if (IsFileLocked(file))
                        {
                            string relativePath = file.Substring(path.Length).TrimStart(Path.DirectorySeparatorChar);
                            lockedFiles.Add($"{Path.GetFileName(path)}\\{relativePath}");
                        }
                    }
                }
            }

            if (lockedFiles.Count > 0)
            {
                result.Success = false;
                result.ErrorMessage = Strings.FilesInUse(string.Join("\n", lockedFiles));
            }

            return result;
        }

        /// <summary>
        /// Dosyanın kilitli olup olmadığını kontrol eder.
        /// </summary>
        private bool IsFileLocked(string filePath)
        {
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                // Erişim izni yok - bu da bir engel
                return true;
            }
        }

        /// <summary>
        /// Benzersiz klasör adı ile yeni klasör oluşturur.
        /// </summary>
        private string CreateUniqueFolder(string parentDir)
        {
            string baseName = Strings.FolderName;
            string folderPath = Path.Combine(parentDir, baseName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                return folderPath;
            }

            for (int i = 1; i <= MaxFolderAttempts; i++)
            {
                folderPath = Path.Combine(parentDir, $"{baseName} {i}");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    return folderPath;
                }
            }

            throw new InvalidOperationException(Strings.MaxFolderAttemptsError(MaxFolderAttempts));
        }

        /// <summary>
        /// Klasörü recursive olarak kopyalar.
        /// </summary>
        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            // Dosyaları kopyala
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(destDir, fileName);
                File.Copy(file, destFile, false);
            }

            // Alt klasörleri recursive kopyala
            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(destDir, dirName);
                CopyDirectory(subDir, destSubDir);
            }
        }

        /// <summary>
        /// Kopyalanmış öğeleri temizler (hata durumunda rollback).
        /// </summary>
        private void CleanupCopiedItems(List<CopiedItem> copiedItems)
        {
            foreach (var item in copiedItems)
            {
                try
                {
                    if (item.IsDirectory && Directory.Exists(item.DestPath))
                    {
                        Directory.Delete(item.DestPath, true);
                    }
                    else if (File.Exists(item.DestPath))
                    {
                        File.Delete(item.DestPath);
                    }
                }
                catch
                {
                    // Temizlik sırasında hata olursa sessizce devam et
                }
            }
        }

        private class CopiedItem
        {
            public string SourcePath { get; set; }
            public string DestPath { get; set; }
            public bool IsDirectory { get; set; }
        }
    }

    /// <summary>
    /// Taşıma işleminin sonucu
    /// </summary>
    public class MoveResult
    {
        public bool Success { get; set; }
        public bool HasWarnings { get; set; }
        public string ErrorMessage { get; set; }
        public string TargetFolder { get; set; }
    }
}
