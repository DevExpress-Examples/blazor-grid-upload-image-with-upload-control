using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using UsingUploadEditDataGrid.Data;

namespace UsingUploadEditDataGrid.Controllers {
    public class ChunkMetadata {
        public int Index { get; set; }
        public int TotalCount { get; set; }
        public int FileSize { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; }
        public string? FileGuid { get; set; }
    }
    [Route("api/[controller]")]
    public class UploadController : Controller {
        private readonly IWebHostEnvironment _hostingEnvironment;
        FileUrlStorageService _fileUrlStorageService;
        public static readonly IReadOnlySet<string> AllowedFileExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".gif", ".png" };
        public const int MaxFileSize = 10 * 1024 * 1024;
        public UploadController(IWebHostEnvironment hostingEnvironment, FileUrlStorageService fileUrlStorageService) {
            _hostingEnvironment = hostingEnvironment;
            _fileUrlStorageService = fileUrlStorageService;
        }

        [HttpPost]
        [Route("UploadFile")]
        public ActionResult UploadFile(IFormFile ImageUpload, string chunkMetadata) {
            var tempPath = Path.Combine(_hostingEnvironment.WebRootPath, "Images");
            // Removes temporary files
            RemoveTempFilesAfterDelay(tempPath, new TimeSpan(0, 5, 0));

            try {
                if (!string.IsNullOrEmpty(chunkMetadata)) {
                    var metaDataObject = JsonSerializer.Deserialize<ChunkMetadata>(chunkMetadata);
                    var extension = Path.GetExtension(metaDataObject.FileName);
                    if (string.IsNullOrEmpty(extension) || !AllowedFileExtensions.Contains(extension))
                        throw new InvalidOperationException("Unsupported file type.");

                    if(!Guid.TryParse(metaDataObject.FileGuid, out Guid parsedGuid))
                        throw new InvalidOperationException("Invalid chunkMetadata.FileGuid");

                    var tempFilePath = Path.Combine(tempPath, metaDataObject.FileGuid + ".tmp");
                    if (!Directory.Exists(tempPath))
                        Directory.CreateDirectory(tempPath);

                    AppendContentToFile(tempFilePath, ImageUpload);

                    if (metaDataObject.Index == (metaDataObject.TotalCount - 1)) {
                        var fileName = ProcessUploadedFile(tempFilePath, extension);
                        _fileUrlStorageService.Add(parsedGuid, @"Images\" + fileName);
                    }
                }
            }
            catch (Exception ex) {
                return BadRequest();
            }
            return Ok();
        }
        void RemoveTempFilesAfterDelay(string path, TimeSpan delay) {
            var dir = new DirectoryInfo(path);
            if (dir.Exists)
                foreach (var file in dir.GetFiles("*.tmp").Where(f => f.LastWriteTimeUtc.Add(delay) < DateTime.UtcNow))
                    file.Delete();
        }
        string ProcessUploadedFile(string tempFilePath, string extension) {
            var path = Path.Combine(_hostingEnvironment.WebRootPath, "Images");
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var imagePath = Path.Combine(path, fileName);

            System.IO.File.Copy(tempFilePath, imagePath);
            return fileName;
        }
        void AppendContentToFile(string path, IFormFile content) {
            using (var stream = new FileStream(path, FileMode.Append, FileAccess.Write)) {
                if (stream.Length + content.Length > MaxFileSize)
                    throw new InvalidOperationException("The file exceeds the maximum allowed size.");
                content.CopyTo(stream);
            }
        }
    }
}
