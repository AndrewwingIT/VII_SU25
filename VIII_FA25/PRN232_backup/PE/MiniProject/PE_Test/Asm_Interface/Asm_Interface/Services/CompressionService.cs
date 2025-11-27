using SharpCompress.Archives;
using SharpCompress.Common;
using SharpCompress.Writers;
using System.IO;
using System.Linq;

namespace Asm_Interface.Services
{
    public class CompressionService
    {
        public string CompressFolder(string folderPath, string outputZipPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
            }

            // Delete existing zip if exists
            if (File.Exists(outputZipPath))
            {
                File.Delete(outputZipPath);
            }

            // Create zip archive
            using (var archive = SharpCompress.Archives.Zip.ZipArchive.Create())
            {
                var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
                
                foreach (var file in files)
                {
                    var relativePath = Path.GetRelativePath(folderPath, file);
                    archive.AddEntry(relativePath, file);
                }

                using (var stream = File.OpenWrite(outputZipPath))
                {
                    archive.SaveTo(stream, new WriterOptions(CompressionType.Deflate)
                    {
                        LeaveStreamOpen = false
                    });
                }
            }

            return outputZipPath;
        }

        public string ExtractRarFile(string rarFilePath, string extractToPath)
        {
            if (!File.Exists(rarFilePath))
            {
                throw new FileNotFoundException($"RAR file not found: {rarFilePath}");
            }

            if (!Directory.Exists(extractToPath))
            {
                Directory.CreateDirectory(extractToPath);
            }

            using (var archive = ArchiveFactory.Open(rarFilePath))
            {
                foreach (var entry in archive.Entries.Where(e => !e.IsDirectory))
                {
                    entry.WriteToDirectory(extractToPath, new ExtractionOptions
                    {
                        ExtractFullPath = true,
                        Overwrite = true
                    });
                }
            }

            return extractToPath;
        }

        public string ExtractArchiveFast(string archivePath, string extractToPath)
        {
            if (!File.Exists(archivePath))
                throw new FileNotFoundException($"Archive not found: {archivePath}");

            if (!Directory.Exists(extractToPath))
                Directory.CreateDirectory(extractToPath);

            using (var archive = ArchiveFactory.Open(archivePath))
            {
                foreach (var entry in archive.Entries.Where(e => !e.IsDirectory))
                {
                    entry.WriteToDirectory(extractToPath, new ExtractionOptions
                    {
                        ExtractFullPath = true,
                        Overwrite = true
                    });
                }
            }

            return extractToPath;
        }
    }
}
