

using Amazon.S3;
using Amazon.S3.Model;

namespace ToursApiWeb.Servicios
{
    public class S3Service : IS3Service
    {
        private readonly IAmazonS3 _s3;
        private readonly string bucket;

        public S3Service(IAmazonS3 s3, IConfiguration config)
        {
            _s3 = s3;
            bucket = config["AWS:Bucket"]!;
        }

        public string GeneratePresignedUrl(string key, int expiresMinutes = 30)
        {
            var request = new GetPreSignedUrlRequest
            {
                BucketName = bucket,
                Key = key,
                Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
                Verb = HttpVerb.GET
            };

            return _s3.GetPreSignedURL(request);
        }
    }
}
