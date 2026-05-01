using TetrisApp.Data;

namespace TetrisApp.UI;

public class LoginForm : Form
{
    private TextBox _txtUser = null!;
    private TextBox _txtPass = null!;
    private Label _lblError = null!;
    private UserRepository _repo = new UserRepository();

    public string LoggedInUser { get; private set; } = string.Empty;

    public LoginForm()
    {
        Text = "Tetris - Login";
        Size = new Size(400, 300);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        var lblTitle = new Label
        {
            Text = "Tetris",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(140, 20)
        };

        var lblUser = new Label { Text = "Username:", Location = new Point(50, 80), AutoSize = true };
        _txtUser = new TextBox { Location = new Point(150, 78), Width = 180 };

        var lblPass = new Label { Text = "Password:", Location = new Point(50, 120), AutoSize = true };
        _txtPass = new TextBox { Location = new Point(150, 118), Width = 180, PasswordChar = '*' };

        var btnLogin = new Button { Text = "Login", Location = new Point(50, 170), Width = 130 };
        btnLogin.Click += BtnLogin_Click;

        var btnRegister = new Button { Text = "Register", Location = new Point(200, 170), Width = 130 };
        btnRegister.Click += BtnRegister_Click;

        _lblError = new Label
        {
            Text = "",
            ForeColor = Color.Red,
            Location = new Point(50, 220),
            AutoSize = true,
            Width = 280
        };

        Controls.Add(lblTitle);
        Controls.Add(lblUser);
        Controls.Add(_txtUser);
        Controls.Add(lblPass);
        Controls.Add(_txtPass);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        Controls.Add(_lblError);
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string user = _txtUser.Text.Trim();
        string pass = _txtPass.Text;
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            _lblError.Text = "Please enter username and password.";
            return;
        }
        if (_repo.Validate(user, pass))
        {
            LoggedInUser = user;
            var game = new GameForm(LoggedInUser);
            game.FormClosed += (s, e) => this.Show();
            this.Hide();
            game.Show();
        }
        else
        {
            _lblError.Text = "Invalid username or password.";
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        string user = _txtUser.Text.Trim();
        string pass = _txtPass.Text;
        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
        {
            _lblError.Text = "Please enter username and password.";
            return;
        }
        if (_repo.Register(user, pass))
        {
            _lblError.ForeColor = Color.Green;
            _lblError.Text = "Registration successful. You can now log in.";
        }
        else
        {
            _lblError.ForeColor = Color.Red;
            _lblError.Text = "Username already exists.";
        }
    }
}
