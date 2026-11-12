using DressMe.Models.DTOs;

namespace DressMe.Services.Interfaces;

public interface IExifService
{
    ExifMetadataDto ExtractMetadata(Stream imageStream);
}