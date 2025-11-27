# H? th?ng Qu?n lý Bài n?p - Submission Manager

## Mô t?
?ng d?ng WPF ?? qu?n lý, quét và x? lý bài n?p c?a sinh viên v?i các tính n?ng:
- Qu?n lý danh sách giáo viên phân công ch?m bài
- Qu?n lý t? c?m
- Quét và phát hi?n bài trùng l?p
- Phát hi?n vi ph?m (t? c?m)
- Xu?t báo cáo Excel
- Nén và upload lên Google Drive

## C?u trúc th? m?c

```
Asm_Interface/
??? Models/                  # Các class model
?   ??? Examiner.cs         # Model giáo viên
?   ??? BannedWord.cs       # Model t? c?m
?   ??? Submission.cs       # Model bài n?p
??? ViewModels/             # ViewModels theo MVVM
?   ??? BaseViewModel.cs    # Base class cho ViewModels
?   ??? ExaminerViewModel.cs
?   ??? BannedWordViewModel.cs
?   ??? MainViewModel.cs    # ViewModel chính
??? Services/               # Business logic services
?   ??? SubmissionScanService.cs      # Quét và phân tích bài n?p
?   ??? ExcelExportService.cs         # Xu?t Excel
?   ??? CompressionService.cs         # Nén/gi?i nén
?   ??? GoogleDriveService.cs         # Upload Google Drive
??? Commands/               # Command patterns
?   ??? RelayCommand.cs
??? MainWindow.xaml         # UI chính
```

## Cài ??t

### Yêu c?u
- .NET 8.0 SDK
- Visual Studio 2022 ho?c m?i h?n

### Packages ???c s? d?ng
- **EPPlus 7.0.0** - Xu?t Excel
- **Google.Apis.Drive.v3** - Upload Google Drive
- **SharpCompress** - Gi?i nén RAR/ZIP

## H??ng d?n s? d?ng

### 1. Qu?n lý Giáo viên
- Tab "?? Giáo viên phân công"
- H? th?ng có s?n 5 giáo viên m?u
- Ch?n giáo viên và click "? Phân công" ?? ?ánh d?u

### 2. Qu?n lý T? c?m
- Tab "?? T? c?m"
- Nh?p t? c?m vào ô text box
- Click "? Thêm t?" ho?c nh?n Enter
- Ch?n t? và click "?? Xóa" ?? xóa
- M?c ??nh có s?n: cheat, copy, stackoverflow, chatgpt

### 3. Quét bài n?p
- Tab "?? Quét bài n?p"

#### B??c 1: Ch?n file
- Click "?? Ch?n file RAR/ZIP"
- Ch?n file nén ch?a bài n?p c?a sinh viên

#### B??c 2: Quét
- Click "?? Quét bài n?p"
- H? th?ng s?:
  - Gi?i nén file
  - Quét t?t c? file code (.cs, .java, .cpp, .txt, etc.)
  - Phát hi?n bài trùng l?p (so sánh n?i dung)
  - Ki?m tra t? c?m
  - Hi?n th? k?t qu? trong b?ng

#### B??c 3: Xu?t Excel
- Click "?? Xu?t Excel"
- File Excel s? ch?a:
  - Sheet "All Submissions": T?t c? bài
  - Sheet "Valid": Bài h?p l?
  - Sheet "Duplicates": Bài trùng
  - Sheet "Violations": Bài vi ph?m
  - Sheet "Summary": Th?ng kê t?ng h?p

#### B??c 4: Upload lên Drive
- Click "? Nén và Upload Drive"
- Ch? các bài h?p l? ???c nén và upload
- L?n ??u s? d?ng c?n setup Google Drive API

### 4. ??c k?t qu?

#### Màu s?c tr?ng thái:
- **Xanh lá** = H?p l?
- **Cam** = Trùng l?p
- **??** = Vi ph?m
- **Cam ??m** = Có t? c?m

#### Th?ng kê hi?n th? ? Header:
- T?ng bài n?p
- S? bài h?p l? (màu xanh)
- S? bài trùng l?p (màu cam)
- S? bài vi ph?m (màu ??)

## C?u hình Google Drive (Tùy ch?n)

?? s? d?ng tính n?ng upload Google Drive:

1. Truy c?p [Google Cloud Console](https://console.cloud.google.com/)
2. T?o project m?i
3. Enable Google Drive API
4. T?o OAuth 2.0 credentials
5. Download file credentials.json
6. ??t file credentials.json vào th? m?c ch?a file .exe

L?n ??u ch?y s? m? browser ?? authorize.

## Format tên file bài n?p

?? h? th?ng nh?n di?n ?úng, tên file nên theo format:
```
<MaSV>_<TenSV>.<extension>
```

Ví d?:
- `SE123456_NguyenVanA.cs`
- `SE123456_NguyenVanA.java`
- `SE123456-NguyenVanA.txt`

## Thu?t toán phát hi?n trùng l?p

1. ??c n?i dung file
2. Chu?n hóa (xóa kho?ng tr?ng, chuy?n th??ng)
3. Tính SHA256 hash
4. So sánh hash ?? tìm bài gi?ng nhau

## Các file ???c h? tr?

- Source code: .cs, .java, .cpp, .c, .py, .js
- Web: .html, .css
- Document: .txt, .doc, .docx

## Troubleshooting

### L?i không gi?i nén ???c RAR
- ??m b?o file RAR/ZIP không b? h?ng
- Th? gi?i nén th? công tr??c

### L?i xu?t Excel
- ??m b?o file Excel không ?ang m?
- Ki?m tra quy?n ghi file

### L?i upload Google Drive
- Ki?m tra file credentials.json
- Xóa folder token.json và authorize l?i
- Ki?m tra k?t n?i internet

## Phát tri?n thêm

Có th? m? r?ng:
- Thêm API backend ?? l?u k?t qu?
- Tích h?p SignalR cho realtime updates
- Thêm tính n?ng ch?m ?i?m
- Export PDF reports
- Phát hi?n code plagiarism nâng cao

## License
Educational project - PRN232 Assignment
