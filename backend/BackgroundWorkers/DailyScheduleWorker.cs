using DressMe.Services.Interfaces;

namespace DressMe.BackgroundWorkers;

public class DailyScheduleWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<DailyScheduleWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessScheduledNotificationsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при выполнении фоновой рассылки уведомлений.");
            }

            //await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
        }
    }

    private async Task ProcessScheduledNotificationsAsync(CancellationToken ct)
    {
        var now = DateTime.Now;
        // Окно утренней рассылки: с 07:30 до 09:00
        if (now.Hour < 7 || (now.Hour == 7 && now.Minute < 30) || now.Hour >= 9)
            return;

        string todayStr = DateOnly.FromDateTime(now).ToString("yyyy-MM-dd");

        await using var scope = scopeFactory.CreateAsyncScope();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
        var outfitService = scope.ServiceProvider.GetRequiredService<IOutfitService>();
        var seasonService = scope.ServiceProvider.GetRequiredService<ISeasonService>();

        var users = await notificationService.GetAllSubscribersAsync(ct);

        foreach (var user in users)
        {
            if (user.LastNotifiedDate == todayStr)
                continue;

            // 1. Утренняя рекомендация образа
            if (user.MorningNotificationsEnabled)
            {
                var outfit = await outfitService.GetTodayOutfitAsync(user.UserId, user.Latitude, user.Longitude, ct);
                string itemsText = outfit.Items.Count > 0
                    ? string.Join(", ", outfit.Items.Select(i => i.Type))
                    : "Откройте приложение, чтобы подобрать вещи на сегодня";

                await notificationService.SendPushAsync(
                    user,
                    type: "MorningOutfit",
                    title: $"Образ на сегодня ({outfit.TargetTemperature:+0;-0;0}°C, {outfit.WeatherCondition})",
                    body: itemsText,
                    ct: ct);
            }

            // 2. Уведомление при обнаружении смены сезона
            if (user.SeasonAlertsEnabled)
            {
                var report = await seasonService.GetSeasonalReportAsync(user.UserId, user.Latitude, user.Longitude, ct);
                if (report.IsSeasonChangeApproaching)
                {
                    await notificationService.SendPushAsync(
                        user,
                        type: "SeasonChange",
                        title: "Приближается смена сезона",
                        body: report.TransitionSummary,
                        ct: ct);
                }
            }

            // 3. Еженедельное напоминание о календаре образов (по воскресеньям)
            if (user.WeeklyRemindersEnabled && now.DayOfWeek == DayOfWeek.Sunday)
            {
                await notificationService.SendPushAsync(
                    user,
                    type: "WeeklyCalendar",
                    title: "План образов на неделю готов",
                    body: "Проверьте прогноз и подготовьте одежду на предстоящую рабочую неделю.",
                    ct: ct);
            }

            await notificationService.MarkUserNotifiedTodayAsync(user.UserId, todayStr, ct);
        }
    }
}