using System;
using FloraDex.Web.Application.Interfaces;
using FluentResults;

namespace FloraDex.Web.Infrastructure.Persistence;

public class ImageRepository : IImageRepository
{
    public async Task<Result<string>> SaveImageToBlob(IFormFile formFile)
    {
        string imageUrl = "default-plant.png";
        if (formFile is { Length: > 0 })
        {
            // Simple example: saving to a 'wwwroot/uploads' folder
            // In a real app, you'd likely use Azure Blob Storage or AWS S3
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(formFile.FileName)}";
            var filePath = Path.Combine("wwwroot/uploads", fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await formFile.CopyToAsync(stream);

            imageUrl = $"/uploads/{fileName}";
        }

        return Result.Ok(imageUrl);
    }
}
