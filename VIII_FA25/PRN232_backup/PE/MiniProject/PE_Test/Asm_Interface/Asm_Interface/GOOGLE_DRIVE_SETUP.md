# H??ng d?n Setup Google Drive API

## B??c 1: T?o Google Cloud Project

1. Truy c?p https://console.cloud.google.com/
2. ??ng nh?p b?ng Google account
3. Click "Select a project" ? "NEW PROJECT"
4. Nh?p tên project: "Submission Manager"
5. Click "CREATE"

## B??c 2: Enable Google Drive API

1. T? menu bên trái, ch?n "APIs & Services" ? "Library"
2. Tìm ki?m "Google Drive API"
3. Click vào "Google Drive API"
4. Click "ENABLE"

## B??c 3: T?o OAuth 2.0 Credentials

1. T? menu bên trái, ch?n "APIs & Services" ? "Credentials"
2. Click "CREATE CREDENTIALS" ? "OAuth client ID"
3. N?u ch?a có OAuth consent screen:
   - Click "CONFIGURE CONSENT SCREEN"
   - Ch?n "External"
   - Nh?p thông tin:
     - App name: "Submission Manager"
     - User support email: [your email]
     - Developer contact: [your email]
   - Click "SAVE AND CONTINUE"
   - Scopes: Skip
   - Test users: Add your email
   - Click "SAVE AND CONTINUE"

4. Quay l?i "Credentials" ? "CREATE CREDENTIALS" ? "OAuth client ID"
5. Application type: "Desktop app"
6. Name: "Submission Manager Desktop"
7. Click "CREATE"

## B??c 4: Download Credentials

1. Sau khi t?o, s? hi?n popup v?i Client ID và Client Secret
2. Click "DOWNLOAD JSON"
3. ??i tên file thành `credentials.json`
4. Copy file vào th? m?c ch?a file .exe c?a ?ng d?ng

C?u trúc file credentials.json:
```json
{
  "installed": {
    "client_id": "xxx.apps.googleusercontent.com",
    "project_id": "xxx",
    "auth_uri": "https://accounts.google.com/o/oauth2/auth",
    "token_uri": "https://oauth2.googleapis.com/token",
    "client_secret": "xxx"
  }
}
```

## B??c 5: Ch?y ?ng d?ng

1. ??m b?o `credentials.json` n?m cùng folder v?i file .exe
2. Ch?y ?ng d?ng
3. Click "? Nén và Upload Drive"
4. L?n ??u s? m? trình duy?t:
   - Ch?n Google account
   - Click "Advanced" ? "Go to Submission Manager (unsafe)"
   - Click "Allow"
5. ?ng d?ng s? t?o file `token.json` ?? l?u authorization
6. L?n sau không c?n authorize l?i

## Troubleshooting

### "Error: redirect_uri_mismatch"
- ??m b?o ch?n ?úng "Desktop app" khi t?o credentials
- Không ph?i "Web application"

### "Access blocked: This app's request is invalid"
- Ki?m tra l?i OAuth consent screen
- Thêm email c?a b?n vào Test users

### File không upload
- Ki?m tra k?t n?i internet
- Xóa folder `token.json` và authorize l?i
- Ki?m tra dung l??ng Google Drive

### "File credentials.json not found"
- ??m b?o file n?m ?úng folder v?i .exe
- Ki?m tra tên file chính xác (không có d?u cách)

## L?u ý b?o m?t

- **KHÔNG** share file credentials.json
- **KHÔNG** commit credentials.json lên Git
- **KHÔNG** share token.json

Thêm vào .gitignore:
```
credentials.json
token.json
```

## Gi?i h?n Upload

- Google Drive free: 15 GB
- File size t?i ?a: 5 TB (m?i file)
- T?c ?? upload ph? thu?c vào k?t n?i internet

## Xem file ?ã upload

1. Truy c?p https://drive.google.com/
2. File s? n?m ? "My Drive"
3. Có th? share link ho?c download l?i

## Alternative: Không dùng Google Drive

N?u không mu?n setup Google Drive:
- Ch? dùng tính n?ng "?? Xu?t Excel"
- File ZIP s? ???c l?u local
- Có th? upload th? công lên Drive ho?c n?i khác
