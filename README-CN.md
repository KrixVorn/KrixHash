<p align="center">
  🌐 Language:
  <a href="./README.md">English</a> |
  <a href="./README-CN.md">简体中文</a>
</p>

<h1 align="center">KrixHash</h1>

<p align="center">
  ⚡ A tiny & fast SHA256 file comparison tool
</p>

## 🚀 项目简介

![logo](images/logo.png)

**KrixHash** 是一个简洁但实用的桌面工具，用于：

> 🔍 **判断两个文件是否在二进制层面完全一致（bit-for-bit identical）**

无需命令行，无需复杂操作 ——  
只需拖拽两个文件，即可获得可靠结果。

## 🎯 使用场景

- 📦 校验下载文件是否被篡改（网盘 / 官网 / 镜像）

- 💾 检查备份文件是否一致

- 🧪 对比构建产物、导出文件

- 🔐 快速验证文件完整性

---

## ✨ 核心特性

- 🧲 **拖拽即用**
  
  - 直接从资源管理器拖入文件
  
  - 自动开始计算，无需任何配置

- 🔍 **双文件并列比对**
  
  - 同时展示路径 + SHA256 值
  
  - 方便截图、记录、审计

- ✅ **实时结果判定**
  
  - ✔ 一致 → 绿色提示
  
  - ✘ 不一致 → 红色提示
  
  - 避免人工肉眼对比出错

- 📦 **支持大文件**
  
  - 使用流式 SHA256 计算
  
  - 不占用大量内存

- 🪶 **轻量单文件**
  
  - 无依赖
  
  - 可随身携带使用



---

## 🛠️ 技术栈

- 💻 平台：Windows 10+

- ⚙️ 语言：C# / .NET 8

- 🖼️ UI：Windows Forms

- 🔐 算法：SHA256

---

## 📦 构建

```bash
dotnet publish -c Release -o publish
```

👉 生成的 EXE 可直接独立运行，无需其他依赖

---

## 📖 使用说明

1. 启动程序

2. 将文件拖入上方区域

3. 将第二个文件拖入下方区域

4. 查看结果：
- 🟢 **哈希一致** → 文件完全相同

- 🔴 **哈希不一致** → 文件存在差异

点击“清空”即可重新开始

---

## 📁 项目结构

- `Program.cs` → 程序入口

- `MainForm.cs` → 核心逻辑（拖拽 / 哈希 / 比对）

- `MainForm.Designer.cs` → UI 布局

- `KrixHash.csproj` → 项目配置

---

## 🧭 未来计划

- UI界面优化

- 右键菜单集成

---

## 🤝 贡献

欢迎提交 Issue / PR：

- UI 优化

- 新算法支持

- 性能改进

- 文档完善

---

## 📄 License

MIT License

---

## ⚡ 一句话总结

> 如果你还在cmd手动命令行对比哈希 ——  
> **那你该用 KrixHash 了。**
