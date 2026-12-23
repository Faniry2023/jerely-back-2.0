using Amazon.S3;
using Amazon.S3.Model;

namespace Jerely_api.Services
{
    public class R2StorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _imageBucket;
        private readonly string _publicImageUrl;

        public R2StorageService(IConfiguration config)
        {
            var section = config.GetSection("R2Storage");
            _imageBucket = section["ImageBucket"]!;
            _publicImageUrl = section["PublicImageUrl"]!;

            var s3Config = new AmazonS3Config
            {
                ServiceURL = section["Endpoint"],
                ForcePathStyle = true,
                AuthenticationRegion = "auto",
                RequestChecksumCalculation = Amazon.Runtime.RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = Amazon.Runtime.ResponseChecksumValidation.WHEN_REQUIRED
            };

            _s3Client = new AmazonS3Client(
                section["AccessKey"],
                section["SecretKey"],
                s3Config);
        }


        // ----------------Utiliser pour inserer User et retourne le lien -------------------
        public async Task<string> UploadImageAsync(IFormFile file,string name)
        {
            var fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var key = name switch
            {
                "pl_logo" => $"image/plateforme/logo/{fileName}",
                "pl_ico" => $"image/plateforme/icone/{fileName}",
                "prod" => $"image/product/{fileName}",
                "user" => $"image/user/{fileName}",
                _=> $"image/error/{fileName}",
            };
            //var key = $"image/user/{fileName}";

            using var stream = file.OpenReadStream();
            await _s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _imageBucket,
                Key = key,
                InputStream = stream,
                ContentType = file.ContentType,
                DisablePayloadSigning = true,
                DisableDefaultChecksumValidation = true,
                UseChunkEncoding = false
            });

            return key;
        }

        // ----------- Utiliser pour recuperer -------------------
        public string GetPublicImageUrl(string key) => $"{_publicImageUrl}/{key}";


        // ------------Utiliser pour supprimer -------------
        public Task<bool> DeleteImageAsync(string key) => DeleteFileAsync(_imageBucket, key);

        // ---------- Commun ----------

        private async Task<bool> DeleteFileAsync(string bucketName, string key)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            await _s3Client.DeleteObjectAsync(new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = key
            });

            return true;
        }
    }
}
