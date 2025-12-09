using System;
using System.IO;
using System.Security.Cryptography;

namespace Files2Folder
{
    /// <summary>
    /// Dosya doğrulama işlemleri için yardımcı sınıf.
    /// MD5 checksum hesaplama ve karşılaştırma yapar.
    /// </summary>
    public static class FileVerifier
    {
        /// <summary>
        /// Bir dosyanın MD5 checksum'ını hesaplar.
        /// Streaming kullanarak büyük dosyaları bellek taşması olmadan işler.
        /// </summary>
        public static string ComputeMD5(string filePath)
        {
            using (var md5 = MD5.Create())
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096 * 16))
            {
                byte[] hash = md5.ComputeHash(stream);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// Kaynak ve hedef dosyayı karşılaştırır.
        /// Önce boyut kontrolü (hızlı), sonra MD5 kontrolü (kesin) yapar.
        /// </summary>
        public static VerificationResult VerifyFile(string sourcePath, string destPath)
        {
            // Hedef var mı?
            if (!File.Exists(destPath))
            {
                return new VerificationResult
                {
                    Success = false,
                    ErrorMessage = Strings.DestinationNotFound(Path.GetFileName(destPath))
                };
            }

            var sourceInfo = new FileInfo(sourcePath);
            var destInfo = new FileInfo(destPath);

            // Boyut kontrolü (hızlı)
            if (sourceInfo.Length != destInfo.Length)
            {
                return new VerificationResult
                {
                    Success = false,
                    ErrorMessage = Strings.SizeMismatch(Path.GetFileName(sourcePath), sourceInfo.Length, destInfo.Length)
                };
            }

            // MD5 kontrolü (kesin)
            string sourceHash = ComputeMD5(sourcePath);
            string destHash = ComputeMD5(destPath);

            if (!string.Equals(sourceHash, destHash, StringComparison.OrdinalIgnoreCase))
            {
                return new VerificationResult
                {
                    Success = false,
                    ErrorMessage = Strings.ChecksumMismatch(Path.GetFileName(sourcePath))
                };
            }

            return new VerificationResult { Success = true };
        }

        /// <summary>
        /// Kaynak ve hedef klasörü recursive olarak karşılaştırır.
        /// </summary>
        public static VerificationResult VerifyDirectory(string sourceDir, string destDir)
        {
            // Hedef klasör var mı?
            if (!Directory.Exists(destDir))
            {
                return new VerificationResult
                {
                    Success = false,
                    ErrorMessage = Strings.DestinationFolderNotFound(Path.GetFileName(destDir))
                };
            }

            // Tüm dosyaları kontrol et
            var sourceFiles = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            foreach (var sourceFile in sourceFiles)
            {
                string relativePath = sourceFile.Substring(sourceDir.Length).TrimStart(Path.DirectorySeparatorChar);
                string destFile = Path.Combine(destDir, relativePath);

                var result = VerifyFile(sourceFile, destFile);
                if (!result.Success)
                {
                    return result;
                }
            }

            // Tüm alt klasörlerin var olduğunu kontrol et
            var sourceDirs = Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories);
            foreach (var subDir in sourceDirs)
            {
                string relativePath = subDir.Substring(sourceDir.Length).TrimStart(Path.DirectorySeparatorChar);
                string destSubDir = Path.Combine(destDir, relativePath);

                if (!Directory.Exists(destSubDir))
                {
                    return new VerificationResult
                    {
                        Success = false,
                        ErrorMessage = Strings.DestinationSubfolderNotFound(relativePath)
                    };
                }
            }

            return new VerificationResult { Success = true };
        }
    }

    /// <summary>
    /// Doğrulama sonucu
    /// </summary>
    public class VerificationResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}
