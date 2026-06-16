using Microsoft.AspNetCore.Http;

namespace MockZStore.BuildingBlocks.Abstractions.FileStorage
{
    public interface IImageStorageService
    {
        Task<FileStorageInfo> UploadFileAsync(Stream fileStream, string path, string fileName = "", CancellationToken cancellationToken = default);

        Task<FileStorageInfo> UploadFileAsync(IFormFile file, string path, string fileName = "", CancellationToken cancellationToken = default);


        Task<FileStorageInfo> UpdateFileAsync(string pathWithName, Stream fileStream, CancellationToken cancellationToken = default);

        Task<FileStorageInfo> DeleteFileAsync(string pathWithName, CancellationToken cancellationToken = default);


        Task<Stream> GetFileInfoAsync(string pathWithName, CancellationToken cancellationToken = default);

    }
}
