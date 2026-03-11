using System.Xml.Serialization;
using LoginApp.Models;

namespace LoginApp.Storage;

public static class XmlStorage
{
    private static readonly string FilePath = "users.xml";

    public static List<User> LoadUsers()
    {
        if (!File.Exists(FilePath))
        {
            // Výchozí admin účet při prvním spuštění
            var defaults = new List<User> { new Admin("admin", "admin123") };
            SaveUsers(defaults);
            return defaults;
        }

        var serializer = new XmlSerializer(typeof(List<User>));
        using var stream = File.OpenRead(FilePath);
        return (List<User>?)serializer.Deserialize(stream) ?? new List<User>();
    }

    public static void SaveUsers(List<User> users)
    {
        var serializer = new XmlSerializer(typeof(List<User>));
        using var stream = File.Create(FilePath);
        serializer.Serialize(stream, users);
    }

    public static User? FindUser(List<User> users, string username)
        => users.FirstOrDefault(u => u.Username == username);
}
