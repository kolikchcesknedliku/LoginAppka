using LoginApp.Models;
using LoginApp.Storage;

namespace LoginApp.Forms;

public class AdminForm : Form
{
    private readonly Admin _admin;
    private readonly List<User> _users;

    private ListBox _listUsers;
    private Button _btnAdd, _btnReset, _btnDelete;

    public AdminForm(Admin admin, List<User> users)
    {
        _admin = admin;
        _users = users;
        InitializeComponents();
        RefreshList();
    }

    private void InitializeComponents()
    {
        Text = "Správa uživatelů";
        Size = new Size(400, 380);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitle = new Label
        {
            Text = "Seznam uživatelů",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(120, 15)
        };

        _listUsers = new ListBox
        {
            Location = new Point(20, 45),
            Size = new Size(340, 200),
            Font = new Font("Segoe UI", 10)
        };

        _btnAdd = new Button
        {
            Text = "Přidat uživatele",
            Location = new Point(20, 260),
            Width = 150,
            Height = 34,
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnAdd.Click += BtnAdd_Click;

        _btnReset = new Button
        {
            Text = "Resetovat heslo",
            Location = new Point(185, 260),
            Width = 175,
            Height = 34,
            BackColor = Color.DarkOrange,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnReset.Click += BtnReset_Click;

        _btnDelete = new Button
        {
            Text = "Smazat uživatele",
            Location = new Point(20, 305),
            Width = 150,
            Height = 34,
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnDelete.Click += BtnDelete_Click;

        Controls.AddRange(new Control[] { lblTitle, _listUsers, _btnAdd, _btnReset, _btnDelete });
    }

    private void RefreshList()
    {
        _listUsers.Items.Clear();
        foreach (var user in _users)
            _listUsers.Items.Add(user.ToString());
    }

    private User? GetSelectedUser()
    {
        if (_listUsers.SelectedIndex < 0)
        {
            MessageBox.Show("Vyberte uživatele ze seznamu.", "Upozornění",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }
        return _users[_listUsers.SelectedIndex];
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var username = Microsoft.VisualBasic.Interaction.InputBox("Zadejte uživatelské jméno:", "Nový uživatel");
        if (string.IsNullOrWhiteSpace(username)) return;

        if (XmlStorage.FindUser(_users, username) != null)
        {
            MessageBox.Show("Uživatel s tímto jménem již existuje.", "Chyba",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var password = Microsoft.VisualBasic.Interaction.InputBox("Zadejte heslo:", "Nový uživatel");
        if (string.IsNullOrWhiteSpace(password)) return;

        _users.Add(new User(username, password));
        XmlStorage.SaveUsers(_users);
        RefreshList();
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        var user = GetSelectedUser();
        if (user == null) return;

        if (user.Username == _admin.Username)
        {
            MessageBox.Show("Nemůžete resetovat heslo sobě samému zde.", "Chyba",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var newPass = Microsoft.VisualBasic.Interaction.InputBox(
            $"Zadejte nové heslo pro uživatele '{user.Username}':", "Reset hesla");
        if (string.IsNullOrWhiteSpace(newPass)) return;

        _admin.ResetPassword(user, newPass);
        XmlStorage.SaveUsers(_users);
        MessageBox.Show($"Heslo uživatele '{user.Username}' bylo resetováno.", "Hotovo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        var user = GetSelectedUser();
        if (user == null) return;

        if (user.Username == _admin.Username)
        {
            MessageBox.Show("Nemůžete smazat vlastní účet.", "Chyba",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var confirm = MessageBox.Show($"Opravdu smazat uživatele '{user.Username}'?", "Potvrzení",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        _users.Remove(user);
        XmlStorage.SaveUsers(_users);
        RefreshList();
    }
}
