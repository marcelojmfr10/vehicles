using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;
using Vehicles.API.Helpers.Interfaces;

namespace Vehicles.API.Helpers.Implementations
{
    public class BlobHelper : IBlobHelper
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobHelper(IConfiguration configuration)
        {
            string keys = configuration["Blob:ConnectionString"];
            _blobServiceClient = new BlobServiceClient(keys);
        }

        public async Task<Guid> UploadBlobAsync(byte[] file, string containerName)
        {
            using MemoryStream stream = new MemoryStream(file);
            return await UploadStreamAsync(stream, containerName);
        }

        public async Task<Guid> UploadBlobAsync(IFormFile file, string containerName)
        {
            using Stream stream = file.OpenReadStream();
            return await UploadStreamAsync(stream, containerName);
        }

        public async Task<Guid> UploadBlobAsync(string image, string containerName)
        {
            using Stream stream = File.OpenRead(image);
            return await UploadStreamAsync(stream, containerName);
        }

        public async Task DeleteBlobAsync(Guid id, string containerName)
        {
            BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);
            await container.DeleteBlobAsync($"{id}");
        }

        private async Task<Guid> UploadStreamAsync(Stream stream, string containerName)
        {
            Guid name = Guid.NewGuid();
            BlobContainerClient container = _blobServiceClient.GetBlobContainerClient(containerName);
            await container.UploadBlobAsync($"{name}", stream);
            return name;
        }
    }
}
