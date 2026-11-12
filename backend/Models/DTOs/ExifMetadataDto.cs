namespace DressMe.Models.DTOs;

public class ExifMetadataDto
{
    public DateTime? DateTaken { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool HasMetadata => DateTaken.HasValue || (Latitude.HasValue && Longitude.HasValue);
}