using System;
using FluentResults;

namespace FloraDex.Web.Application.Interfaces;

public interface IImageRepository
{
    public Task<Result<string>> SaveImageToBlob(IFormFile formFile);
}
