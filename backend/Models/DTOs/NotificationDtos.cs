namespace DressMe.Models.DTOs;

public class RegisterDeviceRequest
{
    public string FcmToken { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class UpdateNotificationSettingsRequest
{
    public bool MorningNotificationsEnabled { get; set; } = true;
    public bool SeasonAlertsEnabled { get; set; } = true;
    public bool WeeklyRemindersEnabled { get; set; } = true;
}