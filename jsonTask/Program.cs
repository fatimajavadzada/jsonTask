using jsonTask.Models;
using Newtonsoft.Json;

namespace jsonTask;

internal class Program
{
    static void Main(string[] args)
    {
        DirectoryInfo directoryInfo = new DirectoryInfo(Directory.GetCurrentDirectory());

        string postsPath = $"{directoryInfo.Parent.Parent.Parent}/posts.json";
        string userspath = $"{directoryInfo.Parent.Parent.Parent}/users.json";
        //File.Create(postsPath);
        //File.Create(userspath);

        List<Post> posts = new List<Post>();

        using (StreamReader sr = new StreamReader(postsPath))
        {
            posts = JsonConvert.DeserializeObject<List<Post>>(sr.ReadToEnd());
        }

        Geo geo = new Geo("-31.3159", "41.1496");
        Address address = new Address("Nizami", "Apt 4.", "Baku", "3110", geo);
        User user = new User("Fatima", "Javadzade", "fatima@gmail.com", address);
        Post post = new Post(user.Id, "My Title 2", "My Body 2");

        posts.Add(post);

        using (StreamWriter sw = new StreamWriter(postsPath))
        {
            sw.Write(JsonConvert.SerializeObject(posts, Formatting.Indented));
        }

        using (StreamReader sr = new StreamReader(postsPath))
        {
            Post[] posts2 = JsonConvert.DeserializeObject<Post[]>(sr.ReadToEnd());
            foreach (var item in posts2)
            {
                Console.WriteLine($"{{\n  userId: {item.UserId},\n  id: {item.Id},\n  title: {item.Title},\n  body: {item.Body}\n}}");
                Console.WriteLine("------------------------------------------------------");
            }
        }
    }
}
