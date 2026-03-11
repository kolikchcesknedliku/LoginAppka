using LoginApp.Models;
using LoginApp.Storage;

namespace LoginApp.Forms;

public class ChangePasswordForm : Form
{
    private readonly User _user;
    private readonly List<User> _users;

    private TextBox _txtOld, _txtNew, _txtConfirm;
    private Button _btnSave;

    public ChangePasswordForm(User user, List<User> users)
    {
        _user = user;
        _users = users;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        Text = "Změna hesla";
        Size = new Size(340, 270);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblTitle = new Label
        {
            Text = "Změna hesla",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(100, 15)
        };

        AddLabelAndBox("Současné heslo:", 55, out _txtOld);
        AddLabelAndBox("Nové heslo:", 110, out _txtNew);
        AddLabelAndBox("Potvrdit nové heslo:", 165, out _txtConfirm);

        _btnSave = new Button
        {
            Text = "Uložit",
            Location = new Point(100, 205),
            Width = 120,
            Height = 32,
            BackColor = Color.SeaGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnSave.Click += BtnSave_Click;
        AcceptButton = _btnSave;

        Controls.Add(lblTitle);
        Controls.Add(_btnSave);
    }

    private void AddLabelAndBox(string labelText, int y, out TextBox box)
    {
        Controls.Add(new Label { Text = labelText, Location = new Point(30, y), AutoSize = true });
        box = new TextBox { Location = new Point(30, y + 18), Width = 260, PasswordChar = '*' };
        Controls.Add(box);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!_user.VerifyPassword(_txtOld.Text))
        {
            MessageBox.Show("Současné heslo není správné.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (_txtNew.Text.Length < 4)
        {
            MessageBox.Show("Nové heslo musí mít alespoň 4 znaky.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (_txtNew.Text != _txtConfirm.Text)
        {
            MessageBox.Show("Hesla se neshodují.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _user.ChangePassword(_txtNew.Text);
        XmlStorage.SaveUsers(_users);
        MessageBox.Show("Heslo bylo úspěšně změněno.", "Hotovo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
