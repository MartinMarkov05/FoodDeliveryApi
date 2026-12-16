using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;

public class ImageStorageService
{
    private readonly IWebHostEnvironment _environment;

    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public ImageStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SaveDishImageAsync(IFormFile imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
        {
            throw new ArgumentException("Please select an image.");
        }

        if (imageFile.Length > MaxFileSize)
        {
            throw new ArgumentException(
                "The image must not exceed 5 MB.");
        }

        var extension = Path.GetExtension(imageFile.FileName)
            .ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException(
                "Only JPG, PNG and WEBP images are allowed.");
        }

        using var stream = imageFile.OpenReadStream();

        try
        {
            var format = await Image.DetectFormatAsync(stream);

            if (format.Name != "JPEG" &&
                format.Name != "PNG" &&
                format.Name != "WEBP")
            {
                throw new ArgumentException(
                    "Unsupported image format.");
            }

            stream.Position = 0;

            var imageInfo = await Image.IdentifyAsync(stream);

            if ((long)imageInfo.Width * imageInfo.Height > 16000000)
            {
                throw new ArgumentException(
                    "The image resolution is too large.");
            }

            stream.Position = 0;

            using var image = await Image.LoadAsync(stream);

            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "dishes"
            );

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid():N}.jpg";

            var filePath = Path.Combine(
                uploadsFolder,
                fileName
            );

            await image.SaveAsJpegAsync(filePath);

            return $"/uploads/dishes/{fileName}";
        }
        catch (UnknownImageFormatException)
        {
            throw new ArgumentException(
                "The selected file is not a valid image.");
        }
        catch (InvalidImageContentException)
        {
            throw new ArgumentException(
                "The selected image is corrupted.");
        }
    }
}