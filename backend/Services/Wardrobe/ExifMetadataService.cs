using DressMe.Models.DTOs;
using DressMe.Services.Interfaces;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

namespace DressMe.Services.Wardrobe;

public class ExifMetadataService : IExifService
{
    public ExifMetadataDto ExtractMetadata(Stream imageStream)
    {
        var result = new ExifMetadataDto();

        try
        {
            if (imageStream.CanSeek)
                imageStream.Position = 0;

            var directories = ImageMetadataReader.ReadMetadata(imageStream);

            var subIfd = directories.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            if (subIfd != null && subIfd.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out var dateTaken))
            {
                result.DateTaken = DateTime.SpecifyKind(dateTaken, DateTimeKind.Utc);
            }

            var gps = directories.OfType<GpsDirectory>().FirstOrDefault();
            if (gps?.GetGeoLocation() is { IsZero: false } location)
            {
                result.Latitude = location.Latitude;
                result.Longitude = location.Longitude;
            }
        }
        catch
        {
            // Отсутствие или повреждение EXIF-заголовков не должно блокировать загрузку фото
        }
        finally
        {
            if (imageStream.CanSeek)
                imageStream.Position = 0;
        }

        return result;
    }
}