// Creates a private S3 bucket with public access blocked.
// Uploads jasmin.jpg to it, then generates a 30-minute pre-signed URL.
// The image is only accessible via the pre-signed URL — not publicly.

using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

var bucketName = "avdelhak-private-bucket-jasmin";
var region = RegionEndpoint.EUWest1;
var s3Client = new AmazonS3Client(region);

// 1. Create bucket
try
{
    await s3Client.PutBucketAsync(new PutBucketRequest
    {
        BucketName = bucketName,
        UseClientRegion = true
    });
    Console.WriteLine($"Bucket created: {bucketName}");
}
catch (AmazonS3Exception e) when (e.ErrorCode == "BucketAlreadyOwnedByYou")
{
    Console.WriteLine("Bucket already exists, continuing...");
}

// 2. Block all public access (private bucket)
await s3Client.PutPublicAccessBlockAsync(new PutPublicAccessBlockRequest
{
    BucketName = bucketName,
    PublicAccessBlockConfiguration = new PublicAccessBlockConfiguration
    {
        BlockPublicAcls = true,
        IgnorePublicAcls = true,
        BlockPublicPolicy = true,
        RestrictPublicBuckets = true
    }
});
Console.WriteLine("Public access blocked — bucket is private");

// 3. Upload jasmin.jpg
await s3Client.PutObjectAsync(new PutObjectRequest
{
    BucketName = bucketName,
    Key = "jasmin.jpg",
    FilePath = "jasmin.jpg",
    ContentType = "image/jpeg"
});
Console.WriteLine("jasmin.jpg uploaded");

// 4. Generate pre-signed URL (valid for 30 minutes)
var presignedUrl = s3Client.GetPreSignedURL(new GetPreSignedUrlRequest
{
    BucketName = bucketName,
    Key = "jasmin.jpg",
    Expires = DateTime.UtcNow.AddMinutes(30)
});

Console.WriteLine("\nPre-signed URL (valid 30 minutes):");
Console.WriteLine(presignedUrl);
Console.WriteLine("\nAfter 30 minutes this URL will return 403 Access Denied.");