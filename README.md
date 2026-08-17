# 📋 Clipboard Manager

> Bringing one of my old projects back to life — this time with a better design, cleaner structure, and more features.

A modern Windows clipboard manager built with **C# and WPF**.

Clipboard Manager monitors your clipboard and saves copied text so you can easily search, reuse, pin, and manage previously copied content.

---

## ✨ Features

- 📋 Automatically monitors copied text
- 💾 Saves clipboard history using SQLite
- 🔍 Search through clipboard history
- 📌 Pin important clipboard items
- 📄 Copy previous items back to your clipboard
- 🗑️ Delete clipboard items
- 🎨 Modern dark user interface
- ⚡ Fast and lightweight

---

## 🖥️ Preview

<!-- Add screenshots here -->

![Clipboard Manager Preview](screenshots/preview.png)

---

## 🛠️ Built With

- **C#**
- **.NET 10**
- **WPF**
- **SQLite**
- **Microsoft.Data.Sqlite**

---

## 📂 Project Structure

```text
Clipboard-Monitoring/
│
├── .gitignore
├── README.md
│
└── ClipboardManager/
    ├── Commands/
    ├── Converters/
    ├── Models/
    ├── Services/
    ├── Themes/
    ├── ViewModels/
    │
    ├── App.xaml
    ├── App.xaml.cs
    ├── MainWindow.xaml
    ├── MainWindow.xaml.cs
    └── ClipboardManager.csproj
