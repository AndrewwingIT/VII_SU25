using Asm_Interface.Contracts.DTOs;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Asm_Interface.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiClient(string baseUrl = "https://localhost:7001")
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
        }

        // Submission APIs
        public async Task<ScanSubmissionsResponse> ScanSubmissionsAsync(ScanSubmissionsRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/submissions/scan", request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ScanSubmissionsResponse>() 
                    ?? new ScanSubmissionsResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new ScanSubmissionsResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        // Banned Words APIs
        public async Task<LoadBannedWordsResponse> LoadBannedWordsAsync(LoadBannedWordsRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/bannedwords/load", request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<LoadBannedWordsResponse>() 
                    ?? new LoadBannedWordsResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new LoadBannedWordsResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        public async Task<bool> CreateSampleTxtAsync(string filePath)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/bannedwords/create-sample-txt", filePath);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CreateSampleExcelAsync(string filePath)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/bannedwords/create-sample-excel", filePath);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CreateSampleDocxAsync(string filePath)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/bannedwords/create-sample-docx", filePath);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Excel APIs
        public async Task<ExportExcelResponse> ExportToExcelAsync(ExportExcelRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/excel/export", request);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new ExportExcelResponse 
                    { 
                        Success = false, 
                        Message = $"API Error ({response.StatusCode}): {errorContent}" 
                    };
                }
                
                return await response.Content.ReadFromJsonAsync<ExportExcelResponse>() 
                    ?? new ExportExcelResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new ExportExcelResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        // Google Drive APIs
        public async Task<GoogleDriveInitResponse> InitializeGoogleDriveAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync("/api/googledrive/initialize", null);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<GoogleDriveInitResponse>() 
                    ?? new GoogleDriveInitResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new GoogleDriveInitResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        public async Task<GoogleDriveUploadResponse> UploadToGoogleDriveAsync(GoogleDriveUploadRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/googledrive/upload", request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<GoogleDriveUploadResponse>() 
                    ?? new GoogleDriveUploadResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new GoogleDriveUploadResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        // Update Excel Comments API
        public async Task<UpdateExcelCommentsResponse> UpdateExcelCommentsAsync(UpdateExcelCommentsRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/excel/update-comments", request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<UpdateExcelCommentsResponse>() 
                    ?? new UpdateExcelCommentsResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new UpdateExcelCommentsResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }

        // Package and Upload API
        public async Task<PackageAndUploadResponse> PackageAndUploadAsync(PackageAndUploadRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/package/upload", request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PackageAndUploadResponse>() 
                    ?? new PackageAndUploadResponse { Success = false, Message = "No response" };
            }
            catch (Exception ex)
            {
                return new PackageAndUploadResponse 
                { 
                    Success = false, 
                    Message = $"API Error: {ex.Message}" 
                };
            }
        }
    }
}
