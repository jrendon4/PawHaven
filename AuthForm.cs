using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI;

public class AuthForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color InputBg = ColorTranslator.FromHtml("#F3EFE6");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

    private readonly SqlAuthRepository _authRepo = new();
    private readonly Panel _loginRight = new();
    private readonly Panel _signUpRight = new();
    private readonly Button _tabLogin = new();
    private readonly Button _tabSignUp = new();
    private readonly Label _lblLeftTitle = new();
    private readonly Label _lblLeftTitleSecond = new();
    private readonly Label _lblLeftSub = new();
    private readonly bool _isAdopter;

    public AuthForm()
    {
        _isAdopter = UserSession.SelectedRole == "Adopter";
        Text = $"PawHaven - {UserSession.SelectedRole} Portal";
        Size = new Size(1040, 680);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = CreamBg;
        DoubleBuffered = true;
        PolkaDotBackground.Apply(this);

        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Olive };
        topBar.Controls.Add(BrandLogo.CreatePictureBox(new Point(8, 6), new Size(40, 40)));
        topBar.Controls.Add(new Label
        {
            Text = "PawHaven",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(56, 13)
        });

        var container = new Panel
        {
            Size = new Size(860, 520),
            Location = new Point((ClientSize.Width - 860) / 2, 85),
            BackColor = CardBg
        };
        container.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(ColorTranslator.FromHtml("#F0B429"), 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, container.Width - 2, container.Height - 2);
        };

        var leftPanel = new Panel { Size = new Size(338, 516), Location = new Point(2, 2), BackColor = Olive };
        var btnBack = new Button
        {
            Text = "← Back to Role Entry",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = CardBg,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(26, 26),
            Size = new Size(132, 28),
            Cursor = Cursors.Hand
        };
        btnBack.FlatAppearance.BorderSize = 0;
        ApplyRoundedRegion(btnBack, 10);
        btnBack.Click += (_, _) => Close();

        var lblShelter = new Label
        {
            Text = "✨ Tagum City Animal Shelter",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = ColorTranslator.FromHtml("#EEB03C"),
            BackColor = ColorTranslator.FromHtml("#626847"),
            Location = new Point(26, 62),
            Size = new Size(210, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lblLeftTitle.Font = new Font("Segoe UI", 21, FontStyle.Bold);
        _lblLeftTitle.ForeColor = Color.White;
        _lblLeftTitle.Location = new Point(26, 108);
        _lblLeftTitle.Size = new Size(310, 42);
        _lblLeftTitle.AutoSize = false;
        _lblLeftTitle.TextAlign = ContentAlignment.TopLeft;
        _lblLeftTitle.UseCompatibleTextRendering = true;

        _lblLeftTitleSecond.Font = new Font("Segoe UI", 21, FontStyle.Bold);
        _lblLeftTitleSecond.ForeColor = Color.White;
        _lblLeftTitleSecond.Location = new Point(26, 150);
        _lblLeftTitleSecond.Size = new Size(310, 42);
        _lblLeftTitleSecond.AutoSize = false;
        _lblLeftTitleSecond.TextAlign = ContentAlignment.TopLeft;
        _lblLeftTitleSecond.UseCompatibleTextRendering = true;

        _lblLeftSub.Font = new Font("Segoe UI", 9.5f);
        _lblLeftSub.ForeColor = ColorTranslator.FromHtml("#EAECE2");
        _lblLeftSub.Location = new Point(26, 198);
        _lblLeftSub.Size = new Size(285, 72);

        leftPanel.Controls.AddRange(new Control[] { btnBack, lblShelter, _lblLeftTitle, _lblLeftTitleSecond, _lblLeftSub });

        var rightHost = new Panel { Size = new Size(518, 516), Location = new Point(340, 2), BackColor = CardBg };
        var headerLogo = BrandLogo.CreatePictureBox(new Point(32, 18), new Size(34, 34));
        var lblHeaderBrand = new Label
        {
            Text = "PawHaven",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(72, 24),
            AutoSize = true
        };

        StyleTab(_tabLogin, "Login", new Point(350, 24), true);
        StyleTab(_tabSignUp, "Sign Up", new Point(422, 24), false);
        _tabSignUp.Visible = _isAdopter;

        _tabLogin.Click += (_, _) => SwitchTab(true);
        _tabSignUp.Click += (_, _) => SwitchTab(false);

        var lblRolePill = new Label
        {
            Text = _isAdopter ? "ACCOUNT ROLE:  ♡ Adopter" : "ACCOUNT ROLE:  🛡️ Admin",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = InputBg,
            Location = new Point(32, 68),
            Size = new Size(260, 28),
            TextAlign = ContentAlignment.MiddleCenter
        };

        BuildLoginPanel(_isAdopter);
        BuildSignUpPanel();

        rightHost.Controls.AddRange(new Control[] { headerLogo, lblHeaderBrand, _tabLogin, _tabSignUp, lblRolePill, _loginRight, _signUpRight });
        container.Controls.AddRange(new Control[] { leftPanel, rightHost });

        Controls.Add(container);
        Controls.Add(topBar);
        SwitchTab(true);
    }

    private void UpdateLeftPanelCopy(bool showLogin)
    {
        if (!_isAdopter)
        {
            _lblLeftTitle.Text = "Welcome Back to";
            _lblLeftTitleSecond.Text = "PawHaven";
            _lblLeftTitleSecond.Visible = true;
            _lblLeftSub.Text = "Sign in to manage animal records, adopter directory, and transactions.";
        }
        else if (showLogin)
        {
            _lblLeftTitle.Text = "Welcome Back to";
            _lblLeftTitleSecond.Text = "PawHaven";
            _lblLeftTitleSecond.Visible = true;
            _lblLeftSub.Text = "Sign in to browse rescued pets and track your adoption applications.";
        }
        else
        {
            _lblLeftTitle.Text = "Join Our Rescue";
            _lblLeftTitleSecond.Text = "Community";
            _lblLeftTitleSecond.Visible = true;
            _lblLeftSub.Text = "Create an adopter account to help connect with rescued dogs and cats with loving families";
        }
    }

    private static void StyleTab(Button btn, string text, Point loc, bool active)
    {
        btn.Text = text;
        btn.Size = new Size(70, 30);
        btn.Location = loc;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        btn.BackColor = active ? Orange : InputBg;
        btn.ForeColor = active ? Color.White : DarkText;
        btn.Cursor = Cursors.Hand;
    }

    private static void ApplyRoundedRegion(Control control, int radius)
    {
        using var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(control.Width - d, 0, d, d, 270, 90);
        path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
        path.AddArc(0, control.Height - d, d, d, 90, 90);
        path.CloseFigure();
        control.Region = new Region(path);
    }

    private void SwitchTab(bool showLogin)
    {
        _loginRight.Visible = showLogin;
        _signUpRight.Visible = !showLogin;
        StyleTab(_tabLogin, "Login", _tabLogin.Location, showLogin);
        StyleTab(_tabSignUp, "Sign Up", _tabSignUp.Location, !showLogin);
        UpdateLeftPanelCopy(showLogin);
    }

    private void BuildLoginPanel(bool isAdopter)
    {
        _loginRight.Size = new Size(520, 410);
        _loginRight.Location = new Point(0, 105);

        var txtEmail = AddInput(_loginRight, "Email Address", 16, 456);
        var txtPass = AddInput(_loginRight, "Password", 92, 456, isPassword: true);

        if (!isAdopter)
        {
            txtEmail.Text = "admin@pawhaven.ph";
            txtPass.Text = "pawhaven2026";
        }

        var btnLogin = new Button
        {
            Text = "Login to PawHaven  →",
            Location = new Point(32, 180),
            Size = new Size(456, 44),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += (_, _) =>
        {
            var user = _authRepo.Login(txtEmail.Text, txtPass.Text, UserSession.SelectedRole, out string err);
            if (user == null)
            {
                MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserSession.CurrentUser = user;
            var main = new MainForm();
            main.FormClosed += (_, _) => Close();
            main.Show();
            Hide();
        };

        _loginRight.Controls.Add(btnLogin);
    }

    private void BuildSignUpPanel()
    {
        _signUpRight.Size = new Size(520, 415);
        _signUpRight.Location = new Point(0, 102);

        var txtFirst = AddInput(_signUpRight, "First Name", 2, 218, 32);
        var txtLast = AddInput(_signUpRight, "Last Name", 2, 218, 270);

        var txtPhone = AddInput(_signUpRight, "Contact Number", 64, 218, 32);

        var lblGender = new Label
        {
            Text = "Gender",
            Location = new Point(270, 64),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = DarkText
        };
        var cboGender = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(270, 85),
            Size = new Size(218, 30),
            BackColor = InputBg,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10)
        };
        cboGender.Items.AddRange(new object[] { "Female", "Male", "Prefer not to say" });
        cboGender.SelectedIndex = 0;
        _signUpRight.Controls.AddRange(new Control[] { lblGender, cboGender });

        var txtCity = AddInput(_signUpRight, "City / Address", 126, 456, 32);
        var txtEmail = AddInput(_signUpRight, "Email Address", 188, 456, 32);
        var txtPass = AddInput(_signUpRight, "Password (min. 6 characters)", 250, 456, 32, isPassword: true);

        var btnCreate = new Button
        {
            Text = "Create Account & Continue  →",
            Location = new Point(32, 318),
            Size = new Size(456, 42),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtLast.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtCity.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || txtPass.Text.Length < 6)
            {
                MessageBox.Show("Please fill out all fields (password must be at least 6 characters).", "PawHaven",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = new User
            {
                FirstName = txtFirst.Text.Trim(),
                LastName = txtLast.Text.Trim(),
                Gender = cboGender.SelectedItem?.ToString() ?? "Prefer not to say",
                ContactNumber = txtPhone.Text.Trim(),
                Address = txtCity.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPass.Text
            };

            if (_authRepo.RegisterAdopter(user, out string err))
            {
                MessageBox.Show("Adopter account created in MySQL! You can now log in.", "Welcome to PawHaven",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                SwitchTab(true);
            }
            else
            {
                MessageBox.Show(err, "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        _signUpRight.Controls.Add(btnCreate);
    }

    private static TextBox AddInput(Panel parent, string label, int top, int width, int left = 32, bool isPassword = false)
    {
        var lbl = new Label
        {
            Text = label,
            Location = new Point(left, top),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            ForeColor = DarkText
        };

        if (!isPassword)
        {
            var txt = new TextBox
            {
                Location = new Point(left, top + 21),
                Size = new Size(width, 30),
                BackColor = InputBg,
                ForeColor = DarkText,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return txt;
        }

        var box = new Panel
        {
            Location = new Point(left, top + 21),
            Size = new Size(width, 30),
            BackColor = InputBg,
            BorderStyle = BorderStyle.FixedSingle
        };

        var txtPass = new TextBox
        {
            Location = new Point(6, 4),
            Size = new Size(width - 46, 22),
            BackColor = InputBg,
            ForeColor = DarkText,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10),
            UseSystemPasswordChar = true
        };

        var btnToggle = new Button
        {
            Text = "🙈",
            Location = new Point(width - 35, 0),
            Size = new Size(33, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = InputBg,
            ForeColor = ColorTranslator.FromHtml("#6D6E6B"),
            Font = new Font("Segoe UI Emoji", 9.5f),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnToggle.FlatAppearance.BorderSize = 0;
        btnToggle.Click += (_, _) =>
        {
            bool hideText = !txtPass.UseSystemPasswordChar;
            txtPass.UseSystemPasswordChar = hideText;
            btnToggle.Text = hideText ? "🙈" : "👁";
        };

        box.Controls.AddRange(new Control[] { txtPass, btnToggle });
        parent.Controls.AddRange(new Control[] { lbl, box });
        return txtPass;
    }
}