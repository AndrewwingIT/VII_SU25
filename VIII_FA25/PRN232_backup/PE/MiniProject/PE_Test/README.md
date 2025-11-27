# Exam Submission Manager - Microservices Edition

## Overview

WPF desktop application for managing and reviewing student exam submissions with microservices architecture.

## 🎯 Key Features

- ✅ **Automatic exam processing** - Extract ZIP archives, scan submissions
- ✅ **Smart validation** - Detect duplicates, banned keywords, invalid formats
- ✅ **Excel export** - Generate marking sheets with comments
- ✅ **🚀 GitHub integration** - Auto-create repos and upload code (NEW!)
- ✅ **Google Drive upload** - Package and upload to cloud
- ✅ **Microservices architecture** - Scalable backend API

## 🚀 NEW: GitHub Auto-Upload

**Best way to review student code!**

### Why GitHub?
- 🔍 **Syntax highlighting** - Professional code display
- 📝 **Inline comments** - Comment on specific lines
- 🌐 **Easy sharing** - One URL for all reviewers
- 📱 **Mobile friendly** - Review anywhere
- 🔒 **Version control** - Track changes automatically

### Quick Setup (one-time):
```powershell
# Install GitHub CLI
winget install --id GitHub.cli

# Login
gh auth login

# Verify
gh auth status
```

### Usage:
1. Process exam ZIP file
2. Scan submissions
3. Click **"🚀 Upload GitHub"** button
4. Repo created automatically!

📖 **Full guide**: See [QUICKSTART_GITHUB.md](Asm_Interface/QUICKSTART_GITHUB.md)

## 🏗️ Architecture

```
WPF Frontend (Desktop App)
    ↓ HTTP/JSON
ASP.NET Core API (Port 7001)
    ↓
Shared Service Library
    ↓
EPPlus, Google Drive, File System
```

### Projects:
- **Asm_Interface** - WPF frontend application
- **ASM_Apis** - REST API backend
- **Service** - Shared business logic
- **Contracts** - DTOs for communication

## 🛠️ Technology Stack

- **.NET 8.0** - Framework
- **WPF** - Desktop UI
- **ASP.NET Core** - Web API
- **EPPlus 8.2.1** - Excel processing
- **GitHub CLI** - Repository automation
- **Google Drive API** - Cloud storage

## 📦 Setup

### Prerequisites:
- .NET 8.0 SDK
- Visual Studio 2022 or JetBrains Rider
- GitHub CLI (for GitHub upload feature)

### Build:
```powershell
cd Asm_Interface
dotnet build
```

### Run API:
```powershell
cd ASM_Apis
dotnet run --launch-profile https
# API available at https://localhost:7001
```

### Run WPF:
```powershell
cd Asm_Interface
dotnet run
```

## 📖 Documentation

- **[QUICKSTART_GITHUB.md](Asm_Interface/QUICKSTART_GITHUB.md)** - GitHub feature quick start
- **[GITHUB_INTEGRATION.md](Asm_Interface/GITHUB_INTEGRATION.md)** - Detailed GitHub guide
- **[GITHUB_IMPLEMENTATION.md](Asm_Interface/GITHUB_IMPLEMENTATION.md)** - Technical details
- **[MICROSERVICES_GUIDE.md](Asm_Interface/MICROSERVICES_GUIDE.md)** - Architecture guide

## 🎓 Workflow

### 1. Upload Exam Archive
- Select exam ZIP file
- System extracts submissions, Excel, SQL files
- Validates structure

### 2. Scan Submissions
- Detects student ID and name
- Checks for banned keywords
- Identifies duplicates (hash comparison)
- Validates file formats

### 3. Review Results
- View statistics (valid/invalid/duplicate)
- See detailed student list
- Export to Excel with comments

### 4. Upload to GitHub (Recommended!)
- Click "🚀 Upload GitHub"
- Auto-creates repository
- Uploads source code only (excludes bin/obj)
- Generates README with statistics
- Opens in browser for review

### Alternative: Google Drive
- Package valid submissions + Excel
- Upload to Google Drive
- Get shareable link

## 🔧 Configuration

### EPPlus License (Required):
Set automatically on startup as non-commercial.

### Google Drive (Optional):
1. Get credentials from Google Cloud Console
2. Place `credentials.json` in app folder
3. First run will open browser for authorization

### GitHub CLI (For upload feature):
```powershell
# Check installation
gh --version

# Login
gh auth login

# Check status
gh auth status
```

## 📊 Features Detail

### Smart Validation:
- ✅ Banned keyword detection
- ✅ Duplicate detection (SHA256 hash)
- ✅ File format validation
- ✅ Naming convention check
- ✅ Solution file verification

### Export Options:
- 📄 Excel marking sheet
- 🗜️ ZIP package (valid submissions only)
- ☁️ Google Drive upload
- 🚀 GitHub repository

### Automatic Cleanup:
- Temp folders older than 1 hour auto-deleted
- No manual cleanup needed
- Safe (only deletes exam-related temps)

## 🆚 GitHub vs Google Drive

| Feature | GitHub | Google Drive |
|---------|--------|--------------|
| Code review | ✅ Excellent | ❌ Basic |
| Syntax highlighting | ✅ Yes | ❌ No |
| Inline comments | ✅ Yes | ❌ No |
| Version control | ✅ Built-in | ❌ No |
| Setup complexity | ✅ Simple | ⚠️ Complex |
| Mobile access | ✅ Great | ⚠️ Limited |
| Public sharing | ✅ Easy | ⚠️ Limited |

**Recommendation**: Use GitHub for code review, Google Drive for document archives.

## 🐛 Troubleshooting

### Build Errors:
```powershell
# Clean and rebuild
dotnet clean
dotnet build
```

### API Connection Issues:
- Check API is running on port 7001
- Verify firewall settings
- Check CORS configuration

### GitHub Upload Issues:
```powershell
# Verify GitHub CLI
gh --version

# Check authentication
gh auth status

# Re-login if needed
gh auth login
```

### EPPlus License Errors:
- Should auto-configure on startup
- Environment variable: EPPlusLicense=NonCommercial
- Check ServiceInitializer.cs

## 📝 Exam File Format

Expected ZIP structure:
```
ExamArchive.zip
├── MSSV1_TenSV1/
│   └── [student files]
├── MSSV2_TenSV2/
│   └── [student files]
├── MarkingSheet.xlsx
├── ExamSQL.sql
└── ExamDoc.pdf
```

Student submission naming:
```
SE123456_NguyenVanA.cs
SE123456_NguyenVanA.zip
```

## 🔒 Security & Privacy

### GitHub Uploads:
- ⚠️ Repositories are PUBLIC by default
- DO NOT upload sensitive data (passwords, API keys)
- Student code will be publicly visible
- Consider for educational purposes only

### Google Drive:
- Requires OAuth authentication
- Files stored in your Google Drive
- Private by default

## 🚀 Future Enhancements

Possible additions:
- [ ] Private GitHub repositories option
- [ ] Automated grading
- [ ] Plagiarism detection
- [ ] AI code review integration
- [ ] GitHub Actions CI/CD setup
- [ ] Batch processing multiple exams
- [ ] Email notifications

## 📄 License

Educational project - PRN232 Assignment

## 👥 Contributing

This is an educational project. Contributions welcome for learning purposes.

## 📞 Support

- Check documentation files in Asm_Interface folder
- Review QUICKSTART_GITHUB.md for GitHub features
- See MICROSERVICES_GUIDE.md for architecture details

---

**Made with ❤️ for educators reviewing student code**
