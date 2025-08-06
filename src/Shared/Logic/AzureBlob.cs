using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

using ckEditor2.Shared.Options;

using System.Text;

namespace ckEditor2.Shared.Logic
{
    public class AzureBlob
    {
        AppSettingsOptions options;
        BlobServiceClient blobServiceClient;
        BlobContainerClient containerClient;
        public AzureBlob(AppSettingsOptions options)
        {
            this.options = options;
            blobServiceClient = new BlobServiceClient(options.ConnectionString);
            containerClient = blobServiceClient.GetBlobContainerClient(options.ContainerNameUser);
        }
        public async Task<string> ReadBlob(string fileName)
        {
            var res = string.Empty;

            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            var isBlobExists = containerClient.GetBlobs().Any(z => z.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase));

            if (isBlobExists)
            {
                using var ms = new MemoryStream();
                await blobClient.DownloadToAsync(ms);
                ms.Position = 0;
                using StreamReader reader = new StreamReader(ms);
                res = reader.ReadToEnd();
            }

            return res;
        }

        public async Task<byte[]> ReadBlobBytes(string fileName)
        {
            var res = default(byte[]);

            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            var isBlobExists = containerClient.GetBlobs().Any(z => z.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase));

            if (isBlobExists)
            {
                using var ms = new MemoryStream();
                await blobClient.DownloadToAsync(ms);
                //ms.Position = 0;
                using StreamReader reader = new StreamReader(ms);

                reader.BaseStream.CopyTo(ms);
                res = ms.ToArray();
            }

            return res;
        }


        public async Task<Response<BlobContentInfo>> WriteBlob(
            string fileName,
            string val)
        {
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(val ?? string.Empty));
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            var res = await blobClient.UploadAsync(ms, overwrite: true);

            return res;
        }
    }
}
