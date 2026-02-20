namespace WebApp_Meow_MeetNewFriends.Models

{
    public class ActivityCard
    {
        public string? Status { get; set; }
        public string? Name { get; set; } 
        public string? Creator { get; set; }
        public string? Category { get; set; }
        public DateTime Deadline { get; set; }
        public int CurrentSize { get; set; }
        public int MaxSize { get; set; }
        public DateTime ActivityDate { get; set; }
        public string? Location { get; set; }

        //เหลือรูป
        public static List<ActivityCard> activitydata()
        {

            return new List<ActivityCard>
            {
                new ActivityCard { Status = "Pending", Name = "Painting Workshop", Creator = "Username", Category = "Movie", Deadline = new DateTime(2026, 2, 10), CurrentSize = 0, MaxSize = 2, ActivityDate = new DateTime(2026, 2, 14), Location = "Siam" },
                new ActivityCard { Status = "Pending", Name = "Movie Night", Creator = "janjan", Category = "Movie", Deadline = new DateTime(2026, 3, 1), CurrentSize = 1, MaxSize = 5, ActivityDate = new DateTime(2026, 3, 5), Location = "Paragon" },
                new ActivityCard { Status = "Pending", Name = "Painting Workshop", Creator = "Username", Category = "Movie", Deadline = new DateTime(2026, 2, 10), CurrentSize = 0, MaxSize = 2, ActivityDate = new DateTime(2026, 2, 14), Location = "Siam" },
                new ActivityCard { Status = "Pending", Name = "Movie Night", Creator = "janjan", Category = "Movie", Deadline = new DateTime(2026, 3, 1), CurrentSize = 1, MaxSize = 5, ActivityDate = new DateTime(2026, 3, 5), Location = "Paragon" },
                new ActivityCard { Status = "Pending", Name = "Painting Workshop", Creator = "Username", Category = "Movie", Deadline = new DateTime(2026, 2, 10), CurrentSize = 0, MaxSize = 2, ActivityDate = new DateTime(2026, 2, 14), Location = "Siam" }
            };
        }
    }
    
}