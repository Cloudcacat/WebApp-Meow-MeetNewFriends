using Microsoft.EntityFrameworkCore;
using WebApp_Meow_MeetNewFriends.Data;
using WebApp_Meow_MeetNewFriends.Models;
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
            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }

    private async Task CheckActivitiesAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var activities = await db.Activities
            .Include(a => a.Creator)
            .Include(a=>a.Participants)
            .AsSplitQuery()
            .Where(p=>p.Participants.Any(b=>b.Status==null || b.Status=="Pending") && ((p.CloseDate == today.AddDays(-1) && p.Status != "Closed") || (p.CloseDate == today.AddDays(-2) && p.Status == "Closed") )) 
            .ToListAsync();

        Console.WriteLine($"[{DateTime.UtcNow}] CheckActivitiesAsync started");
        Console.WriteLine($"Activities found: {activities.Count}");
        foreach (var activity in activities)
        {
            if (activity.CloseDate == today.AddDays(-1))
            {
                
                bool exists = await db.Notifications.AnyAsync(n =>
                    n.ActivityId == activity.Id &&
                    n.Content.Contains("sign-up is closed"));

                if (!exists)
                {
                    Console.WriteLine($"Closing: {activity.Name}");
                    await db.Notifications.AddAsync(new Notification
                    {
                        Content = $"{activity.Name} sign-up is closed, Don't forget to Approve participants!",
                        ActivityId = activity.Id,
                        Activity = activity,
                        ApplicationUserId = activity.CreatorId,
                        StatusRead = false,
                        Timestamp = DateTime.UtcNow
                    });

                    activity.Status = "Closed"; 
                }
            }
            else if (activity.CloseDate == today.AddDays(-2))
            {
                bool exists = await db.Notifications.AnyAsync(n =>
                    n.ActivityId == activity.Id &&
                    n.Content.Contains("cancelled"));

                if (!exists)
                {
                    Console.WriteLine($"Cancelling: {activity.Name}");
                    await db.Notifications.AddAsync(new Notification
                    {
                        Content = $"{activity.Name} has been cancelled due to not being approved in time.",
                        ActivityId = activity.Id,
                        Activity = activity,
                        ApplicationUserId = activity.CreatorId,
                        StatusRead = false,
                        Timestamp = DateTime.UtcNow
                    });

                    activity.Status = "Closed"; 
                }
            }
        }

        await db.SaveChangesAsync();
    }

}