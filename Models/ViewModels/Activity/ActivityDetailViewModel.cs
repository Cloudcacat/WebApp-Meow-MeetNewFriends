public class ActivityDetailViewModel
{
    public Activity Activity { get; set; } = null!;
    public List<CommentViewModel> TopComments { get; set; } = new();
    public int ExtraCommentCount { get; set; }
    public string? CurrentUserName { get; set; }
    public string? CurrentUserProfilePicture { get; set; }
}