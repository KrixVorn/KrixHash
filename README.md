### 

<p align="center">
  🌐 Language:
  <a href="./README.md">English</a> |
  <a href="./README-CN.md">简体中文</a>
</p>

<h1 align="center">KrixHash</h1>

<p align="center">
  ⚡ A tiny & fast SHA256 file comparison tool
</p>

### 🚀 Overview

![logo](images/logo.png)

**KrixHash** is a small but practical desktop tool to:

> 🔍 **Check whether two files are bit‑for‑bit identical**

No command line, no complex options —  
just drag and drop two files to get a reliable result.

### 🎯 Use Cases

- 📦 Verify that downloaded files (from cloud drive / official site / mirrors) have not been tampered with  
- 💾 Check whether backup files are identical  
- 🧪 Compare build artifacts or exported files  
- 🔐 Quickly validate file integrity  

---

### ✨ Key Features

- 🧲 **Drag & Drop**
  
  - Drag files directly from File Explorer
  - Hash calculation starts automatically, no configuration required

- 🔍 **Side‑by‑Side Comparison**
  
  - Shows both file paths and SHA256 values
  - Convenient for screenshots, logging, and auditing

- ✅ **Instant Result**
  
  - ✔ Match → green message
  - ✘ Mismatch → red message
  - Avoids mistakes from manual visual comparison

- 📦 **Large File Friendly**
  
  - Uses streaming SHA256 computation
  - Avoids high memory usage

- 🪶 **Lightweight Single File**
  
  - No external dependencies
  - Easy to carry and use anywhere



---

### 🛠️ Tech Stack

- 💻 Platform: Windows 10+
- ⚙️ Language: C# / .NET 8
- 🖼️ UI: Windows Forms
- 🔐 Algorithm: SHA256

---

### 📦 Build

```bash
dotnet publish -c Release -o publish
```

👉 The generated EXE can run standalone, without extra dependencies.

---

### 📖 Usage

1. Launch the application  
2. Drag the first file into the top drop area  
3. Drag the second file into the bottom drop area  
4. Read the result:
   - 🟢 **Hashes match** → files are identical  
   - 🔴 **Hashes differ** → files are different  

Click “Clear” to start over.

---

### 📁 Project Structure

- `Program.cs` → application entry point  
- `MainForm.cs` → core logic (drag & drop / hashing / comparison)  
- `MainForm.Designer.cs` → UI layout  
- `KrixHash.csproj` → project configuration  

---

### 🧭 Roadmap

- UI improvements  
- Shell integration / context‑menu support  

---

### 🤝 Contributing

Issues and PRs are welcome, including:

- UI/UX enhancements  
- Support for more hash algorithms  
- Performance improvements  
- Documentation updates  

---

### 📄 License

MIT License

---

### ⚡ One‑Line Summary

> If you are still manually comparing hashes in `cmd`,  
> **it's time to use KrixHash.**

# 
