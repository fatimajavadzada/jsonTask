using System.IO;
using System.Reflection.Emit;

namespace jsonTask.Models;

class User
{
    public string Id;
    public string Name;
    public string Username;
    public string Email;
    public Address Address;

    public User()
    {
        
    }
    public User(string name, string username, string email, Address address)
    {
        Id = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        Name = name;
        Username = username;
        Email = email;
        Address = address;
    }
}
