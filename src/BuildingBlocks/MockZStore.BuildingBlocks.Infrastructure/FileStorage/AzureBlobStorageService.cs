using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using MockZStore.BuildingBlocks.Abstractions.FileStorage;

namespace MockZStore.BuildingBlocks.Infrastructure.FileStorage
{
    public class AzureBlobStorageService : IImageStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;

        public AzureBlobStorageService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient ?? throw new ArgumentNullException(nameof(blobServiceClient));
        }
        public async Task<FileStorageInfo> UploadFileAsync(Stream fileStream, string path, string fileName = "", CancellationToken cancellationToken = default)
        {
            if (fileStream is null) 
            {
                throw new ArgumentNullException(nameof(fileStream));
            }

            if (string.IsNullOrWhiteSpace(path)) 
            {
                throw new ArgumentException("Path must not be empty. Expected container name or container/path.", nameof(path));
            } 

            var (containerName, blobDirectory) = ParsePath(path);

            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            var finalFileName = string.IsNullOrWhiteSpace(fileName) ? Guid.NewGuid().ToString() : fileName;
            var blobName = string.IsNullOrEmpty(blobDirectory) ? finalFileName : string.Concat(blobDirectory.TrimEnd('/'), "/", finalFileName);

            var blobClient = containerClient.GetBlobClient(blobName);
            // upload (overwrite if exists)
            await blobClient.UploadAsync(fileStream, overwrite: true, cancellationToken).ConfigureAwait(false);

            return new FileStorageInfo
            {
                ObjectId = blobClient.Name,
                FileName = Path.GetFileName(blobClient.Name),
                Path = blobClient.Uri.ToString(),
                FileExtension = Path.GetExtension(blobClient.Name)
            };
        }

        public async Task<FileStorageInfo> UploadFileAsync(IFormFile file, string path, string fileName = "", CancellationToken cancellationToken = default)
        {
            if (file is null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (file.Length == 0)
            {
                throw new ArgumentException("File is empty.", nameof(file));
            }


            var extractedFileName = !string.IsNullOrWhiteSpace(fileName) ? fileName : Path.GetFileName(file.FileName);

            var (containerName, blobDirectory) = ParsePath(path);

            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            var finalFileName = string.IsNullOrWhiteSpace(extractedFileName) ? Guid.NewGuid().ToString() : extractedFileName;
            var blobName = string.IsNullOrEmpty(blobDirectory) ? finalFileName : string.Concat(blobDirectory.TrimEnd('/'), "/", finalFileName);

            var blobClient = containerClient.GetBlobClient(blobName);

            await using var memory = new MemoryStream();

            await file.CopyToAsync(memory, cancellationToken);

            memory.Position = 0;

            // upload (overwrite if exists)
            await blobClient.UploadAsync(memory, overwrite: true, cancellationToken).ConfigureAwait(false);

            return new FileStorageInfo
            {
                ObjectId = blobClient.Name,
                FileName = Path.GetFileName(blobClient.Name),
                Path = blobClient.Uri.ToString(),
                FileExtension = Path.GetExtension(blobClient.Name)
            };
        }

        public async Task<FileStorageInfo> UpdateFileAsync(string pathWithName, Stream fileStream, CancellationToken cancellationToken = default)
        {
            if (fileStream is null) 
            {
                throw new ArgumentNullException(nameof(fileStream));
            } 

            if (string.IsNullOrWhiteSpace(pathWithName))
            {
                throw new ArgumentException("pathWithName must not be empty. Expected container/blobPath", nameof(pathWithName));
            }

            var (containerName, blobName) = ParsePath(pathWithName, isFullPath: true);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.UploadAsync(fileStream, overwrite: true, cancellationToken).ConfigureAwait(false);

            return new FileStorageInfo
            {
                ObjectId = blobClient.Name,
                FileName = Path.GetFileName(blobClient.Name),
                Path = blobClient.Uri.ToString(),
                FileExtension = Path.GetExtension(blobClient.Name)
            };
        }

        public async Task<FileStorageInfo> DeleteFileAsync(string pathWithName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(pathWithName))
            {
                throw new ArgumentException("pathWithName must not be empty. Expected container/blobPath", nameof(pathWithName));
            }

            var (containerName, blobName) = ParsePath(pathWithName, isFullPath: true);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var deleted = await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            return new FileStorageInfo
            {
                ObjectId = blobClient.Name,
                FileName = Path.GetFileName(blobClient.Name),
                Path = blobClient.Uri.ToString(),
                FileExtension = Path.GetExtension(blobClient.Name)
            };
        }

        public async Task<Stream> GetFileInfoAsync(string pathWithName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(pathWithName)) 
            {
                throw new ArgumentException("pathWithName must not be empty. Expected container/blobPath", nameof(pathWithName));
            } 

            var (containerName, blobName) = ParsePath(pathWithName, isFullPath: true);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var download = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            return download.Value.Content;
        }


        private static (string container, string blobPath) ParsePath(string path, bool isFullPath = false)
        {
            var trimmed = path.Trim();
            var parts = trimmed.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0) 
            {
                return (string.Empty, string.Empty);
            } 

            var container = parts[0];

            if (parts.Length == 1)
            {
                return (container, string.Empty);
            }

            var blobPath = string.Join("/", parts, 1, parts.Length - 1);

            return (container, blobPath);
        }

        
    }
}
