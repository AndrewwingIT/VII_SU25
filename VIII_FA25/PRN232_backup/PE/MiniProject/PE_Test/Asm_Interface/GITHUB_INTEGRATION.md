# GitHub Integration Guide

## Overview

The application now supports automatic GitHub repository creation and code upload for exam submissions, providing a better alternative to Google Drive for code review purposes.

## Prerequisites

### 1. Install GitHub CLI

Download and install GitHub CLI from: https://cli.github.com/

Or use winget:
```powershell
winget install --id GitHub.cli
```

Verify installation:
```powershell
gh --version
```

### 2. Authenticate with GitHub

Run this command once to login:
```powershell
gh auth login
```

Follow the prompts to:
1. Choose `GitHub.com`
2. Choose `HTTPS` protocol
3. Authenticate with web browser or token

Verify authentication:
```powershell
gh auth status
```

## How to Use

### From WPF Application

1. **Process Exam Archive**: Upload and process your exam ZIP file as usual
2. **Scan Submissions**: Scan all student submissions
3. **Upload to GitHub**: Click the "🚀 Upload GitHub" button

The application will:
- ✅ Check if GitHub CLI is installed
- ✅ Check if you're authenticated
- ✅ Create a new public repository with sanitized name
- ✅ Copy all valid submissions (source code only, excluding bin/obj/.vs)
- ✅ Generate a comprehensive README with statistics table
- ✅ Create a proper .gitignore for C# projects
- ✅ Commit and push all files to GitHub
- ✅ Open the repository URL in your browser
- ✅ Copy the URL to clipboard

### What Gets Uploaded

**Included:**
- ✅ All valid student submissions (source code)
- ✅ README.md with exam statistics and student table
- ✅ .gitignore configured for C#/.NET projects

**Excluded:**
- ❌ `bin/` folders (compiled binaries)
- ❌ `obj/` folders (build artifacts)
- ❌ `.vs/` folders (Visual Studio cache)
- ❌ Invalid or duplicate submissions

### Repository Structure

```
exam-repository/
├── README.md                          # Exam statistics and student list
├── .gitignore                         # Configured for C# projects
└── submissions/
    ├── SE123456_NguyenVanA/
    │   └── [student's project files]
    ├── SE123457_TranThiB/
    │   └── [student's project files]
    └── ...
```

### Sample README.md Generated

```markdown
# PRN232_PE_Fall2024

## Exam Statistics

- **Total Submissions**: 45
- **Valid Submissions**: 42
- **Exam Date**: 2024-01-15

## Valid Submissions

| Student ID | Student Name | Status |
|------------|--------------|--------|
| SE123456 | Nguyen Van A | ✓ Valid |
| SE123457 | Tran Thi B | ✓ Valid |
...
```

## Benefits Over Google Drive

### For Code Review:
- 🔍 **Better code navigation** - GitHub's syntax highlighting and file browser
- 📝 **Inline commenting** - Can leave comments on specific lines of code
- 🔄 **Version control** - Track any changes or re-submissions
- 🌐 **Public access** - Easy to share with other reviewers
- 📊 **Statistics** - See file changes, commit history

### For Organization:
- 📁 **One repo per exam** - Clean separation
- 🏷️ **Tagging support** - Can tag specific versions
- 🔗 **Direct links** - Each student has a permanent URL
- 📱 **Mobile friendly** - Review code on phone/tablet

### For Students:
- 👁️ **Transparency** - Can see their submitted code
- 📚 **Learning** - Can reference their own past submissions
- 🔧 **GitHub profile** - Adds to their repository count (if credited)

## Troubleshooting

### "GitHub CLI not installed"
- Install from https://cli.github.com/
- Restart the application after installation

### "Not authenticated"
- Run: `gh auth login` in terminal
- Click the authentication button in the error dialog

### "Failed to create repository"
- Check your internet connection
- Verify GitHub account has permission to create repos
- Check if repository name already exists (app auto-sanitizes names)
- Run `gh auth status` to verify login

### "Repository name invalid"
- App automatically sanitizes names (alphanumeric, dash, underscore only)
- Max 100 characters
- If exam name starts with special chars, "Exam-" prefix is added

### Permission Issues
- Ensure GitHub account isn't restricted
- Check organization policies if using organization account
- Verify API rate limits haven't been exceeded

## Command Reference

### Check Installation
```powershell
# Check gh CLI version
gh --version

# Check authentication status
gh auth status

# List your repositories
gh repo list
```

### Manual Operations
```powershell
# Create a repo manually
gh repo create my-repo --public

# Clone a repo
gh repo clone username/repo-name

# View repo in browser
gh repo view --web
```

## Security Notes

- Repositories are created as **PUBLIC** by default
- ⚠️ Do not upload sensitive data (API keys, passwords, etc.)
- Students' code will be publicly visible
- Consider using private repos for sensitive exams (requires GitHub subscription)

## Customization

To change repository visibility to private, edit `GitHubService.cs`:

```csharp
// Change from:
$"gh repo create {repoName} --public --source=. --remote=origin --push"

// To:
$"gh repo create {repoName} --private --source=. --remote=origin --push"
```

## FAQ

**Q: Can I delete the temporary files?**  
A: Yes, the app automatically cleans up temp folders after upload.

**Q: What if a student name has special characters?**  
A: The app sanitizes all names to be GitHub-compatible.

**Q: Can I upload the same exam twice?**  
A: Each upload creates a new repo. If the name exists, GitHub CLI will prompt for a different name.

**Q: How big can the upload be?**  
A: GitHub recommends repos under 1GB. The app only uploads source code (no binaries), so typically well under this limit.

**Q: Can I use GitHub organization instead of personal account?**  
A: Yes, configure in GitHub CLI with `gh auth login` and select your organization.

## Support

For GitHub CLI issues: https://github.com/cli/cli/issues  
For app issues: Contact the development team
