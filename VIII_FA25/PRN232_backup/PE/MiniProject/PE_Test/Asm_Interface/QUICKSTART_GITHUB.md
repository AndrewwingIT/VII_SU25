# Quick Start: GitHub Auto-Upload Feature

## 🚀 Setup (One-Time)

### Step 1: Install GitHub CLI
```powershell
# Option 1: Using winget (recommended)
winget install --id GitHub.cli

# Option 2: Download installer
# Visit: https://cli.github.com/
```

### Step 2: Authenticate
```powershell
gh auth login
```
- Choose: **GitHub.com**
- Choose: **HTTPS**
- Choose: **Login with a web browser**
- Copy the code and paste it in the browser
- Authorize the application

### Step 3: Verify Setup
```powershell
# Check installation
gh --version

# Check authentication
gh auth status
```

Expected output:
```
✓ Logged in to github.com as YOUR_USERNAME
✓ Git operations for github.com configured to use https protocol.
```

## 📝 How to Use

### In the WPF Application:

1. **Upload Exam Archive** (as usual)
   - Click "Chọn file thi"
   - Select the exam ZIP file
   - Click "Xử lý file thi"

2. **Scan Submissions** (as usual)
   - Click "Scan toàn bộ"
   - Wait for scanning to complete
   - Review the results

3. **Upload to GitHub** (NEW!)
   - Click **"🚀 Upload GitHub"** button
   - Confirm the upload dialog
   - Wait for progress (20-30 seconds typical)
   - Click "Yes" to open repository in browser

### What Happens Automatically:

```
✅ Creates GitHub repository named: "ExamName-YYYY-MM-DD"
✅ Uploads only VALID submissions (not duplicates or invalid)
✅ Generates README.md with statistics and student table
✅ Creates .gitignore (excludes bin/obj/.vs folders)
✅ Commits and pushes all code
✅ Copies repository URL to clipboard
✅ Offers to open repository in browser
✅ Cleans up temporary files
```

## 🎯 Example Workflow

```
1. Process: PRN232_PE_Fall2024.zip
   ↓
2. Scan: 45 submissions found
   → 42 valid
   → 3 invalid/duplicate
   ↓
3. Click "🚀 Upload GitHub"
   ↓
4. Repository created:
   https://github.com/yourname/PRN232-PE-Fall2024
   ↓
5. Review code on GitHub with syntax highlighting
```

## 📊 Repository Structure

Your created repository will look like:

```
PRN232-PE-Fall2024/
│
├── README.md                    ← Exam statistics
│   ├── Total: 45 submissions
│   ├── Valid: 42 submissions
│   └── Student table
│
├── .gitignore                   ← Auto-generated
│
└── submissions/
    ├── SE123456_NguyenVanA/
    │   ├── Controllers/
    │   ├── Models/
    │   ├── *.csproj
    │   └── Program.cs
    │
    ├── SE123457_TranThiB/
    │   └── ...
    │
    └── ... (42 folders total)
```

## 💡 Benefits

### For Teachers:
- ✅ **Better code review**: Syntax highlighting, file navigation
- ✅ **Easy sharing**: Send one URL to reviewers
- ✅ **Professional**: Industry-standard platform
- ✅ **History**: Track any changes or updates
- ✅ **Comments**: Leave feedback on specific lines

### For Students:
- ✅ **Transparency**: Can see their submitted code
- ✅ **Learning**: Reference their past work
- ✅ **Portfolio**: Showcases their projects

## ⚠️ Troubleshooting

### Error: "GitHub CLI not installed"
**Solution**: Install GitHub CLI (see Step 1 above), then restart the app

### Error: "Not authenticated"
**Solution**: Run `gh auth login` in terminal (see Step 2 above)

### Error: "Failed to create repository"
**Possible causes**:
- No internet connection → Check WiFi
- Repository name already exists → Will auto-rename
- Not logged in → Run `gh auth status`

### Check your setup:
```powershell
# Is GitHub CLI installed?
gh --version

# Am I logged in?
gh auth status

# Can I create repos?
gh repo list
```

## 🔐 Privacy Notes

- Repositories are created as **PUBLIC** by default
- Anyone can see the student code
- Do NOT upload sensitive data (passwords, API keys)
- Consider this when using for official exams

**To make private** (requires GitHub subscription):
Edit line in `GitHubService.cs`:
```csharp
// Change:
--public
// To:
--private
```

## 🆚 Comparison: GitHub vs Google Drive

| Feature | GitHub | Google Drive |
|---------|--------|--------------|
| Code highlighting | ✅ Yes | ❌ No |
| Line-by-line navigation | ✅ Yes | ❌ No |
| Inline comments | ✅ Yes | ❌ No |
| Version control | ✅ Built-in | ❌ No |
| Setup complexity | ✅ Simple | ⚠️ Complex |
| Authentication | ✅ One command | ⚠️ Credentials file |
| Mobile review | ✅ Excellent | ⚠️ Limited |
| Code search | ✅ Built-in | ❌ No |
| Public sharing | ✅ Easy | ⚠️ Limited |

## 🎓 Best Practices

1. **Upload after scanning**
   - Scan all submissions first
   - Review the statistics
   - Then upload to GitHub

2. **One repo per exam**
   - Don't mix multiple exams
   - Keeps it organized
   - Easy to find later

3. **Review on GitHub**
   - Use GitHub's code browser
   - Leave comments on specific lines
   - Use GitHub Issues for questions

4. **Share with team**
   - Send the GitHub URL to other graders
   - Everyone sees the same code
   - Consistent review process

## 📞 Support

**GitHub CLI Issues**:
- Documentation: https://cli.github.com/manual/
- Issues: https://github.com/cli/cli/issues

**Application Issues**:
- Check: `GITHUB_INTEGRATION.md` for detailed guide
- Check: `GITHUB_IMPLEMENTATION.md` for technical details

## ✅ Quick Test

Test the feature with a small exam:

1. Create a test ZIP with 2-3 student submissions
2. Upload and scan in the app
3. Click "🚀 Upload GitHub"
4. Verify repository created
5. Check README formatting
6. Verify code uploaded correctly
7. Delete the test repository if desired:
   ```powershell
   gh repo delete yourname/test-repo
   ```

---

**You're all set!** 🎉

The next time you process an exam, just click "🚀 Upload GitHub" and your repository will be ready in seconds!
