using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace LoginApp.Models;

[XmlInclude(typeof(Admin))]
public class User
{
    public string Username { get; set; } = "";
    public string HashedPassword { get; set; } = "";
    public string Role { get; set; } = "user";

    public User() { }

    public User(string username, string plainPassword)
    {
        Username = username;
        HashedPassword = HashPassword(plainPassword);
        Role = "user";
    }

    public bool VerifyPassword(string plainPassword)
        => HashedPassword == HashPassword(plainPassword);

    public void ChangePassword(string newPassword)
        => HashedPassword = HashPassword(newPassword);

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLower();
    }

    public override string ToString() => $"[{Role.ToUpper()}] {Username}";
}
