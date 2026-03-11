using LoginApp.Models;
using LoginApp.Storage;

namespace LoginApp.Forms;

public class MainForm : Form
{
    private readonly User _currentUser;
    private readonly List<User> _users;

    private Label _lblWelcome;
    private Button _btnChangePassword, _btnAdmin, _btnLogout;

    public MainForm(User user, List<User> users)
    {
        _currentUser = user;
        _users = users;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "Hlavní menu";
        Size = new Size(360, 280);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _lblWelcome = new Label
        {
            Text = $"Vítejte, {_currentUser.Username}!\nRole: {_currentUser.Role.ToUpper()}",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(30, 25),
            ForeColor = Color.SteelBlue
        };

        _btnChangePassword = new Button
        {
            Text = "Změnit heslo",
            Location = new Point(90, 90),
            Width = 170,
            Height = 38,
            BackColor = Color.SeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnChangePassword.Click += (_, _) =>
        {
            var form = new ChangePasswordForm(_currentUser, _users);
            form.ShowDialog(this);
        };

        _btnAdmin = new Button
        {
            Text = "Správa uživatelů",
            Location = new Point(90, 140),
            Width = 170,
            Height = 38,
            BackColor = Color.DarkOrange,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Visible = _currentUser is Admin   // Viditelné pouze pro admina
        };
        _btnAdmin.Click += (_, _) =>
        {
            var form = new AdminForm((Admin)_currentUser, _users);
            form.ShowDialog(this);
        };

        _btnLogout = new Button
        {
            Text = "Odhlásit se",
            Location = new Point(90, 190),
            Width = 170,
            Height = 38,
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnLogout.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
            { _lblWelcome, _btnChangePassword, _btnAdmin, _btnLogout });
    }
}
