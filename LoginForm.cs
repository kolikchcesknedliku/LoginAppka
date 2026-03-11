using LoginApp.Models;
using LoginApp.Storage;

namespace LoginApp.Forms;

public class LoginForm : Form
{
    private readonly List<User> _users;

    private Label _lblTitle, _lblUser, _lblPass, _lblStatus;
    private TextBox _txtUsername, _txtPassword;
    private Button _btnLogin;

    public LoginForm()
    {
        _users = XmlStorage.LoadUsers();
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "Přihlášení";
        Size = new Size(360, 280);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        _lblTitle = new Label
        {
            Text = "Přihlášení do systému",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(70, 20)
        };

        _lblUser = new Label { Text = "Uživatelské jméno:", Location = new Point(30, 70), AutoSize = true };
        _txtUsername = new TextBox { Location = new Point(30, 90), Width = 280 };

        _lblPass = new Label { Text = "Heslo:", Location = new Point(30, 125), AutoSize = true };
        _txtPassword = new TextBox { Location = new Point(30, 145), Width = 280, PasswordChar = '*' };

        _lblStatus = new Label
        {
            Text = "",
            ForeColor = Color.Red,
            AutoSize = true,
            Location = new Point(30, 180)
        };

        _btnLogin = new Button
        {
            Text = "Přihlásit se",
            Location = new Point(100, 200),
            Width = 140,
            Height = 35,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnLogin.Click += BtnLogin_Click;

        // Enter spustí přihlášení
        AcceptButton = _btnLogin;

        Controls.AddRange(new Control[]
            { _lblTitle, _lblUser, _txtUsername, _lblPass, _txtPassword, _lblStatus, _btnLogin });
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        var user = XmlStorage.FindUser(_users, username);

        if (user == null || !user.VerifyPassword(password))
        {
            _lblStatus.Text = "Nesprávné jméno nebo heslo.";
            return;
        }

        // Otevři hlavní okno a skryj přihlašovací formulář
        var mainForm = new MainForm(user, _users);
        mainForm.FormClosed += (_, _) => Show();
        Hide();
        mainForm.Show();
    }
}
