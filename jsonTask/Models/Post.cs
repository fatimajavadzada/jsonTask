namespace jsonTask.Models;

class Post
{
    public string UserId;
    public string Id;
    public string Title;
    public string Body;

    public Post()
    {
        
    }
    public Post(string userId, string title, string body)
    {
        UserId = userId;
        Id = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        Title = title;
        Body = body;
    }
}
