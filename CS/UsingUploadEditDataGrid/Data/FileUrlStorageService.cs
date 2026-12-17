using System.Collections.Concurrent;

namespace UsingUploadEditDataGrid.Data {
    public class FileUrlStorageService {
        private readonly ConcurrentDictionary<Guid, string> FileUrlStorage = new ConcurrentDictionary<Guid, string>();
        public void Add(Guid fileGuid, string fileUrl) {
            FileUrlStorage.TryAdd(fileGuid, fileUrl);
        }
        public string? Get(Guid fileGuid) {
            return FileUrlStorage.GetValueOrDefault(fileGuid);
        }
    }
}
