using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using ImageMagick;
using KanziSozluk.Application.Common.Helpers;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace KanziSozluk.Application.Common.Managers
{
    public class FileManager : IFileManager
    {
        private readonly AWS3UserImagesSetting _aws3UserImagesSetting;
        private readonly IAmazonS3 _awsS3UserImagesClient;

        private const string DefaultUserProfileImageUrl = "https://kanzi-user-images.s3.eu-north-1.amazonaws.com/default_user_profile.jpg";

        public FileManager(IOptions<AWS3UserImagesSetting> aws3UserImagesSetting)
        {
            _aws3UserImagesSetting = aws3UserImagesSetting.Value;

            _awsS3UserImagesClient = new AmazonS3Client(_aws3UserImagesSetting.AccessKey, _aws3UserImagesSetting.SecretKey, RegionEndpoint.GetBySystemName(_aws3UserImagesSetting.Region));
        }

        public async Task<string> TakeUploadActionAsync(IFormFile? file, FileRoot root)
        {
            string retVal = "-";

            if (root == FileRoot.UserProfile)
            {
                if (file == null)
                {
                    retVal = DefaultUserProfileImageUrl;
                }
                else
                {
                    var compressedImage = await CompressImageAsync(file);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    retVal = await UploadAsync(compressedImage, fileName, file.ContentType, root);
                }
            }

            return retVal;
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, FileRoot root)
        {
            string retVal = "-";

            if (root == FileRoot.UserProfile)
            {
                var fileTransferUtility = new TransferUtility(_awsS3UserImagesClient);

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = fileStream,
                    Key = fileName,
                    BucketName = _aws3UserImagesSetting.BucketName,
                    ContentType = contentType,
                    //CannedACL = S3CannedACL.PublicRead
                };

                await fileTransferUtility.UploadAsync(uploadRequest);

                retVal = $"https://{_aws3UserImagesSetting.BucketName}.s3.amazonaws.com/{fileName}";
            }
            

            return retVal;
        }

        public async Task<string> UpdateAsync(IFormFile? file, string defaultFileUrl, FileRoot root)
        {
            string retVal = "-";

            if (file == null)
            {
                retVal = defaultFileUrl;
            }
            else if (defaultFileUrl.SafeEquals(root == FileRoot.UserProfile ? DefaultUserProfileImageUrl : ""))
            {
                retVal = await TakeUploadActionAsync(file, root);
            }
            else
            {
                bool deleteFileResult = await DeleteAsync(defaultFileUrl, root);

                if (deleteFileResult)
                {
                    retVal = await TakeUploadActionAsync(file, root);
                }
                else
                {
                    retVal = defaultFileUrl;
                }
            }

            return retVal;
        }

        public async Task<bool> DeleteAsync(string? fileUrl, FileRoot root)
        {
            if (String.IsNullOrWhiteSpace(fileUrl))
                return true;

            bool retVal = false;

            string fileName = fileUrl.Split('/').Last();

            if (root == FileRoot.UserProfile)
            {
                var deleteRequest = new DeleteObjectRequest
                {
                    BucketName = _aws3UserImagesSetting.BucketName,
                    Key = fileName
                };

                var response = await _awsS3UserImagesClient.DeleteObjectAsync(deleteRequest);
                retVal =  response.HttpStatusCode == System.Net.HttpStatusCode.NoContent;
            }

            return retVal;
        }

        public async Task<MemoryStream> CompressImageAsync(IFormFile file, uint width = 800, uint height = 800, uint quality = 70)
        {
            using var imageStream = file.OpenReadStream();
            using var image = new MagickImage(imageStream);

            image.Resize(width, height);
            image.Quality = quality;

            var memoryStream = new MemoryStream();
            await Task.Run(() => image.Write(memoryStream));
            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}
