# ?? Quick Start Guide

## Kh?i ??ng nhanh trong 5 phút!

### B??c 1: Build và ch?y (30 giây)
```bash
cd Asm_Interface
dotnet build
dotnet run
```
Ho?c nh?n F5 trong Visual Studio.

### B??c 2: Test ngay v?i d? li?u m?u (4 phút)

#### A. T?o file test nhanh

1. **T?o folder** `TestSubmissions`

2. **T?o 3 file:**

**File 1:** `SE111111_StudentA.cs`
```csharp
using System;
class Program {
    static void Main() {
        Console.WriteLine("Hello A");
    }
}
```

**File 2:** `SE222222_StudentB.cs` (gi?ng File 1 - ?? test duplicate)
```csharp
using System;
class Program {
    static void Main() {
        Console.WriteLine("Hello A");
    }
}
```

**File 3:** `SE333333_StudentC.cs` (có t? c?m)
```csharp
// Code from chatgpt
using System;
class Program {
    static void Main() {
        Console.WriteLine("Hello C");
    }
}
```

3. **Nén folder thành** `TestSubmissions.zip`

#### B. Test trong app (2 phút)

1. **M? app** ? Th?y 3 tabs

2. **Tab "T? c?m":**
   - Th?y s?n: chatgpt, copy, stackoverflow, cheat
   - OK, không c?n làm gì

3. **Tab "Giáo viên":**
   - Th?y 5 giáo viên s?n
   - Ch?n 1-2 giáo viên
   - Click "? Phân công"

4. **Tab "Quét bài n?p":**
   - Click "?? Ch?n file RAR/ZIP"
   - Ch?n `TestSubmissions.zip`
   - Click "?? Quét bài n?p"
   - **??i vài giây...**

5. **Xem k?t qu?:**
   ```
   T?ng: 3 bài
   H?p l?: 1 (StudentA)
   Trùng: 1 (StudentB - trùng v?i SE111111)
   Có t? c?m: 1 (StudentC - ch?a "chatgpt")
   ```

6. **Xu?t Excel:**
   - Click "?? Xu?t Excel"
   - Ch?n n?i l?u
   - File Excel t? ??ng m?
   - Xem 5 sheets: All, Valid, Duplicates, Violations, Summary

7. **Test xong!** ??

## Các tính n?ng chính

### 1?? Quét t? ??ng
- Ch?n file ZIP/RAR ? Quét ? Xem k?t qu?
- T? ??ng phát hi?n: Trùng l?p, T? c?m, Vi ph?m

### 2?? Excel ??p
- Nhi?u sheets phân lo?i
- Màu s?c, ??nh d?ng chuyên nghi?p
- Th?ng kê ??y ??

### 3?? Upload Drive (optional)
- C?n setup credentials.json (xem GOOGLE_DRIVE_SETUP.md)
- T? ??ng nén bài h?p l?
- Upload và có link ngay

## Tips & Tricks

### ?? Shortcuts
- **Enter** trong ô "T? c?m" ? Thêm nhanh
- **Double click** bài n?p ? Xem chi ti?t (future)

### ?? Màu s?c
- ?? Xanh = H?p l?
- ?? Cam = Trùng l?p  
- ?? ?? = Vi ph?m
- ?? Cam ??m = Có t? c?m

### ?? Dashboard (Header)
Luôn hi?n th? th?ng kê realtime:
- T?ng s? bài
- S? bài h?p l?
- S? bài trùng
- S? bài vi ph?m

### ?? Progress Bar
Theo dõi ti?n trình:
- Gi?i nén: 0-30%
- Quét: 30-100%
- Upload: 60-100%

## Workflow th?c t?

```
1. Chu?n b?
   ?? Ki?m tra danh sách t? c?m
   ?? ?ánh d?u giáo viên phân công

2. Nh?n bài n?p
   ?? File ZIP/RAR t? sinh viên

3. X? lý
   ?? Ch?n file ? Quét
   ?? Ch? k?t qu?

4. Review
   ?? Xem s? li?u th?ng kê
   ?? Ki?m tra các bài vi ph?m

5. Export
   ?? Xu?t Excel (b?t bu?c)
   ?? Upload Drive (optional)

6. Hoàn t?t
   ?? Có file Excel chi ti?t
   ?? Có file ZIP bài h?p l? (n?u upload)
   ?? Có link Drive (n?u upload)
```

## X? lý l?i th??ng g?p

### ? "File không m? ???c"
? ?óng file Excel n?u ?ang m?

### ? "Không gi?i nén ???c"
? Ki?m tra file ZIP/RAR có b? h?ng không

### ? "Google Drive l?i"
? B? qua, ch? dùng Excel (ho?c setup credentials)

### ? "Không tìm th?y bài nào"
? Ki?m tra ??nh d?ng file (.cs, .java, .txt, etc.)

## Demo cho gi?ng viên

Chu?n b? demo trong 1 phút:

1. M? app
2. Show tab "Giáo viên" - có s?n danh sách
3. Show tab "T? c?m" - có s?n t? c?m
4. Tab "Quét bài n?p":
   - Ch?n file test
   - Quét
   - Xem k?t qu? v?i màu s?c
   - Xu?t Excel
   - M? Excel cho xem
5. Done! ?

## Next Steps

Sau khi test xong:

1. ? Dùng v?i d? li?u th?t
2. ? Setup Google Drive (n?u c?n)
3. ? Tùy ch?nh danh sách t? c?m
4. ? Thêm/b?t giáo viên (edit code n?u c?n)

## Support

- ?? ??c README.md - H??ng d?n ??y ??
- ?? ??c FEATURES.md - Danh sách tính n?ng
- ?? ??c GOOGLE_DRIVE_SETUP.md - Setup Drive
- ?? ??c SAMPLE_DATA.md - D? li?u test

---

**Chúc b?n s? d?ng thành công!** ??
