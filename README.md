# Files2Folder

A simple Windows utility that replicates macOS Finder's "New Folder with Selection" feature. Select files and folders, right-click, and instantly move them into a new folder.

![Windows](https://img.shields.io/badge/platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![License](https://img.shields.io/badge/license-MIT-green)

## Features

- **Safe Move**: Copy → Verify (MD5) → Delete - your files are never at risk
- **Multi-language**: Automatic Turkish/English based on system language
- **Lightweight**: ~300 KB single executable
- **No Admin Required**: Installs to user's SendTo folder
- **Handles Locked Files**: Warns you before attempting to move files in use

## Installation

1. Download `Files2Folder.exe` from [Releases](../../releases)
2. Place it in a permanent location (e.g., `C:\Tools\`)
3. Run `Files2Folder.exe` (double-click)
4. Done! You'll see a success message.

> **Note**: The exe location becomes the working directory. If you move the exe to another folder later, you'll need to run it again to reinstall.

## Usage

1. Select files/folders in Windows Explorer
2. Right-click → **Send to** → **New Folder with Selection** (or "Öğelerle Yeni Klasör" in Turkish)
3. Files are moved to a new folder in the same location

## Uninstall

Run the "Uninstall - Files2Folder" shortcut created next to the exe, or run:
```
Files2Folder.exe -uninstall
```

## How It Works

```
1. Copy files to new folder
2. Verify each file (size + MD5 checksum)
3. Delete originals only if verification passes
4. If anything fails → originals are kept safe
```

## Requirements

- Windows 10/11
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0/runtime)

## Building from Source

```bash
git clone https://github.com/serkanavcioglu/Files2Folder.git
cd Files2Folder/Files2Folder
dotnet publish -c Release -o ../publish
```

## License

MIT License - see [LICENSE](LICENSE)

## Fork

If you fork this project, please provide attribution to the original repository.

---

# Türkçe

macOS Finder'daki "Seçimle Yeni Klasör" özelliğini Windows'a getiren basit bir araç. Dosyaları seçin, sağ tıklayın ve anında yeni bir klasöre taşıyın.

## Özellikler

- **Güvenli Taşıma**: Kopyala → Doğrula (MD5) → Sil - dosyalarınız asla risk altında değil
- **Çoklu Dil**: Sistem diline göre otomatik Türkçe/İngilizce
- **Hafif**: ~300 KB tek çalıştırılabilir dosya
- **Admin Gerektirmez**: Kullanıcının SendTo klasörüne kurulur
- **Kilitli Dosya Kontrolü**: Kullanımda olan dosyaları taşımadan önce uyarır

## Kurulum

1. [Releases](../../releases) sayfasından `Files2Folder.exe` dosyasını indirin
2. Kalıcı bir konuma yerleştirin (örn. `C:\Tools\`)
3. `Files2Folder.exe` dosyasını çalıştırın (çift tıklayın)
4. Tamam! Başarı mesajını göreceksiniz.

> **Not**: Exe'nin bulunduğu konum çalışma dizini olarak kabul edilir. Exe'yi daha sonra başka bir klasöre taşırsanız, yeniden kurulum için tekrar çalıştırmanız gerekir.

## Kullanım

1. Windows Gezgini'nde dosya/klasörleri seçin
2. Sağ tık → **Gönder** → **Öğelerle Yeni Klasör**
3. Dosyalar aynı konumda yeni bir klasöre taşınır

## Kaldırma

Exe'nin yanında oluşturulan "Kaldır - Files2Folder" kısayolunu çalıştırın veya:
```
Files2Folder.exe -uninstall
```

## Gereksinimler

- Windows 10/11
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0/runtime)

## Kaynak Koddan Derleme

```bash
git clone https://github.com/serkanavcioglu/Files2Folder.git
cd Files2Folder/Files2Folder
dotnet publish -c Release -o ../publish
```

## Lisans

MIT Lisansı - bkz. [LICENSE](LICENSE)

## Fork

Bu projeyi forklarsanız, lütfen orijinal repoya atıfta bulunun.

---

## Credits

Application icon provided by [icon-icons.com](https://icon-icons.com). Thanks for the great resource!
