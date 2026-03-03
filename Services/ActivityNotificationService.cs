using Microsoft.EntityFrameworkCore;
using WebApp_Meow_MeetNewFriends.Data;
public class ActivityNotificationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ActivityNotificationService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckActivitiesAsync();
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task CheckActivitiesAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var daybefore = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

        var activities = await db.Activities
                        .Include(a => a.Creator)
                        .Where(p => p.Status == "Closed")
                        .Where(p => p.CloseDate <= daybefore)
                        .ToListAsync();

        foreach (var activity in activities)
        {
            var exists = await db.Notifications
                .AnyAsync(n => n.ActivityId == activity.Id);

            if (exists) continue;


            if (activity.CloseDate == daybefore)
            {
                await db.Notifications.AddAsync(new Notification
                {
                    Content = $"{activity.Name} sign-up is closed, Don't forget to Approve participants!",
                    ActivityId = activity.Id,
                    Activity = activity,
                    ApplicationUserId = activity.CreatorId,
                    StatusRead = false,
                    Timestamp = DateTime.UtcNow
                });
            }

            else if (activity.CloseDate < daybefore)
            {
                await db.Notifications.AddAsync(new Notification
                {
                    Content = $"{activity.Name} has been cancelled due to not being approved in time.",
                    ActivityId = activity.Id,
                    Activity = activity,
                    ApplicationUserId = activity.CreatorId,
                    StatusRead = false,
                    Timestamp = DateTime.UtcNow
                });
            }
        }
        await db.SaveChangesAsync();
    }

}