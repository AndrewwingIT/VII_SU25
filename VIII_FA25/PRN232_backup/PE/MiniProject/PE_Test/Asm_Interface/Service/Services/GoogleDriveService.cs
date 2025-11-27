using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Upload;
using System.IO;

namespace Service.Services
{
    public class GoogleDriveService
    {
        private DriveService? _driveService;
        private string _credentialPath = "credentials.json";

        public async Task<bool> InitializeAsync()
        {
            try
            {
                var currentDir = Directory.GetCurrentDirectory();
                var credPath = Path.Combine(currentDir, _credentialPath);
                var tokenPath = Path.Combine(currentDir, "token.json");

                if (!File.Exists(_credentialPath))
                {
                    return false;
                }

                UserCredential credential;
                using (var stream = new FileStream(_credentialPath, FileMode.Open, FileAccess.Read))
                {
                    string credentialFolder = "token.json";
                    credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        new[] { DriveService.Scope.Drive },
                        "user",
                        CancellationToken.None,
                        new Google.Apis.Util.Store.FileDataStore(credentialFolder, true));
                }

                _driveService = new DriveService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Submission Manager"
                });

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<string?> UploadFileAsync(string filePath, string fileName, IProgress<int>? progress = null)
        {
            if (_driveService == null)
            {
                throw new InvalidOperationException("Drive service not initialized. Call InitializeAsync first.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = fileName
            };

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                var request = _driveService.Files.Create(fileMetadata, stream, GetMimeType(filePath));
                request.Fields = "id, name, webViewLink";

                if (progress != null)
                {
                    request.ProgressChanged += (uploadProgress) =>
                    {
                        switch (uploadProgress.Status)
                        {
                            case UploadStatus.Uploading:
                                var percentComplete = (int)((uploadProgress.BytesSent * 100) / stream.Length);
                                progress.Report(percentComplete);
                                break;
                            case UploadStatus.Completed:
                                progress.Report(100);
                                break;
                            case UploadStatus.Failed:
                                progress.Report(-1);
                                break;
                        }
                    };
                }

                var uploadedFile = await request.UploadAsync();

                if (uploadedFile.Status == UploadStatus.Completed)
                {
                    var file = request.ResponseBody;
                    return file.WebViewLink ?? file.Id;
                }
            }

            return null;
        }

        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".xls" => "application/vnd.ms-excel",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };
        }

        public bool IsInitialized => _driveService != null;
    }
}
