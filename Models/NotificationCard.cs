namespace WebApp_Meow_MeetNewFriends.Models

{
    public class NotificationCard
    {
        public string? Status { get; set; }
        public string? Title { get; set; }
        public string? Creator { get; set; }


        public static List<NotificationCard> Notificationdata()
        {
            
            return new List<NotificationCard>
            {
                new NotificationCard { Status = "Pending", Title = "Painting Workshop", Creator = "Username" },
                new NotificationCard { Status = "Pending", Title = "Movie Night", Creator = "JohnDoe"},
                new NotificationCard { Status = "Pending", Title = "Painting Workshop", Creator = "Username" },
                new NotificationCard { Status = "Pending", Title = "Movie Night", Creator = "JohnDoe"}
            };
        }
    }
    
}