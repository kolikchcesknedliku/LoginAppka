namespace LoginApp.Models;

public class Admin : User
{
    public Admin() { Role = "admin"; }

    public Admin(string username, string plainPassword) : base(username, plainPassword)
    {
        Role = "admin";
    }

    /// <summary>Přenastaví heslo jinému uživateli.</summary>
    public void ResetPassword(User user, string newPassword)
        => user.ChangePassword(newPassword);
}
