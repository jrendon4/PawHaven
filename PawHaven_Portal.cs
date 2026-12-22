using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

// ============================================================================
// 1. ROLE ENTRY PORTAL
// ============================================================================
namespace PawHaven.UI.RoleEntry
{
    public class RoleEntryTheme
    {
        public Color OlivePrimary { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color AmberAccent { get; set; } = ColorTranslator.FromHtml("#F59E0B");
        public Color AmberBorder { get; set; } = ColorTranslator.FromHtml("#F2D29B");
        public Color CreamBackground { get; set; } = ColorTranslator.FromHtml("#FCFBF7");
        public Color CreamCardFill { get; set; } = ColorTranslator.FromHtml("#FAF6EE");
        public Color CardSurface { get; set; } = Color.White;
        public Color TextPrimary { get; set; } = ColorTranslator.FromHtml("#5A6143");
        public Color TextMuted { get; set; } = ColorTranslator.FromHtml("#6E6E6E");
        public Color DotOlive { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color DotAmber { get; set; } = ColorTranslator.FromHtml("#E6B33E");
    }

    public class PortalRoleItem
    {
        public string RoleKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActionText { get; set; } = string.Empty;
        public bool IsDarkStyle { get; set; }
        public string IconImagePath { get; set; } = string.Empty;
    }

    public class RoleEntryConfig
    {
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string Tagline { get; set; } = "Where Every Paw Finds A Home";
        public string BadgeText { get; set; } = "ANIMAL SHELTER MANAGEMENT SYSTEM";
        public string WelcomeTitle { get; set; } = "Welcome to PawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Centralized rescue tracking, animal profile care, and seamless pet adoption management. Select your portal role to continue.";

        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsBannerImagePath { get; set; } = "Assets/pets_cutout.png";

        public RoleEntryTheme Theme { get; set; } = new RoleEntryTheme();

        public List<PortalRoleItem> Portals { get; set; } = new List<PortalRoleItem>
        {
            new PortalRoleItem
            {
                RoleKey = "Adopter",
                Title = "Adopter Portal",
                Description = "Browse rescued dogs & cats, check health notes, and adoption application.",
                ActionText = "Enter as Adopter  →",
                IsDarkStyle = false,
                IconImagePath = "Assets/icon_heart.png"
            },
            new PortalRoleItem
            {
                RoleKey = "AdminStaff",
                Title = "Admin/Shelter Staff",
                Description = "Manage animal records, update statuses, and approve adoptions.",
                ActionText = "Enter as Admin/Shelter Staff  →",
                IsDarkStyle = true,
                IconImagePath = "Assets/icon_shield.png"
            }
        };
    }

    public partial class RoleEntryForm : Form
    {
        public event EventHandler<string>? RoleSelected;

        private Panel _topBar = null!;
        private PictureBox _headerLogo = null!;
        private Label _headerTitle = null!;
        private RoundedPanel _mainCard = null!;
        private PictureBox _cardLogo = null!;
        private Panel _brandTitleFlow = null!;
        private Label _lblTagline = null!;
        private RoundedPanel _badgePanel = null!;
        private Label _lblBadge = null!;
        private Label _lblWelcome = null!;
        private Label _lblSubtitle = null!;
        private FlowLayoutPanel _portalFlow = null!;
        private PictureBox _petsOverlay = null!;

        public RoleEntryForm() : this(new RoleEntryConfig())
        {
        }

        public RoleEntryForm(RoleEntryConfig config)
        {
            BuildDesign(config ?? throw new ArgumentNullException(nameof(config)));
        }

        protected virtual void OnRoleClicked(string roleKey)
        {
            RoleSelected?.Invoke(this, roleKey);
        }

        private void BuildDesign(RoleEntryConfig config)
        {
            var theme = config.Theme;
            SuspendLayout();

            Text = config.AppTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1024, 720);
            MinimumSize = new Size(920, 640);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = theme.OlivePrimary,
                Padding = new Padding(20, 0, 20, 0)
            };

            _headerLogo = new PictureBox
            {
                Size = new Size(34, 34),
                Location = new Point(18, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_headerLogo, config.LogoImagePath);
            ApplyCircularClip(_headerLogo);

            _headerTitle = new Label
            {
                Text = config.AppTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 14),
                UseMnemonic = false
            };

            _topBar.Controls.Add(_headerLogo);
            _topBar.Controls.Add(_headerTitle);

            _mainCard = new RoundedPanel
            {
                Size = new Size(570, 510),
                CornerRadius = 16,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                FillColor = theme.CardSurface,
                BackColor = Color.Transparent
            };

            _cardLogo = new PictureBox
            {
                Size = new Size(76, 76),
                Location = new Point(110, 28),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);
            ApplyCircularClip(_cardLogo);

            _brandTitleFlow = new Panel
            {
                Size = new Size(220, 38),
                BackColor = Color.Transparent
            };
            using (var tmpFont = new Font("Segoe UI", 18F, FontStyle.Bold))
            {
                int pawWidth = TextRenderer.MeasureText(
                    config.BrandPartOne, tmpFont, Size.Empty, TextFormatFlags.NoPadding
                ).Width;
                int havenWidth = TextRenderer.MeasureText(
                    config.BrandPartTwo, tmpFont, Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                _brandTitleFlow.Size = new Size(pawWidth + havenWidth + 10, 38);
                _brandTitleFlow.Location = new Point(_cardLogo.Right + 16, _cardLogo.Top + 6);
            }
            _brandTitleFlow.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using var brandFont = new Font("Segoe UI", 18F, FontStyle.Bold);

                TextRenderer.DrawText(
                    g, config.BrandPartOne, brandFont,
                    new Point(0, 2), theme.OlivePrimary,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );

                int pawWidth = TextRenderer.MeasureText(
                    g, config.BrandPartOne, brandFont,
                    Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                TextRenderer.DrawText(
                    g, config.BrandPartTwo, brandFont,
                    new Point(pawWidth, 2), theme.AmberAccent,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );
            };

            _lblTagline = new Label
            {
                Text = config.Tagline,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(_cardLogo.Right + 18, 72),
                AutoSize = true,
                UseMnemonic = false
            };

            _badgePanel = new RoundedPanel
            {
                Size = new Size(370, 30),
                Location = new Point(100, 120),
                CornerRadius = 15,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1f,
                FillColor = theme.CreamCardFill,
                BackColor = Color.Transparent
            };

            _lblBadge = new Label
            {
                Text = config.BadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            _badgePanel.Controls.Add(_lblBadge);

            _lblWelcome = new Label
            {
                Text = config.WelcomeTitle,
                ForeColor = theme.TextPrimary,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Location = new Point(30, 165),
                Size = new Size(510, 38),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = theme.TextMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(40, 208),
                Size = new Size(490, 52),
                TextAlign = ContentAlignment.TopCenter,
                UseMnemonic = false
            };

            _portalFlow = new FlowLayoutPanel
            {
                Location = new Point(35, 272),
                Size = new Size(500, 212),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            foreach (var portal in config.Portals)
            {
                _portalFlow.Controls.Add(CreatePortalCard(portal, theme));
            }

            _mainCard.Controls.Add(_cardLogo);
            _mainCard.Controls.Add(_brandTitleFlow);
            _mainCard.Controls.Add(_lblTagline);
            _mainCard.Controls.Add(_badgePanel);
            _mainCard.Controls.Add(_lblWelcome);
            _mainCard.Controls.Add(_lblSubtitle);
            _mainCard.Controls.Add(_portalFlow);

            _petsOverlay = new PictureBox
            {
                Size = new Size(340, 480),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_petsOverlay, config.PetsBannerImagePath);

            Controls.Add(_petsOverlay);
            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => RepositionElements();
            RepositionElements();

            ResumeLayout(false);
        }

        private Control CreatePortalCard(PortalRoleItem portal, RoleEntryTheme theme)
        {
            Color bg = portal.IsDarkStyle ? theme.OlivePrimary : theme.CreamCardFill;
            Color border = portal.IsDarkStyle ? theme.OlivePrimary : theme.AmberBorder;
            Color titleColor = portal.IsDarkStyle ? Color.White : theme.TextPrimary;
            Color descColor = portal.IsDarkStyle ? Color.FromArgb(235, 240, 225) : theme.TextMuted;

            var card = new RoundedPanel
            {
                Size = new Size(236, 204),
                CornerRadius = 12,
                FillColor = bg,
                BorderColor = border,
                BorderThickness = 1.2f,
                Margin = new Padding(6, 0, 12, 0),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            var iconBox = new RoundedPanel
            {
                Size = new Size(40, 40),
                Location = new Point(98, 16),
                CornerRadius = 8,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                BackColor = theme.AmberAccent
            };

            var iconPic = new PictureBox
            {
                Size = new Size(24, 24),
                Location = new Point(8, 8),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = theme.AmberAccent
            };
            LoadImageIfExists(iconPic, portal.IconImagePath);

            if (iconPic.Image != null)
            {
                iconBox.Controls.Add(iconPic);
                iconPic.BringToFront();
            }
            else
            {
                iconBox.Paint += (s, e) => DrawRoleBadgeIcon(e.Graphics, portal.IsDarkStyle);
            }

            var lblTitle = new Label
            {
                Text = portal.Title,
                ForeColor = titleColor,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(16, 68),
                Size = new Size(204, 24),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            var lblDesc = new Label
            {
                Text = portal.Description,
                ForeColor = descColor,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                Location = new Point(16, 96),
                Size = new Size(204, 62),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            var lblAction = new Label
            {
                Text = portal.ActionText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(14, 170),
                Size = new Size(212, 22),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            EventHandler clickHandler = (s, e) => OnRoleClicked(portal.RoleKey);
            card.Click += clickHandler;
            iconBox.Click += clickHandler;
            iconPic.Click += clickHandler;
            lblTitle.Click += clickHandler;
            lblDesc.Click += clickHandler;
            lblAction.Click += clickHandler;

            card.Controls.Add(iconBox);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblAction);

            return card;
        }

        private static void DrawRoleBadgeIcon(Graphics g, bool isShield)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(45, 50, 35), 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            if (!isShield)
            {
                var heart = new[]
                {
                    new PointF(21, 20),
                    new PointF(14.5f, 14.5f),
                    new PointF(16.5f, 9.5f),
                    new PointF(21, 12.5f),
                    new PointF(25.5f, 9.5f),
                    new PointF(27.5f, 14.5f)
                };
                g.DrawClosedCurve(pen, heart, 0.25f, FillMode.Winding);

                var palm = new[]
                {
                    new PointF(9, 25),
                    new PointF(13, 21),
                    new PointF(21, 23),
                    new PointF(27, 21),
                    new PointF(30, 23),
                    new PointF(24, 29),
                    new PointF(13, 29)
                };
                g.DrawLines(pen, palm);
                g.DrawLine(pen, 9, 25, 9, 31);
                g.DrawLine(pen, 9, 31, 13, 31);
                g.DrawLine(pen, 13, 29, 13, 31);
            }
            else
            {
                var shield = new[]
                {
                    new PointF(20, 9),
                    new PointF(29, 13),
                    new PointF(27.5f, 24),
                    new PointF(20, 31),
                    new PointF(12.5f, 24),
                    new PointF(11, 13)
                };
                g.DrawPolygon(pen, shield);
                g.DrawLines(pen, new[]
                {
                    new PointF(16, 20),
                    new PointF(19, 23.5f),
                    new PointF(25, 16.5f)
                });
            }
        }

        private void RepositionElements()
        {
            int contentTop = _topBar.Height;
            int contentHeight = ClientSize.Height - contentTop;

            _mainCard.Location = new Point(
                (ClientSize.Width - _mainCard.Width) / 2,
                contentTop + (contentHeight - _mainCard.Height) / 2
            );

            _petsOverlay.Visible = _petsOverlay.Image != null;
            if (_petsOverlay.Visible)
            {
                int petHeight = (int)(ClientSize.Height * 0.68);
                int petWidth = (int)(petHeight * 0.62);
                _petsOverlay.Size = new Size(petWidth, petHeight);
                _petsOverlay.Location = new Point(-10, ClientSize.Height - petHeight);
                _petsOverlay.BringToFront();
            }

            _topBar.BringToFront();
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, RoleEntryTheme theme)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var oliveBrush = new SolidBrush(Color.FromArgb(140, theme.DotOlive));
            using var amberBrush = new SolidBrush(Color.FromArgb(160, theme.DotAmber));

            int spacing = 48;
            for (int y = 72; y < bounds.Height; y += spacing)
            {
                for (int x = 16; x < bounds.Width; x += spacing)
                {
                    var brush = ((x / spacing) + (y / spacing)) % 2 == 0 ? oliveBrush : amberBrush;
                    g.FillEllipse(brush, x, y, 5, 5);
                }
            }

            using var pawBrushDark = new SolidBrush(Color.FromArgb(48, theme.OlivePrimary));
            using var pawBrushLight = new SolidBrush(Color.FromArgb(24, theme.OlivePrimary));

            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.19f, bounds.Height * 0.25f, 2.0f, -25f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.80f, bounds.Height * 0.22f, 2.4f, 35f);
            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.82f, bounds.Height * 0.84f, 2.1f, -20f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.68f, bounds.Height * 0.90f, 1.8f, 15f);
        }

        private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float scale, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.ScaleTransform(scale, scale);

            g.FillEllipse(brush, -26, -10, 52, 42);
            g.FillEllipse(brush, -32, -36, 17, 24);
            g.FillEllipse(brush, -13, -46, 17, 26);
            g.FillEllipse(brush, 8, -46, 17, 26);
            g.FillEllipse(brush, 25, -34, 17, 24);

            g.Restore(state);
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void LoadImageIfExists(PictureBox box, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            string fullPath = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppContext.BaseDirectory, path);

            if (File.Exists(fullPath))
            {
                using var temp = Image.FromFile(fullPath);
                box.Image = new Bitmap(temp);
            }
        }

        private class RoundedPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public int CornerRadius { get; set; } = 12;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color FillColor { get; set; } = Color.White;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BorderColor { get; set; } = Color.LightGray;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public float BorderThickness { get; set; } = 1f;

            public RoundedPanel()
            {
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(1, 1, Width - 2, Height - 2);
                using var path = CreateRoundedPath(rect, CornerRadius);
                using var fill = new SolidBrush(FillColor);
                e.Graphics.FillPath(fill, path);

                if (BorderThickness > 0)
                {
                    using var pen = new Pen(BorderColor, BorderThickness);
                    e.Graphics.DrawPath(pen, path);
                }

                base.OnPaint(e);
            }

            private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
            {
                float d = radius * 2f;
                var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}

// ============================================================================
// 2. ADMIN LOGIN PORTAL
// ============================================================================
namespace PawHaven.UI.Admin
{
    public class AdminLoginTheme
    {
        public Color OlivePrimary { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color OliveDarkBadge { get; set; } = ColorTranslator.FromHtml("#646B4B");
        public Color AmberAccent { get; set; } = ColorTranslator.FromHtml("#F59E0B");
        public Color AmberBorder { get; set; } = ColorTranslator.FromHtml("#F2D29B");
        public Color CreamBackground { get; set; } = ColorTranslator.FromHtml("#FCFBF7");
        public Color InputFill { get; set; } = ColorTranslator.FromHtml("#F3F0EA");
        public Color InputBorder { get; set; } = ColorTranslator.FromHtml("#E2DDD3");
        public Color CardSurface { get; set; } = Color.White;
        public Color TextDark { get; set; } = ColorTranslator.FromHtml("#4A4F3A");
        public Color TextMuted { get; set; } = ColorTranslator.FromHtml("#6E6E6E");
        public Color DotOlive { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color DotAmber { get; set; } = ColorTranslator.FromHtml("#E6B33E");
    }

    public class AdminLoginConfig
    {
        public string WindowTitle { get; set; } = "PawHaven - Admin Portal";
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string BackButtonText { get; set; } = "← Back to Role Entry";
        public string ShelterBadgeText { get; set; } = "✦ Tagum City Animal Shelter";

        public string WelcomeTitle { get; set; } = "Welcome Back to\nPawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Sign in to manage animal records, adopter directory, and transactions.";
        public string RoleLabel { get; set; } = "ACCOUNT ROLE";
        public string RoleChipText { get; set; } = "Admin/Shelter Staff";
        public string EmailLabel { get; set; } = "Email Address";
        public string PasswordLabel { get; set; } = "Password";
        public string LoginPillText { get; set; } = "Login";
        public string LoginButtonText { get; set; } = "Login to PawHaven  →";

        public string DefaultEmail { get; set; } = "admin@pawhaven.ph";
        public string DefaultPassword { get; set; } = "pawhaven2026";

        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsImagePath { get; set; } = "Assets/pets_cutout.png";

        public AdminLoginTheme Theme { get; set; } = new AdminLoginTheme();
    }

    public partial class AdminLoginForm : Form
    {
        private readonly SqlAuthRepository _authRepo = new();
        private AdminLoginConfig _config = null!;

        private Panel _topBar = null!;
        private PictureBox _headerLogo = null!;
        private Label _headerTitle = null!;
        private RoundedPanel _mainCard = null!;
        private RoundedPanel _leftPanel = null!;
        private RoundedPanel _btnBack = null!;
        private Label _lblBack = null!;
        private RoundedPanel _shelterBadge = null!;
        private Label _lblShelter = null!;
        private Label _lblWelcome = null!;
        private Label _lblWelcomeSecond = null!;
        private Label _lblSubtitle = null!;
        private PictureBox _petsOverlay = null!;

        private Panel _rightPanel = null!;
        private PictureBox _cardLogo = null!;
        private RoundedPanel _authToggleContainer = null!;
        private Label _lblRoleHeading = null!;
        private RoundedPanel _roleChip = null!;
        private Label _lblEmail = null!;
        private RoundedPanel _emailBox = null!;
        private TextBox _txtEmail = null!;
        private Label _lblPassword = null!;
        private RoundedPanel _passwordBox = null!;
        private TextBox _txtPassword = null!;
        private Panel _btnToggleEye = null!;
        private RoundedPanel _btnSubmit = null!;
        private Label _lblSubmit = null!;

        public AdminLoginForm() : this(new AdminLoginConfig())
        {
        }

        public AdminLoginForm(AdminLoginConfig config)
        {
            BuildDesign(config);
        }

        private void OnBackClicked()
        {
            Close();
        }

        private void OnLoginClicked(string email, string password)
        {
            UserSession.SelectedRole = "Admin";
            var user = _authRepo.Login(email, password, "Admin", out string err);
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
        }

        private void BuildDesign(AdminLoginConfig config)
        {
            _config = config;
            var theme = config.Theme;
            SuspendLayout();

            Text = config.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1040, 720);
            MinimumSize = new Size(920, 640);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;
            ResizeRedraw = true;

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = theme.OlivePrimary
            };

            _headerLogo = new PictureBox
            {
                Size = new Size(34, 34),
                Location = new Point(18, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_headerLogo, config.LogoImagePath);
            ApplyCircularClip(_headerLogo);

            _headerTitle = new Label
            {
                Text = config.AppTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 14),
                UseMnemonic = false
            };

            _topBar.Controls.Add(_headerLogo);
            _topBar.Controls.Add(_headerTitle);

            _mainCard = new RoundedPanel
            {
                Size = new Size(820, 490),
                CornerRadius = 16,
                FillColor = theme.CardSurface,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                BackColor = Color.Transparent
            };

            _leftPanel = new RoundedPanel
            {
                Location = new Point(2, 2),
                Size = new Size(310, 486),
                CornerRadius = 14,
                FillColor = theme.OlivePrimary,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _btnBack = new RoundedPanel
            {
                Location = new Point(22, 24),
                Size = new Size(156, 30),
                CornerRadius = 8,
                FillColor = theme.CreamBackground,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            _lblBack = new Label
            {
                Text = config.BackButtonText,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnBack.Controls.Add(_lblBack);
            _btnBack.Click += (s, e) => OnBackClicked();
            _lblBack.Click += (s, e) => OnBackClicked();

            _shelterBadge = new RoundedPanel
            {
                Location = new Point(22, 66),
                Size = new Size(216, 26),
                CornerRadius = 8,
                FillColor = theme.OliveDarkBadge,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _lblShelter = new Label
            {
                Text = config.ShelterBadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            _shelterBadge.Controls.Add(_lblShelter);

            _lblWelcome = new Label
            {
                Text = "Welcome Back to",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19.5F, FontStyle.Bold),
                Location = new Point(22, 110),
                Size = new Size(286, 42),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _lblWelcomeSecond = new Label
            {
                Text = "PawHaven",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19.5F, FontStyle.Bold),
                Location = new Point(22, 152),
                Size = new Size(286, 42),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = Color.FromArgb(238, 242, 230),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(22, 208),
                Size = new Size(266, 72),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _petsOverlay = new PictureBox
            {
                Location = new Point(6, 260),
                Size = new Size(195, 224),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_petsOverlay, config.PetsImagePath);
            _petsOverlay.Visible = _petsOverlay.Image != null;

            _leftPanel.Controls.Add(_btnBack);
            _leftPanel.Controls.Add(_shelterBadge);
            _leftPanel.Controls.Add(_lblWelcome);
            _leftPanel.Controls.Add(_lblWelcomeSecond);
            _leftPanel.Controls.Add(_lblSubtitle);
            _leftPanel.Controls.Add(_petsOverlay);

            _rightPanel = new Panel
            {
                Location = new Point(314, 2),
                Size = new Size(504, 486),
                BackColor = Color.White
            };

            _cardLogo = new PictureBox
            {
                Location = new Point(38, 28),
                Size = new Size(46, 46),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);
            ApplyCircularClip(_cardLogo);

            var brandPanel = new Panel
            {
                Size = new Size(190, 38),
                BackColor = Color.Transparent
            };
            brandPanel.Location = new Point(
                _cardLogo.Right + 10,
                _cardLogo.Top + (_cardLogo.Height - brandPanel.Height) / 2
            );
            brandPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using var brandFont = new Font("Segoe UI", 18F, FontStyle.Bold);

                TextRenderer.DrawText(
                    g, config.BrandPartOne, brandFont,
                    new Point(0, 2), theme.OlivePrimary,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );

                int pawWidth = TextRenderer.MeasureText(
                    g, config.BrandPartOne, brandFont,
                    Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                TextRenderer.DrawText(
                    g, config.BrandPartTwo, brandFont,
                    new Point(pawWidth, 2), ColorTranslator.FromHtml("#B45309"),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );
            };

            _authToggleContainer = new RoundedPanel
            {
                Size = new Size(80, 40),
                CornerRadius = 12,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _authToggleContainer.Location = new Point(
                _rightPanel.Width - _authToggleContainer.Width - 36,
                _cardLogo.Top + (_cardLogo.Height - _authToggleContainer.Height) / 2
            );

            _authToggleContainer.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var onlyLogin = new RectangleF(4, 4, 72, 32);
                using var pillPath = RoundedPanel.CreateRoundedPath(onlyLogin, 9);
                using var pillBrush = new SolidBrush(theme.AmberAccent);
                g.FillPath(pillBrush, pillPath);

                using var font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g, config.LoginPillText, font,
                    Rectangle.Round(onlyLogin),
                    theme.TextDark,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );
            };

            _lblRoleHeading = new Label
            {
                Text = config.RoleLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 96),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _roleChip = new RoundedPanel
            {
                Location = new Point(38, 120),
                Size = new Size(236, 32),
                CornerRadius = 11,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _roleChip.Paint += (s, e) =>
            {
                DrawSmallShield(e.Graphics, 42, 16, theme.OlivePrimary);
                TextRenderer.DrawText(
                    e.Graphics,
                    config.RoleChipText,
                    new Font("Segoe UI", 9.2F, FontStyle.Bold),
                    new Rectangle(58, 0, 170, _roleChip.Height),
                    theme.OlivePrimary,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                );
            };

            _lblEmail = new Label
            {
                Text = config.EmailLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 178),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _emailBox = new RoundedPanel
            {
                Location = new Point(38, 200),
                Size = new Size(428, 42),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            _txtEmail = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(14, 12),
                Width = 400,
                Text = config.DefaultEmail
            };
            _emailBox.Controls.Add(_txtEmail);

            _lblPassword = new Label
            {
                Text = config.PasswordLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 262),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _passwordBox = new RoundedPanel
            {
                Location = new Point(38, 284),
                Size = new Size(428, 42),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            _txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                Location = new Point(14, 12),
                Width = 368,
                Text = config.DefaultPassword
            };

            _btnToggleEye = new Panel
            {
                Size = new Size(28, 24),
                Location = new Point(390, 9),
                BackColor = theme.InputFill,
                Cursor = Cursors.Hand
            };
            _btnToggleEye.Paint += (s, e) => DrawEyeIcon(e.Graphics, _txtPassword.UseSystemPasswordChar, theme.TextMuted);
            _btnToggleEye.Click += (s, e) =>
            {
                _txtPassword.UseSystemPasswordChar = !_txtPassword.UseSystemPasswordChar;
                _btnToggleEye.Invalidate();
            };

            _passwordBox.Controls.Add(_txtPassword);
            _passwordBox.Controls.Add(_btnToggleEye);

            _btnSubmit = new RoundedPanel
            {
                Location = new Point(38, 360),
                Size = new Size(428, 46),
                CornerRadius = 10,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            _lblSubmit = new Label
            {
                Text = config.LoginButtonText,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnSubmit.Controls.Add(_lblSubmit);
            _btnSubmit.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);
            _lblSubmit.Click += (s, e) => OnLoginClicked(_txtEmail.Text.Trim(), _txtPassword.Text);

            _rightPanel.Controls.AddRange(new Control[]
            {
                _cardLogo, brandPanel, _authToggleContainer,
                _lblRoleHeading, _roleChip,
                _lblEmail, _emailBox,
                _lblPassword, _passwordBox,
                _btnSubmit
            });

            _mainCard.Controls.Add(_leftPanel);
            _mainCard.Controls.Add(_rightPanel);

            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => CenterCard();

            Shown += (s, e) =>
            {
                _txtEmail.SelectionLength = 0;
                _txtEmail.SelectionStart = _txtEmail.Text.Length;
            };

            CenterCard();
            ResumeLayout(false);
        }

        private void CenterCard()
        {
            int contentTop = _topBar.Height;
            int contentHeight = ClientSize.Height - contentTop;
            _mainCard.Location = new Point(
                (ClientSize.Width - _mainCard.Width) / 2,
                contentTop + (contentHeight - _mainCard.Height) / 2
            );
            _topBar.BringToFront();
        }

        private static void DrawSmallShield(Graphics g, float cx, float cy, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.7f) { LineJoin = LineJoin.Round };
            var pts = new[]
            {
                new PointF(cx, cy - 7),
                new PointF(cx + 6, cy - 4),
                new PointF(cx + 5, cy + 2),
                new PointF(cx, cy + 7),
                new PointF(cx - 5, cy + 2),
                new PointF(cx - 6, cy - 4)
            };
            g.DrawPolygon(pen, pts);
        }

        private static void DrawEyeIcon(Graphics g, bool hidden, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.6f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            g.DrawArc(pen, 4, 6, 20, 14, 190, 160);
            g.DrawArc(pen, 4, 4, 20, 14, 10, 160);
            g.DrawEllipse(pen, 11, 9, 6, 6);
            if (!hidden)
            {
                g.DrawLine(pen, 6, 19, 22, 5);
            }
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, AdminLoginTheme theme)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var oliveBrush = new SolidBrush(Color.FromArgb(140, theme.DotOlive));
            using var amberBrush = new SolidBrush(Color.FromArgb(160, theme.DotAmber));

            int spacing = 48;
            for (int y = 72; y < bounds.Height; y += spacing)
            {
                for (int x = 16; x < bounds.Width; x += spacing)
                {
                    var brush = ((x / spacing) + (y / spacing)) % 2 == 0 ? oliveBrush : amberBrush;
                    g.FillEllipse(brush, x, y, 5, 5);
                }
            }

            using var pawBrushDark = new SolidBrush(Color.FromArgb(48, theme.OlivePrimary));
            using var pawBrushLight = new SolidBrush(Color.FromArgb(24, theme.OlivePrimary));

            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.19f, bounds.Height * 0.25f, 2.0f, -25f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.80f, bounds.Height * 0.22f, 2.4f, 35f);
            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.82f, bounds.Height * 0.84f, 2.1f, -20f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.10f, bounds.Height * 0.88f, 2.2f, 20f);
        }

        private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float scale, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.ScaleTransform(scale, scale);

            g.FillEllipse(brush, -26, -10, 52, 42);
            g.FillEllipse(brush, -32, -36, 17, 24);
            g.FillEllipse(brush, -13, -46, 17, 26);
            g.FillEllipse(brush, 8, -46, 17, 26);
            g.FillEllipse(brush, 25, -34, 17, 24);

            g.Restore(state);
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void LoadImageIfExists(PictureBox box, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            string fullPath = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppContext.BaseDirectory, path);

            if (File.Exists(fullPath))
            {
                using var temp = Image.FromFile(fullPath);
                box.Image = new Bitmap(temp);
            }
        }

        private class RoundedPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public int CornerRadius { get; set; } = 12;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color FillColor { get; set; } = Color.White;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BorderColor { get; set; } = Color.LightGray;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public float BorderThickness { get; set; } = 1f;

            public RoundedPanel()
            {
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(1, 1, Width - 2, Height - 2);
                using var path = CreateRoundedPath(rect, CornerRadius);
                using var fill = new SolidBrush(FillColor);
                e.Graphics.FillPath(fill, path);

                if (BorderThickness > 0)
                {
                    using var pen = new Pen(BorderColor, BorderThickness);
                    e.Graphics.DrawPath(pen, path);
                }

                base.OnPaint(e);
            }

            public static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
            {
                float d = radius * 2f;
                var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}

// ============================================================================
// 3. ADOPTER LOGIN & SIGN UP PORTAL
// ============================================================================
namespace PawHaven.UI.Auth
{
    public class AdopterLoginTheme
    {
        public Color OlivePrimary { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color OliveDarkBadge { get; set; } = ColorTranslator.FromHtml("#646B4B");
        public Color AmberAccent { get; set; } = ColorTranslator.FromHtml("#F59E0B");
        public Color AmberBorder { get; set; } = ColorTranslator.FromHtml("#F2D29B");
        public Color CreamBackground { get; set; } = ColorTranslator.FromHtml("#FCFBF7");
        public Color InputFill { get; set; } = ColorTranslator.FromHtml("#F3F0EA");
        public Color InputBorder { get; set; } = ColorTranslator.FromHtml("#E2DDD3");
        public Color CardSurface { get; set; } = Color.White;
        public Color TextDark { get; set; } = ColorTranslator.FromHtml("#4A4F3A");
        public Color TextMuted { get; set; } = ColorTranslator.FromHtml("#6E6E6E");
        public Color DotOlive { get; set; } = ColorTranslator.FromHtml("#747C57");
        public Color DotAmber { get; set; } = ColorTranslator.FromHtml("#E6B33E");
    }

    public class AdopterLoginConfig
    {
        public string WindowTitle { get; set; } = "PawHaven - Adopter Portal";
        public string AppTitle { get; set; } = "PawHaven";
        public string BrandPartOne { get; set; } = "Paw";
        public string BrandPartTwo { get; set; } = "Haven";
        public string BackButtonText { get; set; } = "← Back to Role Entry";
        public string ShelterBadgeText { get; set; } = "✦ Tagum City Animal Shelter";

        public string WelcomeTitle { get; set; } = "Welcome Back to\nPawHaven";
        public string WelcomeSubtitle { get; set; } =
            "Sign in to track your adoption applications.";
        public string RoleLabel { get; set; } = "ACCOUNT ROLE";
        public string RoleChipText { get; set; } = "♡ Adopter";
        public string EmailLabel { get; set; } = "Email Address";
        public string PasswordLabel { get; set; } = "Password";
        public string LoginPillText { get; set; } = "Login";
        public string LoginButtonText { get; set; } = "Login to PawHaven  →";

        public string SignUpWelcomeTitle { get; set; } = "Join Our Rescue\nCommunity";
        public string SignUpWelcomeSubtitle { get; set; } =
            "Create an adopter account to help connect with rescued dogs and cats with loving families";
        public string SignUpPillText { get; set; } = "Sign Up";
        public string SignUpButtonText { get; set; } = "Create Account & Continue  →";
        public string FirstNameLabel { get; set; } = "First Name";
        public string FirstNamePlaceholder { get; set; } = "e.g. Milo";
        public string LastNameLabel { get; set; } = "Last Name";
        public string LastNamePlaceholder { get; set; } = "e.g. Everyday";
        public string ContactLabel { get; set; } = "Contact Number";
        public string ContactPlaceholder { get; set; } = "09XX-XXX-XXXX";
        public string GenderLabel { get; set; } = "Gender";
        public string AddressLabel { get; set; } = "City/Address";
        public string AddressPlaceholder { get; set; } = "Tagum";

        public string LogoImagePath { get; set; } = "Assets/pawhaven_logo.png";
        public string PetsImagePath { get; set; } = "Assets/pets_cutout.png";

        public AdopterLoginTheme Theme { get; set; } = new AdopterLoginTheme();
    }

    public partial class AdopterLoginForm : Form
    {
        public event EventHandler? BackRequested;

        private readonly SqlAuthRepository _authRepo = new();
        private AdopterLoginConfig _config = null!;
        private bool _isSignUpMode;

        private Panel _topBar = null!;
        private PictureBox _headerLogo = null!;
        private Label _headerTitle = null!;
        private RoundedPanel _mainCard = null!;
        private RoundedPanel _leftPanel = null!;
        private RoundedPanel _btnBack = null!;
        private Label _lblBack = null!;
        private RoundedPanel _shelterBadge = null!;
        private Label _lblShelter = null!;
        private Label _lblWelcome = null!;
        private Label _lblWelcomeSecond = null!;
        private Label _lblSubtitle = null!;
        private PictureBox _petsOverlay = null!;

        private Panel _rightPanel = null!;
        private PictureBox _cardLogo = null!;
        private RoundedPanel _authToggleContainer = null!;
        private Label _lblRoleHeading = null!;
        private RoundedPanel _roleChip = null!;

        private Label _lblEmail = null!;
        private RoundedPanel _emailBox = null!;
        private TextBox _txtEmail = null!;
        private Label _lblPassword = null!;
        private RoundedPanel _passwordBox = null!;
        private TextBox _txtPassword = null!;
        private Panel _btnToggleEye = null!;
        private RoundedPanel _btnSubmit = null!;
        private Label _lblSubmit = null!;

        private Label _lblFirstName = null!;
        private RoundedPanel _firstNameBox = null!;
        private TextBox _txtFirstName = null!;
        private Label _lblLastName = null!;
        private RoundedPanel _lastNameBox = null!;
        private TextBox _txtLastName = null!;
        private Label _lblContact = null!;
        private RoundedPanel _contactBox = null!;
        private TextBox _txtContact = null!;
        private Label _lblGender = null!;
        private RoundedPanel _genderBox = null!;
        private ComboBox _cmbGender = null!;
        private Label _lblAddress = null!;
        private RoundedPanel _addressBox = null!;
        private TextBox _txtAddress = null!;

        public AdopterLoginForm() : this(new AdopterLoginConfig())
        {
        }

        public AdopterLoginForm(AdopterLoginConfig config)
        {
            BuildDesign(config);
        }

        private void OnBackClicked()
        {
            if (BackRequested != null)
            {
                BackRequested.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Close();
            }
        }

        private void OnLoginClicked(string email, string password)
        {
            UserSession.SelectedRole = "Adopter";
            var user = _authRepo.Login(email, password, "Adopter", out string err);
            if (user == null)
            {
                MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UserSession.CurrentUser = user;
            OpenAdopterBrowse();
        }

        private void OnSignUpClicked(string firstName, string lastName, string email, string contact, string address, string password)
        {
            UserSession.SelectedRole = "Adopter";
            var newUser = new User
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Gender = "Prefer not to say",
                ContactNumber = contact.Trim(),
                Address = address.Trim(),
                Email = email.Trim(),
                Password = password
            };
            bool ok = _authRepo.RegisterAdopter(newUser, out string err);
            if (!ok)
            {
                MessageBox.Show(err, "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = _authRepo.Login(email, password, "Adopter", out _);
            UserSession.CurrentUser = user;
            MessageBox.Show("Account created successfully! Welcome to PawHaven.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            OpenAdopterBrowse();
        }

        private void OpenAdopterBrowse()
        {
            var browse = new PawHaven.UI.AdopterPortal.AdopterBrowseForm();
            browse.FormClosed += (_, _) =>
            {
                if (browse.DidLogOut)
                {
                    OnBackClicked();
                }
                else
                {
                    Close();
                }
            };
            browse.Show();
            Hide();
        }

        private void BuildDesign(AdopterLoginConfig config)
        {
            _config = config;
            var theme = config.Theme;
            SuspendLayout();

            Text = config.WindowTitle;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1040, 740);
            MinimumSize = new Size(920, 660);
            BackColor = theme.CreamBackground;
            DoubleBuffered = true;
            ResizeRedraw = true;

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = theme.OlivePrimary
            };

            _headerLogo = new PictureBox
            {
                Size = new Size(34, 34),
                Location = new Point(18, 9),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_headerLogo, config.LogoImagePath);
            ApplyCircularClip(_headerLogo);

            _headerTitle = new Label
            {
                Text = config.AppTitle,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 14),
                UseMnemonic = false
            };

            _topBar.Controls.Add(_headerLogo);
            _topBar.Controls.Add(_headerTitle);

            _mainCard = new RoundedPanel
            {
                Size = new Size(820, 560),
                CornerRadius = 16,
                FillColor = theme.CardSurface,
                BorderColor = theme.AmberBorder,
                BorderThickness = 1.5f,
                BackColor = Color.Transparent
            };

            _leftPanel = new RoundedPanel
            {
                Location = new Point(2, 2),
                Size = new Size(310, 556),
                CornerRadius = 14,
                FillColor = theme.OlivePrimary,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _btnBack = new RoundedPanel
            {
                Location = new Point(22, 24),
                Size = new Size(156, 30),
                CornerRadius = 8,
                FillColor = theme.CreamBackground,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            _lblBack = new Label
            {
                Text = config.BackButtonText,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnBack.Controls.Add(_lblBack);
            _btnBack.Click += (s, e) => OnBackClicked();
            _lblBack.Click += (s, e) => OnBackClicked();

            _shelterBadge = new RoundedPanel
            {
                Location = new Point(22, 66),
                Size = new Size(216, 26),
                CornerRadius = 8,
                FillColor = theme.OliveDarkBadge,
                BorderThickness = 0,
                BackColor = Color.Transparent
            };

            _lblShelter = new Label
            {
                Text = config.ShelterBadgeText,
                ForeColor = theme.AmberAccent,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            _shelterBadge.Controls.Add(_lblShelter);

            _lblWelcome = new Label
            {
                Text = "Welcome Back to",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19.5F, FontStyle.Bold),
                Location = new Point(22, 110),
                Size = new Size(286, 42),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _lblWelcomeSecond = new Label
            {
                Text = "PawHaven",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19.5F, FontStyle.Bold),
                Location = new Point(22, 152),
                Size = new Size(286, 42),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _lblSubtitle = new Label
            {
                Text = config.WelcomeSubtitle,
                ForeColor = Color.FromArgb(238, 242, 230),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(22, 208),
                Size = new Size(266, 95),
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _petsOverlay = new PictureBox
            {
                Location = new Point(6, 315),
                Size = new Size(195, 235),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_petsOverlay, config.PetsImagePath);
            _petsOverlay.Visible = _petsOverlay.Image != null;

            _leftPanel.Controls.Add(_btnBack);
            _leftPanel.Controls.Add(_shelterBadge);
            _leftPanel.Controls.Add(_lblWelcome);
            _leftPanel.Controls.Add(_lblWelcomeSecond);
            _leftPanel.Controls.Add(_lblSubtitle);
            _leftPanel.Controls.Add(_petsOverlay);

            _rightPanel = new Panel
            {
                Location = new Point(314, 2),
                Size = new Size(504, 556),
                BackColor = Color.White
            };

            _cardLogo = new PictureBox
            {
                Location = new Point(38, 28),
                Size = new Size(46, 46),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            LoadImageIfExists(_cardLogo, config.LogoImagePath);
            ApplyCircularClip(_cardLogo);

            var brandPanel = new Panel
            {
                Size = new Size(190, 38),
                BackColor = Color.Transparent
            };
            brandPanel.Location = new Point(
                _cardLogo.Right + 10,
                _cardLogo.Top + (_cardLogo.Height - brandPanel.Height) / 2
            );
            brandPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using var brandFont = new Font("Segoe UI", 18F, FontStyle.Bold);

                TextRenderer.DrawText(
                    g, config.BrandPartOne, brandFont,
                    new Point(0, 2), theme.OlivePrimary,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );

                int pawWidth = TextRenderer.MeasureText(
                    g, config.BrandPartOne, brandFont,
                    Size.Empty, TextFormatFlags.NoPadding
                ).Width;

                TextRenderer.DrawText(
                    g, config.BrandPartTwo, brandFont,
                    new Point(pawWidth, 2), ColorTranslator.FromHtml("#B45309"),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                );
            };

            _authToggleContainer = new RoundedPanel
            {
                Size = new Size(156, 40),
                CornerRadius = 12,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            _authToggleContainer.Location = new Point(
                _rightPanel.Width - _authToggleContainer.Width - 36,
                _cardLogo.Top + (_cardLogo.Height - _authToggleContainer.Height) / 2
            );

            _authToggleContainer.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var loginRect = new RectangleF(4, 4, 70, 32);
                var signUpRect = new RectangleF(76, 4, 76, 32);
                var activeRect = _isSignUpMode ? signUpRect : loginRect;

                using var pillPath = RoundedPanel.CreateRoundedPath(activeRect, 9);
                using var pillBrush = new SolidBrush(theme.AmberAccent);
                g.FillPath(pillBrush, pillPath);

                using var font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
                TextRenderer.DrawText(
                    g, config.LoginPillText, font,
                    Rectangle.Round(loginRect),
                    _isSignUpMode ? theme.OlivePrimary : theme.TextDark,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );

                TextRenderer.DrawText(
                    g, config.SignUpPillText, font,
                    Rectangle.Round(signUpRect),
                    _isSignUpMode ? theme.TextDark : theme.OlivePrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                );
            };

            _authToggleContainer.MouseClick += (s, e) =>
            {
                bool clickedSignUp = e.X >= 75;
                if (clickedSignUp != _isSignUpMode)
                    SetAuthMode(clickedSignUp);
            };

            _lblRoleHeading = new Label
            {
                Text = config.RoleLabel,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(38, 92),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };

            _roleChip = new RoundedPanel
            {
                Location = new Point(38, 114),
                Size = new Size(192, 30),
                CornerRadius = 11,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _roleChip.Paint += (s, e) =>
            {
                DrawSmallHeart(e.Graphics, 44, 15, ColorTranslator.FromHtml("#B45309"));
                TextRenderer.DrawText(
                    e.Graphics,
                    config.RoleChipText.Replace("♡", "").Trim(),
                    new Font("Segoe UI", 9.2F, FontStyle.Bold),
                    new Rectangle(60, 0, 120, _roleChip.Height),
                    theme.OlivePrimary,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding
                );
            };

            _lblFirstName = CreateFieldLabel(config.FirstNameLabel, 38, 158, theme);
            (_firstNameBox, _txtFirstName) = CreateTextInput(38, 178, 206, 36, config.FirstNamePlaceholder, theme);

            _lblLastName = CreateFieldLabel(config.LastNameLabel, 260, 158, theme);
            (_lastNameBox, _txtLastName) = CreateTextInput(260, 178, 206, 36, config.LastNamePlaceholder, theme);

            _lblContact = CreateFieldLabel(config.ContactLabel, 38, 224, theme);
            (_contactBox, _txtContact) = CreateTextInput(38, 244, 206, 36, config.ContactPlaceholder, theme);

            _lblGender = CreateFieldLabel(config.GenderLabel, 260, 224, theme);
            _genderBox = new RoundedPanel
            {
                Location = new Point(260, 244),
                Size = new Size(206, 36),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _cmbGender = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(12, 7),
                Width = 182
            };
            _cmbGender.Items.AddRange(new object[] { "Female", "Male", "Prefer not to say" });
            _cmbGender.SelectedIndex = 0;
            _genderBox.Controls.Add(_cmbGender);

            _lblAddress = CreateFieldLabel(config.AddressLabel, 38, 290, theme);
            (_addressBox, _txtAddress) = CreateTextInput(38, 310, 428, 36, config.AddressPlaceholder, theme);

            _lblEmail = CreateFieldLabel(config.EmailLabel, 38, 192, theme);
            (_emailBox, _txtEmail) = CreateTextInput(38, 218, 428, 38, "", theme);

            _lblPassword = CreateFieldLabel(config.PasswordLabel, 38, 282, theme);
            _passwordBox = new RoundedPanel
            {
                Location = new Point(38, 308),
                Size = new Size(428, 38),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };
            _txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                Location = new Point(14, 10),
                Width = 368
            };
            _btnToggleEye = new Panel
            {
                Size = new Size(28, 24),
                Location = new Point(390, 7),
                BackColor = theme.InputFill,
                Cursor = Cursors.Hand
            };
            _btnToggleEye.Paint += (s, e) => DrawEyeIcon(e.Graphics, _txtPassword.UseSystemPasswordChar, theme.TextMuted);
            _btnToggleEye.Click += (s, e) =>
            {
                _txtPassword.UseSystemPasswordChar = !_txtPassword.UseSystemPasswordChar;
                _btnToggleEye.Invalidate();
            };
            _passwordBox.Controls.Add(_txtPassword);
            _passwordBox.Controls.Add(_btnToggleEye);

            _btnSubmit = new RoundedPanel
            {
                Location = new Point(38, 488),
                Size = new Size(428, 44),
                CornerRadius = 10,
                FillColor = theme.AmberAccent,
                BorderThickness = 0,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            _lblSubmit = new Label
            {
                Text = config.LoginButtonText,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            _btnSubmit.Controls.Add(_lblSubmit);
            _btnSubmit.Click += (s, e) => HandleSubmit();
            _lblSubmit.Click += (s, e) => HandleSubmit();

            _rightPanel.Controls.AddRange(new Control[]
            {
                _cardLogo, brandPanel, _authToggleContainer,
                _lblRoleHeading, _roleChip,
                _lblFirstName, _firstNameBox, _lblLastName, _lastNameBox,
                _lblContact, _contactBox, _lblGender, _genderBox,
                _lblAddress, _addressBox,
                _lblEmail, _emailBox,
                _lblPassword, _passwordBox,
                _btnSubmit
            });

            _mainCard.Controls.Add(_leftPanel);
            _mainCard.Controls.Add(_rightPanel);

            Controls.Add(_mainCard);
            Controls.Add(_topBar);

            Paint += (s, e) => DrawDottedBackground(e.Graphics, ClientRectangle, theme);
            Resize += (s, e) => CenterCard();

            SetAuthMode(false);
            CenterCard();
            ResumeLayout(false);
        }

        private void SetAuthMode(bool signUp)
        {
            _isSignUpMode = signUp;

            if (signUp)
            {
                _lblWelcome.Text = "Join Our Rescue";
                _lblWelcomeSecond.Text = "Community";
                _lblSubtitle.Text = _config.SignUpWelcomeSubtitle;
                _lblSubmit.Text = _config.SignUpButtonText;

                _mainCard.Height = 560;
                _leftPanel.Height = 556;
                _rightPanel.Height = 556;
                _petsOverlay.Top = 315;

                _lblEmail.Location = new Point(38, 356);
                _emailBox.Location = new Point(38, 376);
                _lblPassword.Location = new Point(38, 422);
                _passwordBox.Location = new Point(38, 442);
                _btnSubmit.Location = new Point(38, 494);
            }
            else
            {
                _lblWelcome.Text = "Welcome Back to";
                _lblWelcomeSecond.Text = "PawHaven";
                _lblSubtitle.Text = _config.WelcomeSubtitle;
                _lblSubmit.Text = _config.LoginButtonText;

                _mainCard.Height = 490;
                _leftPanel.Height = 486;
                _rightPanel.Height = 486;
                _petsOverlay.Top = 285;

                _lblEmail.Location = new Point(38, 178);
                _emailBox.Location = new Point(38, 200);
                _lblPassword.Location = new Point(38, 260);
                _passwordBox.Location = new Point(38, 282);
                _btnSubmit.Location = new Point(38, 360);
            }

            _lblFirstName.Visible = _firstNameBox.Visible = signUp;
            _lblLastName.Visible = _lastNameBox.Visible = signUp;
            _lblContact.Visible = _contactBox.Visible = signUp;
            _lblGender.Visible = _genderBox.Visible = signUp;
            _lblAddress.Visible = _addressBox.Visible = signUp;

            _authToggleContainer.Invalidate();
            CenterCard();
        }

        private void HandleSubmit()
        {
            if (_isSignUpMode)
            {
                var missing = new List<string>();
                if (string.IsNullOrWhiteSpace(_txtFirstName.Text)) missing.Add("First Name");
                if (string.IsNullOrWhiteSpace(_txtLastName.Text)) missing.Add("Last Name");
                if (string.IsNullOrWhiteSpace(_txtContact.Text)) missing.Add("Contact Number");
                if (string.IsNullOrWhiteSpace(_txtAddress.Text)) missing.Add("City/Address");
                if (string.IsNullOrWhiteSpace(_txtEmail.Text)) missing.Add("Email Address");
                if (_txtPassword.Text.Length < 6) missing.Add("Password (min 6 chars)");

                if (missing.Count > 0)
                {
                    MessageBox.Show(
                        "Please complete: " + string.Join(", ", missing),
                        "PawHaven",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                var newUser = new User
                {
                    FirstName = _txtFirstName.Text.Trim(),
                    LastName = _txtLastName.Text.Trim(),
                    Gender = _cmbGender.SelectedItem?.ToString() ?? "Prefer not to say",
                    ContactNumber = _txtContact.Text.Trim(),
                    Address = _txtAddress.Text.Trim(),
                    Email = _txtEmail.Text.Trim(),
                    Password = _txtPassword.Text
                };

                if (_authRepo.RegisterAdopter(newUser, out string err))
                {
                    ShowAccountCreatedConfirmation();
                }
                else
                {
                    MessageBox.Show(err, "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                UserSession.SelectedRole = "Adopter";
                var user = _authRepo.Login(_txtEmail.Text.Trim(), _txtPassword.Text, UserSession.SelectedRole, out string err);
                if (user == null)
                {
                    MessageBox.Show(err, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UserSession.CurrentUser = user;
                OpenAdopterBrowse();
            }
        }

        private void ShowAccountCreatedConfirmation()
        {
            var theme = _config.Theme;
            using var confirmation = new Form
            {
                Text = "Account Created",
                Size = new Size(430, 154),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = theme.CardSurface
            };
            ApplyRoundedRegion(confirmation, 14);
            confirmation.Paint += (_, e) =>
                DrawRoundedBorder(e.Graphics, confirmation.ClientRectangle, 14, theme.AmberBorder, 1);

            confirmation.Controls.Add(new Label
            {
                Text = "PAWHAVEN ACCOUNT",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = theme.AmberAccent,
                Location = new Point(24, 16),
                AutoSize = true
            });
            confirmation.Controls.Add(new Label
            {
                Text = "Account created successfully",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = theme.TextDark,
                Location = new Point(24, 38),
                AutoSize = true
            });
            confirmation.Controls.Add(new Label
            {
                Text = "Your adopter account is ready. You can now browse pets\nand apply to adopt.",
                Font = new Font("Segoe UI", 7.4f),
                ForeColor = Color.DimGray,
                Location = new Point(24, 72),
                Size = new Size(342, 42),
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft,
                UseCompatibleTextRendering = true
            });

            var btnContinue = new Panel
            {
                Location = new Point(264, 114),
                Size = new Size(150, 26),
                BackColor = theme.OlivePrimary,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(btnContinue, 10);

            var lblContinue = new Label
            {
                Text = "Continue to PawHaven",
                Font = new Font("Segoe UI", 6.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = theme.OlivePrimary,
                AutoSize = false,
                Size = new Size(150, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblContinue.Location = new Point(0, 0);
            btnContinue.Controls.Add(lblContinue);

            EventHandler continueHandler = (_, _) =>
            {
                confirmation.Close();
                OpenAdopterBrowse();
            };
            btnContinue.Click += continueHandler;
            lblContinue.Click += continueHandler;
            confirmation.Controls.Add(btnContinue);
            confirmation.ShowDialog(this);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            using var path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        private static void DrawRoundedBorder(Graphics g, Rectangle bounds, int radius, Color color, float width)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var path = CreateRoundedPath(rect, radius);
            using var pen = new Pen(color, width);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Label CreateFieldLabel(string text, int x, int y, AdopterLoginTheme theme)
        {
            return new Label
            {
                Text = text,
                ForeColor = theme.OlivePrimary,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
        }

        private static (RoundedPanel box, TextBox txt) CreateTextInput(
            int x, int y, int width, int height, string placeholder, AdopterLoginTheme theme)
        {
            var box = new RoundedPanel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                CornerRadius = 10,
                FillColor = theme.InputFill,
                BorderColor = theme.InputBorder,
                BorderThickness = 1f,
                BackColor = Color.Transparent
            };

            var txt = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = theme.InputFill,
                ForeColor = theme.TextDark,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                Location = new Point(14, (height - 18) / 2),
                Width = width - 28,
                PlaceholderText = placeholder
            };
            box.Controls.Add(txt);
            return (box, txt);
        }

        private void CenterCard()
        {
            int contentTop = _topBar.Height;
            int contentHeight = ClientSize.Height - contentTop;
            _mainCard.Location = new Point(
                (ClientSize.Width - _mainCard.Width) / 2,
                contentTop + (contentHeight - _mainCard.Height) / 2
            );
            _topBar.BringToFront();
        }

        private static void DrawSmallHeart(Graphics g, float cx, float cy, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.8f) { LineJoin = LineJoin.Round };
            var pts = new[]
            {
                new PointF(cx, cy + 6),
                new PointF(cx - 7, cy - 1),
                new PointF(cx - 4, cy - 6),
                new PointF(cx, cy - 3),
                new PointF(cx + 4, cy - 6),
                new PointF(cx + 7, cy - 1)
            };
            g.DrawClosedCurve(pen, pts, 0.25f, FillMode.Winding);
        }

        private static void DrawEyeIcon(Graphics g, bool hidden, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, 1.6f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            g.DrawArc(pen, 4, 6, 20, 14, 190, 160);
            g.DrawArc(pen, 4, 4, 20, 14, 10, 160);
            g.DrawEllipse(pen, 11, 9, 6, 6);
            if (!hidden)
            {
                g.DrawLine(pen, 6, 19, 22, 5);
            }
        }

        private static void DrawDottedBackground(Graphics g, Rectangle bounds, AdopterLoginTheme theme)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var oliveBrush = new SolidBrush(Color.FromArgb(140, theme.DotOlive));
            using var amberBrush = new SolidBrush(Color.FromArgb(160, theme.DotAmber));

            int spacing = 48;
            for (int y = 72; y < bounds.Height; y += spacing)
            {
                for (int x = 16; x < bounds.Width; x += spacing)
                {
                    var brush = ((x / spacing) + (y / spacing)) % 2 == 0 ? oliveBrush : amberBrush;
                    g.FillEllipse(brush, x, y, 5, 5);
                }
            }

            using var pawBrushDark = new SolidBrush(Color.FromArgb(48, theme.OlivePrimary));
            using var pawBrushLight = new SolidBrush(Color.FromArgb(24, theme.OlivePrimary));

            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.19f, bounds.Height * 0.25f, 2.0f, -25f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.80f, bounds.Height * 0.22f, 2.4f, 35f);
            DrawPawPrint(g, pawBrushDark, bounds.Width * 0.82f, bounds.Height * 0.84f, 2.1f, -20f);
            DrawPawPrint(g, pawBrushLight, bounds.Width * 0.10f, bounds.Height * 0.88f, 2.2f, 20f);
        }

        private static void DrawPawPrint(Graphics g, Brush brush, float cx, float cy, float scale, float angle)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.ScaleTransform(scale, scale);

            g.FillEllipse(brush, -26, -10, 52, 42);
            g.FillEllipse(brush, -32, -36, 17, 24);
            g.FillEllipse(brush, -13, -46, 17, 26);
            g.FillEllipse(brush, 8, -46, 17, 26);
            g.FillEllipse(brush, 25, -34, 17, 24);

            g.Restore(state);
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void LoadImageIfExists(PictureBox box, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            string fullPath = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppContext.BaseDirectory, path);

            if (File.Exists(fullPath))
            {
                using var temp = Image.FromFile(fullPath);
                box.Image = new Bitmap(temp);
            }
        }

        private class RoundedPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public int CornerRadius { get; set; } = 12;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color FillColor { get; set; } = Color.White;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BorderColor { get; set; } = Color.LightGray;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public float BorderThickness { get; set; } = 1f;

            public RoundedPanel()
            {
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(1, 1, Width - 2, Height - 2);
                using var path = CreateRoundedPath(rect, CornerRadius);
                using var fill = new SolidBrush(FillColor);
                e.Graphics.FillPath(fill, path);

                if (BorderThickness > 0)
                {
                    using var pen = new Pen(BorderColor, BorderThickness);
                    e.Graphics.DrawPath(pen, path);
                }

                base.OnPaint(e);
            }

            public static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
            {
                float d = radius * 2f;
                var path = new GraphicsPath();
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}

// ============================================================================
// 4. ADOPTER BROWSE PORTAL
// ============================================================================
namespace PawHaven.UI.AdopterPortal
{
    public partial class AdopterBrowseForm : Form
    {
        private readonly ShelterManager _manager = new();
        private bool _loggedOut;

        private string _speciesFilter = "All";
        private string _searchText = "";
        private bool _availableOnly = false;
        private bool _showingRequests = false;

        private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
        private static readonly Color OliveDark = ColorTranslator.FromHtml("#626847");
        private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
        private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
        private static readonly Color CardHeaderCream = ColorTranslator.FromHtml("#F9EBD0");
        private static readonly Color InputBg = ColorTranslator.FromHtml("#F3EFE6");
        private static readonly Color BorderWarm = ColorTranslator.FromHtml("#E2DDD0");
        private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
        private static readonly Color TulipGold = ColorTranslator.FromHtml("#E2B231");
        private static readonly Color GreenLeaf = ColorTranslator.FromHtml("#48700D");
        private static readonly Color GreenPillBg = ColorTranslator.FromHtml("#E3EED6");
        private static readonly Color AmberPillBg = ColorTranslator.FromHtml("#FBE7C6");
        private static readonly Color AmberText = ColorTranslator.FromHtml("#BC6402");
        private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

        private Panel _topBar = null!;
        private Panel _contentHost = null!;
        private FlowLayoutPanel? _currentGalleryFlow;

        public bool DidLogOut => _loggedOut;

        public AdopterBrowseForm()
        {
            BuildDesign();
            ShowGalleryView();
        }

        private List<Adoption> GetAdoptionsForCurrentUser()
        {
            var all = _manager.GetAllAdoptions();
            var current = UserSession.CurrentUser;
            if (current == null) return new List<Adoption>();

            return all.Where(trx =>
                !string.IsNullOrWhiteSpace(trx.UserId)
                    ? string.Equals(trx.UserId, current.UserId, StringComparison.OrdinalIgnoreCase)
                    : string.Equals(trx.AdopterName.Trim(), current.FullName.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void LogoutToHome()
        {
            var confirm = MessageBox.Show(
                "Do you want to log out and return to the home page?",
                "Log Out — PawHaven",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _loggedOut = true;
            UserSession.Clear();
            Close();
        }

        private static string FormatAnimalAge(Animal pet, bool shortForm = false)
        {
            if (string.Equals(pet.AgeUnit, "Months", StringComparison.OrdinalIgnoreCase))
            {
                string label = shortForm ? (pet.Age == 1 ? "mo" : "mos") : (pet.Age == 1 ? "month" : "months");
                return $"{pet.Age} {label}";
            }

            string yrLabel = shortForm ? (pet.Age == 1 ? "yr" : "yrs") : (pet.Age == 1 ? "year" : "years");
            return $"{pet.Age} {yrLabel}";
        }

        private void ShowGalleryView()
        {
            _showingRequests = false;
            RenderGallery();
        }

        private void ShowRequestsView()
        {
            _showingRequests = true;
            RenderRequests();
        }

        private void ShowApplicationSubmittedView()
        {
            _contentHost.Controls.Clear();

            var card = new Panel
            {
                Location = new Point((_contentHost.ClientSize.Width - 470) / 2, 80),
                Size = new Size(470, 170),
                BackColor = CardBg
            };
            ApplyRoundedRegion(card, 14);
            card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 14, BorderWarm, 1);

            card.Controls.Add(new Label
            {
                Text = "Application submitted",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(32, 24),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = "Your application is pending shelter review.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.DimGray,
                Location = new Point(32, 61),
                AutoSize = true
            });

            var btnRequests = new Button
            {
                Text = "View adoption requests",
                Location = new Point(32, 108),
                Size = new Size(190, 38),
                BackColor = Orange,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRequests.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnRequests, 10);
            btnRequests.Click += (_, _) => ShowRequestsView();

            var btnGallery = new Button
            {
                Text = "← Back to Pet Gallery",
                Location = new Point(232, 108),
                Size = new Size(206, 38),
                BackColor = CardBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGallery.FlatAppearance.BorderColor = BorderWarm;
            btnGallery.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnGallery, 10);
            btnGallery.Click += (_, _) => ShowGalleryView();

            card.Controls.AddRange(new Control[] { btnRequests, btnGallery });
            _contentHost.Controls.Add(card);
            card.BringToFront();
        }

        private void ShowAdoptionApplication(Animal? preselected)
        {
            var available = _manager.GetAllAnimals().Where(a => a.IsAvailable()).ToList();
            if (available.Count == 0)
            {
                MessageBox.Show("There are currently no available pets.", "PawHaven",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Animal selected = preselected != null && available.Any(a => a.AnimalId == preselected.AnimalId)
                ? preselected
                : available[0];

            var currentUser = UserSession.CurrentUser;
            if (currentUser != null &&
                _manager.HasAdoptionRequest(currentUser.UserId, selected.AnimalId))
            {
                MessageBox.Show(
                    "You have already submitted an adoption request for this pet.",
                    "Request Already Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var modal = new Form
            {
                Text = "Adoption Application",
                Size = new Size(520, 620),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = CardBg
            };
            ApplyRoundedRegion(modal, 16);
            modal.Paint += (_, e) => DrawRoundedBorder(e.Graphics, modal.ClientRectangle, 16, BorderWarm, 1);

            var header = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(modal.Width, 54),
                BackColor = Olive
            };
            header.Controls.Add(new Label
            {
                Text = "ADOPTION APPLICATION",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TulipGold,
                Location = new Point(24, 17),
                AutoSize = true
            });

            var btnCloseX = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Olive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(34, 34),
                Location = new Point(modal.Width - 42, 10),
                Cursor = Cursors.Hand
            };
            btnCloseX.FlatAppearance.BorderSize = 0;
            btnCloseX.Click += (_, _) => modal.Close();
            header.Controls.Add(btnCloseX);

            modal.Controls.Add(new Label
            {
                Text = $"Adopt {selected.Name} ({selected.GetAnimalType()})",
                Font = new Font("Segoe UI", 15.5f, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(24, 72),
                AutoSize = true
            });

            var petSummary = new Panel
            {
                Location = new Point(24, 104),
                Size = new Size(472, 84),
                BackColor = InputBg
            };
            ApplyRoundedRegion(petSummary, 12);

            var photoBox = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(64, 64),
                BackColor = CardHeaderCream
            };
            ApplyRoundedRegion(photoBox, 10);

            var rawPhoto = TryLoadPetBitmap(selected.PhotoPath);
            if (rawPhoto != null)
            {
                var cropped = CropToCover(rawPhoto, photoBox.Width, photoBox.Height);
                rawPhoto.Dispose();
                var pic = new PictureBox
                {
                    Image = cropped,
                    SizeMode = PictureBoxSizeMode.Normal,
                    Location = new Point(0, 0),
                    Size = photoBox.Size
                };
                pic.Disposed += (_, _) => cropped.Dispose();
                photoBox.Controls.Add(pic);
            }
            else
            {
                photoBox.Controls.Add(new Label
                {
                    Text = selected is Dog ? "🐕" : "🐈",
                    Font = new Font("Segoe UI Emoji", 30),
                    Location = new Point(13, 10),
                    AutoSize = true
                });
            }

            petSummary.Controls.Add(photoBox);
            petSummary.Controls.Add(new Label
            {
                Text = $"{selected.Name} • {selected.AnimalId}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(86, 16),
                AutoSize = true
            });
            petSummary.Controls.Add(new Label
            {
                Text = $"{selected.GetAnimalType()} • {selected.Breed}",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.DimGray,
                Location = new Point(86, 43),
                AutoSize = true
            });

            TextBox CreateField(string labelText, int top, int height, bool multiline = false)
            {
                modal.Controls.Add(new Label
                {
                    Text = labelText,
                    Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(24, top),
                    AutoSize = true
                });

                var fieldBox = new Panel
                {
                    Location = new Point(24, top + 22),
                    Size = new Size(472, height),
                    BackColor = InputBg
                };
                ApplyRoundedRegion(fieldBox, 10);

                var txt = new TextBox
                {
                    Location = new Point(10, 7),
                    Size = new Size(fieldBox.Width - 20, height - 14),
                    BackColor = InputBg,
                    ForeColor = DarkText,
                    BorderStyle = BorderStyle.None,
                    Font = new Font("Segoe UI", 9.5f),
                    Multiline = multiline
                };
                fieldBox.Controls.Add(txt);
                modal.Controls.Add(fieldBox);
                return txt;
            }

            var current = currentUser;
            var txtName = CreateField("Adopter Full Name *", 204, 36);
            txtName.Text = current?.FullName ?? "";
            var txtPhone = CreateField("Contact Number *", 270, 36);
            txtPhone.Text = current?.ContactNumber ?? "";
            var txtAddress = CreateField("Home Address *", 336, 36);
            txtAddress.Text = current?.Address ?? "";
            var txtNotes = CreateField("Home Environment / Care Notes (Optional)", 402, 72, multiline: true);

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(24, 548),
                Size = new Size(130, 42),
                BackColor = InputBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnCancel, 10);
            btnCancel.Click += (_, _) => modal.Close();

            var btnSubmit = new Button
            {
                Text = "♡  Submit Application",
                Location = new Point(164, 548),
                Size = new Size(332, 42),
                BackColor = Orange,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnSubmit, 10);
            btnSubmit.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Please complete all required fields.", "PawHaven",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var adopter = new Adopter
                {
                    UserId = current?.UserId,
                    FullName = txtName.Text.Trim(),
                    ContactNumber = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                try
                {
                    _manager.SubmitAdoptionApplication(
                        selected.AnimalId, adopter, txtNotes.Text.Trim());
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Request Already Submitted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                modal.Close();
                ShowApplicationSubmittedView();
            };

            modal.Controls.AddRange(new Control[]
            {
                header, petSummary, btnCancel, btnSubmit
            });
            modal.ShowDialog(this);
        }

        private static Bitmap? TryLoadPetBitmap(string? photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath) || !File.Exists(photoPath))
                return null;

            try
            {
                using var stream = File.OpenRead(photoPath);
                using var img = Image.FromStream(stream);
                return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }

        private static Bitmap CropToCover(Bitmap source, int targetWidth, int targetHeight)
        {
            var result = new Bitmap(targetWidth, targetHeight);
            using var g = Graphics.FromImage(result);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scale = Math.Max((float)targetWidth / source.Width, (float)targetHeight / source.Height);
            float scaledW = source.Width * scale;
            float scaledH = source.Height * scale;
            float offsetX = (targetWidth - scaledW) / 2f;
            float offsetY = (targetHeight - scaledH) / 2f;

            g.DrawImage(source, offsetX, offsetY, scaledW, scaledH);
            return result;
        }

        private void BuildDesign()
        {
            Text = $"PawHaven - Animal Shelter Management System ({UserSession.CurrentUser?.FullName})";
            Size = new Size(1280, 800);
            MinimumSize = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = CreamBg;
            DoubleBuffered = true;

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Width = ClientSize.Width,
                BackColor = Olive
            };

            var topLogo = BrandLogo.CreatePictureBox(new Point(12, 7), new Size(42, 42));
            ApplyCircularClip(topLogo);

            var lblBrand = new Label
            {
                Text = "PawHaven",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(60, 6)
            };

            var lblSub = new Label
            {
                Text = "Animal Shelter Management System",
                Font = new Font("Segoe UI", 8f),
                ForeColor = ColorTranslator.FromHtml("#E6E8DE"),
                AutoSize = true,
                Location = new Point(61, 30)
            };

            var btnLogout = new Button
            {
                Text = "Log out",
                Size = new Size(106, 32),
                Location = new Point(_topBar.Width - 126, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnLogout, 10);
            btnLogout.Click += (_, _) => LogoutToHome();

            _topBar.Controls.AddRange(new Control[] { topLogo, lblBrand, lblSub, btnLogout });

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CreamBg,
                AutoScroll = true,
                HorizontalScroll = { Enabled = false, Visible = false },
                Padding = new Padding(22)
            };

            Controls.Add(_contentHost);
            Controls.Add(_topBar);
        }

        private Panel BuildHero(int totalPets, int myRequestCount)
        {
            var hero = new Panel
            {
                Location = new Point(36, 18),
                Size = new Size(1170, 148),
                BackColor = Olive
            };
            ApplyRoundedRegion(hero, 18);

            var emblem = BrandLogo.CreatePictureBox(new Point(28, 27), new Size(94, 94));
            ApplyCircularClip(emblem);

            var pillPortal = new Label
            {
                Text = "🐾  Adopter Portal",
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                ForeColor = DarkText,
                BackColor = TulipGold,
                Location = new Point(142, 22),
                Size = new Size(134, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillPortal, 12);

            var lblTitle = new Label
            {
                Text = "Find Your New Best Friend",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(138, 49),
                AutoSize = true
            };

            var lblSub = new Label
            {
                Text = "Every rescued dog and cat at PawHaven Animal Shelter — Tagum City is\nvaccinated, cared for, and ready for a loving family.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = ColorTranslator.FromHtml("#EAECE2"),
                Location = new Point(142, 92),
                Size = new Size(560, 42)
            };

            var switchContainer = new Panel
            {
                Location = new Point(820, 50),
                Size = new Size(320, 46),
                BackColor = OliveDark
            };
            ApplyRoundedRegion(switchContainer, 16);

            var btnBrowseTab = new Button
            {
                Text = $"Browse Pets ({totalPets})",
                Location = new Point(5, 5),
                Size = new Size(140, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = !_showingRequests ? Orange : OliveDark,
                ForeColor = !_showingRequests ? DarkText : Color.White,
                Cursor = Cursors.Hand
            };
            btnBrowseTab.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnBrowseTab, 12);
            btnBrowseTab.Click += (_, _) => ShowGalleryView();

            var btnReqTab = new Button
            {
                Text = "Adoption Requests",
                Location = new Point(149, 5),
                Size = new Size(166, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = _showingRequests ? Orange : OliveDark,
                ForeColor = _showingRequests ? DarkText : Color.White,
                Cursor = Cursors.Hand
            };
            btnReqTab.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnReqTab, 12);
            btnReqTab.Click += (_, _) => ShowRequestsView();

            switchContainer.Controls.AddRange(new Control[] { btnBrowseTab, btnReqTab });
            hero.Controls.AddRange(new Control[] { emblem, pillPortal, lblTitle, lblSub, switchContainer });
            return hero;
        }

        private void RenderGallery()
        {
            _contentHost.Controls.Clear();
            var allAnimals = _manager.GetAllAnimals();
            int totalCount = allAnimals.Count;
            int dogCount = allAnimals.Count(a => a is Dog);
            int catCount = allAnimals.Count(a => a is Cat);
            int myReqCount = GetAdoptionsForCurrentUser().Count;

            var hero = BuildHero(totalCount, myReqCount);

            var cardAll = BuildFilterCard(
                "ALL RESCUES", "Dogs & Cats", $"{totalCount} pets to browse", "🐾",
                new Point(36, 182), _speciesFilter == "All",
                () => { _speciesFilter = "All"; RenderGallery(); });

            var cardDogs = BuildFilterCard(
                "DOGS SECTION", "Adopt a Dog", $"{dogCount} dogs to browse", "🐕",
                new Point(434, 182), _speciesFilter == "Dog",
                () => { _speciesFilter = "Dog"; RenderGallery(); });

            var cardCats = BuildFilterCard(
                "CATS SECTION", "Adopt a Cat", $"{catCount} cats to browse", "🐈",
                new Point(832, 182), _speciesFilter == "Cat",
                () => { _speciesFilter = "Cat"; RenderGallery(); });

            var searchBarBox = new Panel
            {
                Location = new Point(36, 286),
                Size = new Size(1170, 56),
                BackColor = CardBg
            };
            ApplyRoundedRegion(searchBarBox, 16);
            searchBarBox.Paint += (_, e) => DrawRoundedBorder(e.Graphics, searchBarBox.ClientRectangle, 16, BorderWarm, 1);

            var inputWrap = new Panel
            {
                Location = new Point(14, 9),
                Size = new Size(985, 38),
                BackColor = Color.White
            };
            ApplyRoundedRegion(inputWrap, 18);
            inputWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, inputWrap.ClientRectangle, 18, BorderWarm, 1);

            var lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI Emoji", 10),
                ForeColor = Color.Gray,
                Location = new Point(12, 9),
                AutoSize = true
            };

            var txtSearch = new TextBox
            {
                Text = _searchText,
                PlaceholderText = "Search by name, breed, size (Small/Medium/Large), or coat color...",
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9.8f),
                Location = new Point(44, 9),
                Width = 925
            };
            inputWrap.Controls.AddRange(new Control[] { lblSearchIcon, txtSearch });

            var availWrap = new Panel
            {
                Location = new Point(1012, 9),
                Size = new Size(144, 38),
                BackColor = Color.White
            };
            ApplyRoundedRegion(availWrap, 18);
            availWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, availWrap.ClientRectangle, 18, BorderWarm, 1);

            var chkAvailable = new CheckBox
            {
                Text = "Available Only",
                Checked = _availableOnly,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 9),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            availWrap.Controls.Add(chkAvailable);

            searchBarBox.Controls.AddRange(new Control[] { inputWrap, availWrap });

            var lblJump = new Label
            {
                Text = "Jump to more pets ↓",
                Font = new Font("Segoe UI", 8.8f, FontStyle.Underline | FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(1040, 348),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblJump.Click += (_, _) =>
            {
                if (_currentGalleryFlow != null && _currentGalleryFlow.Controls.Count > 3)
                {
                    _contentHost.ScrollControlIntoView(_currentGalleryFlow.Controls[3]);
                }
            };

            var galleryFlow = new FlowLayoutPanel
            {
                Location = new Point(36, 374),
                Size = new Size(1190, 520),
                BackColor = CreamBg,
                WrapContents = true,
                AutoScroll = false
            };
            _currentGalleryFlow = galleryFlow;

            void RenderPetCards()
            {
                galleryFlow.Controls.Clear();
                AnimalStatus? statusFilter = _availableOnly ? AnimalStatus.Available : null;
                var pets = _manager.SearchAnimals(txtSearch.Text, _speciesFilter, statusFilter);

                var requestedAnimalIds = GetAdoptionsForCurrentUser()
                    .Select(t => t.AnimalId)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                if (_availableOnly)
                    pets = pets.Where(p => !requestedAnimalIds.Contains(p.AnimalId)).ToList();

                int rows = Math.Max(1, (int)Math.Ceiling(pets.Count / 3.0));
                galleryFlow.Height = rows * 378 + 20;

                foreach (var pet in pets)
                {
                    galleryFlow.Controls.Add(BuildPetCard(
                        pet,
                        requestedAnimalIds.Contains(pet.AnimalId)));
                }

                if (pets.Count == 0)
                {
                    galleryFlow.Controls.Add(new Label
                    {
                        Text = "No shelter pets match your current filter.",
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        ForeColor = Color.DimGray,
                        Padding = new Padding(12, 20, 0, 0),
                        AutoSize = true
                    });
                }
            }

            txtSearch.TextChanged += (_, _) =>
            {
                _searchText = txtSearch.Text;
                RenderPetCards();
            };
            chkAvailable.CheckedChanged += (_, _) =>
            {
                _availableOnly = chkAvailable.Checked;
                RenderPetCards();
            };

            RenderPetCards();
            _contentHost.Controls.AddRange(new Control[]
            {
                hero, cardAll, cardDogs, cardCats, searchBarBox, lblJump, galleryFlow
            });
        }

        private Panel BuildFilterCard(string eyebrow, string title, string sub, string icon, Point loc, bool active, Action onClick)
        {
            var card = new Panel
            {
                Location = loc,
                Size = new Size(374, 86),
                BackColor = active ? ColorTranslator.FromHtml("#FFFBF2") : CardBg,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(card, 16);
            card.Paint += (_, e) => DrawRoundedBorder(
                e.Graphics, card.ClientRectangle, 16,
                active ? Orange : BorderWarm, active ? 2 : 1);

            var lblEyebrow = new Label
            {
                Text = eyebrow,
                Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
                ForeColor = AmberText,
                Location = new Point(18, 12),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 30),
                AutoSize = true,
                UseMnemonic = false,
                Cursor = Cursors.Hand
            };
            var lblSub = new Label
            {
                Text = sub,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.DimGray,
                Location = new Point(18, 56),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 20),
                Location = new Point(304, 22),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            card.Click += (_, _) => onClick();
            foreach (Control c in new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon })
                c.Click += (_, _) => onClick();

            card.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon });
            return card;
        }

        private Panel BuildPetCard(Animal pet, bool alreadyRequested)
        {
            var card = new Panel
            {
                Size = new Size(374, 356),
                Margin = new Padding(0, 0, 22, 22),
                BackColor = CardBg
            };
            ApplyRoundedRegion(card, 16);
            card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 16, BorderWarm, 1);

            var topVisual = new Panel
            {
                Location = new Point(1, 1),
                Size = new Size(372, 134),
                BackColor = CardHeaderCream
            };

            bool isAvail = pet.Status == AnimalStatus.Available;
            bool isCare = pet.Status == AnimalStatus.UnderCare;

            string statusLabel = isAvail ? "• Available" : isCare ? "• Under Care" : "• Adopted";
            Color statusBg = isAvail ? GreenPillBg : isCare ? AmberPillBg : ColorTranslator.FromHtml("#E6E4DC");
            Color statusFg = isAvail ? GreenLeaf : isCare ? AmberText : Color.DimGray;

            var pillStatus = new Label
            {
                Text = statusLabel,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                BackColor = statusBg,
                ForeColor = statusFg,
                Location = new Point(14, 12),
                Size = new Size(112, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillStatus, 12);

            var pillId = new Label
            {
                Text = $"{pet.GetAnimalType()} • {pet.AnimalId}",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = OliveDark,
                ForeColor = Color.White,
                Location = new Point(256, 12),
                Size = new Size(102, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillId, 12);

            var rawPhoto = TryLoadPetBitmap(pet.PhotoPath);
            if (rawPhoto != null)
            {
                var bannerPhoto = CropToCover(rawPhoto, topVisual.Width, topVisual.Height);
                rawPhoto.Dispose();

                var picPet = new PictureBox
                {
                    Image = bannerPhoto,
                    SizeMode = PictureBoxSizeMode.Normal,
                    Location = new Point(0, 0),
                    Size = topVisual.Size,
                    BackColor = CardHeaderCream
                };
                picPet.Disposed += (_, _) => bannerPhoto.Dispose();
                topVisual.Controls.Add(picPet);
            }
            else
            {
                topVisual.Controls.Add(new Label
                {
                    Text = pet is Dog ? "🐕" : "🐈",
                    Font = new Font("Segoe UI Emoji", 34),
                    Location = new Point(150, 42),
                    AutoSize = true
                });
            }

            topVisual.Controls.AddRange(new Control[] { pillStatus, pillId });
            pillStatus.BringToFront();
            pillId.BringToFront();

            var lblName = new Label
            {
                Text = pet.Name,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(16, 148),
                AutoSize = true
            };

            var pillAgeGender = new Label
            {
                Text = $"{FormatAnimalAge(pet, shortForm: true)} • {pet.Gender}",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                BackColor = InputBg,
                ForeColor = DarkText,
                Location = new Point(244, 150),
                Size = new Size(114, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillAgeGender, 8);

            var lblBreed = new Label
            {
                Text = pet.Breed,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(18, 179),
                AutoSize = true
            };

            string attrText = pet is Dog d ? $"Size: {d.Size}" : pet is Cat c ? $"Color: {c.Color}" : "";
            var pillAttr = new Label
            {
                Text = attrText,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = AmberPillBg,
                ForeColor = AmberText,
                Location = new Point(18, 206),
                Size = new Size(122, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillAttr, 8);

            var pillVacc = new Label
            {
                Text = "Vaccinated",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                BackColor = GreenPillBg,
                ForeColor = GreenLeaf,
                Location = new Point(card.Width - 108, 206),
                Size = new Size(90, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            ApplyRoundedRegion(pillVacc, 8);

            var lblNotes = new Label
            {
                Text = pet.HealthNotes,
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.DimGray,
                Location = new Point(18, 238),
                Size = new Size(338, 46)
            };

            var btnView = new Button
            {
                Text = "View Profile",
                Location = new Point(18, 298),
                Size = new Size(162, 38),
                BackColor = Color.White,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnView.FlatAppearance.BorderColor = BorderWarm;
            btnView.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnView, 10);
            btnView.Click += (_, _) => ShowPetProfileModal(pet);

            Control statusControl;
            if (alreadyRequested)
            {
                statusControl = new Label
                {
                    Text = "Request Sent",
                    Location = new Point(182, 298),
                    Size = new Size(174, 38),
                    BackColor = ColorTranslator.FromHtml("#E6E7EB"),
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }
            else if (isAvail)
            {
                var btnAdopt = new Button
                {
                    Text = $"♡  Adopt {pet.Name}",
                    Location = new Point(182, 298),
                    Size = new Size(174, 38),
                    BackColor = Orange,
                    ForeColor = DarkText,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnAdopt.FlatAppearance.BorderSize = 0;
                btnAdopt.Click += (_, _) => ShowAdoptionApplication(pet);
                statusControl = btnAdopt;
            }
            else
            {
                statusControl = new Label
                {
                    Text = isCare ? "Under Care" : "Adopted",
                    Location = new Point(182, 298),
                    Size = new Size(174, 38),
                    BackColor = ColorTranslator.FromHtml("#E6E7EB"),
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }
            ApplyRoundedRegion(statusControl, 10);

            card.Controls.AddRange(new Control[]
            {
                topVisual, lblName, pillAgeGender, lblBreed, pillAttr, pillVacc, lblNotes, btnView, statusControl
            });
            return card;
        }

        private void RenderRequests()
        {
            _contentHost.Controls.Clear();
            var allAnimals = _manager.GetAllAnimals();
            var myAdoptions = GetAdoptionsForCurrentUser();
            var hero = BuildHero(allAnimals.Count, myAdoptions.Count);

            var tableCard = new Panel
            {
                Location = new Point(36, 186),
                Size = new Size(1170, 520),
                BackColor = CardBg
            };
            ApplyRoundedRegion(tableCard, 14);
            tableCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, tableCard.ClientRectangle, 14, BorderWarm, 1);

            string currentUserName = UserSession.CurrentUser?.FullName ?? "your account";
            tableCard.Controls.Add(new Label
            {
                Text = "My Adoption Requests",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = DarkText,
                Location = new Point(26, 17),
                AutoSize = true
            });
            tableCard.Controls.Add(new Label
            {
                Text = $"Showing requests for {currentUserName} — track whether each pet request is Pending, Approved, or Completed.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(28, 50),
                AutoSize = true
            });

            var btnBack = new Button
            {
                Text = "← Back to Pet Gallery",
                Location = new Point(968, 24),
                Size = new Size(174, 36),
                BackColor = InputBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = BorderWarm;
            btnBack.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnBack, 10);
            btnBack.Click += (_, _) => ShowGalleryView();
            tableCard.Controls.Add(btnBack);

            var headerBar = new Panel
            {
                Location = new Point(26, 92),
                Size = new Size(1116, 38),
                BackColor = InputBg
            };
            headerBar.Controls.Add(new Label { Text = "TRANSACTION ID", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(16, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "ANIMAL", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(220, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "ADOPTER", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(540, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "DATE", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(790, 11), AutoSize = true });
            headerBar.Controls.Add(new Label { Text = "STATUS", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(960, 11), AutoSize = true });
            tableCard.Controls.Add(headerBar);

            var rowsFlow = new FlowLayoutPanel
            {
                Location = new Point(26, 134),
                Size = new Size(1116, 360),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            if (myAdoptions.Count == 0)
            {
                rowsFlow.Controls.Add(new Label
                {
                    Text = "You haven't submitted any adoption requests yet. Click \"Adopt\" on any available dog or cat in the gallery to get started!",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.DimGray,
                    Padding = new Padding(16, 24, 16, 0),
                    AutoSize = true
                });
            }
            else
            {
                foreach (var trx in myAdoptions)
                {
                    var animal = _manager.GetAnimalById(trx.AnimalId);
                    var row = new Panel { Size = new Size(1095, 68), BackColor = CardBg, Margin = new Padding(0) };
                    row.Paint += (_, e) =>
                    {
                        using var pen = new Pen(BorderWarm, 1);
                        e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                    };

                    row.Controls.Add(new Label { Text = trx.AdoptionId, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(16, 23), AutoSize = true });

                    var badge = new Label
                    {
                        Text = animal is Cat ? "🐈" : "🐕",
                        Font = new Font("Segoe UI Emoji", 14),
                        BackColor = CardHeaderCream,
                        Location = new Point(220, 15),
                        Size = new Size(38, 38),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    ApplyRoundedRegion(badge, 8);

                    row.Controls.Add(badge);
                    row.Controls.Add(new Label { Text = trx.AnimalName, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(268, 14), AutoSize = true });
                    row.Controls.Add(new Label { Text = animal?.Breed ?? trx.AnimalId, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(268, 35), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdopterName, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DarkText, Location = new Point(540, 14), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdopterContact, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(540, 35), AutoSize = true });
                    row.Controls.Add(new Label { Text = trx.AdoptionDate.ToString("yyyy-MM-dd"), Font = new Font("Segoe UI", 9.5f), ForeColor = Color.DimGray, Location = new Point(790, 23), AutoSize = true });

                    bool isCompleted = trx.Status == AdoptionStatus.Completed;
                    bool isApproved = trx.Status == AdoptionStatus.Approved;
                    bool isCancelled = trx.Status == AdoptionStatus.Cancelled;
                    var pillStatus = new Label
                    {
                        Text = $"• {trx.Status}",
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        BackColor = isCompleted ? GreenPillBg : isCancelled ? InputBg : AmberPillBg,
                        ForeColor = isCompleted ? GreenLeaf : isCancelled ? Color.DimGray : (isApproved ? GreenLeaf : AmberText),
                        Location = new Point(960, 20),
                        Size = new Size(106, 26),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    ApplyRoundedRegion(pillStatus, 12);
                    row.Controls.Add(pillStatus);

                    rowsFlow.Controls.Add(row);
                }
            }

            tableCard.Controls.Add(rowsFlow);
            _contentHost.Controls.AddRange(new Control[] { hero, tableCard });
        }

        private void RenderAdoptionForm(Animal? preselected)
        {
            _contentHost.Controls.Clear();
            var available = _manager.GetAllAnimals().Where(a => a.IsAvailable()).ToList();

            var formCard = new Panel { Location = new Point(36, 20), Size = new Size(640, 575), BackColor = CardBg };
            ApplyRoundedRegion(formCard, 14);
            formCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, formCard.ClientRectangle, 14, BorderWarm, 1);

            var btnBack = new Button
            {
                Text = "← Back to Gallery",
                Location = new Point(470, 22),
                Size = new Size(142, 34),
                BackColor = InputBg,
                ForeColor = DarkText,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnBack, 10);
            btnBack.Click += (_, _) => ShowGalleryView();
            formCard.Controls.Add(btnBack);

            formCard.Controls.Add(new Label { Text = "Adoption Application", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 20), AutoSize = true });
            formCard.Controls.Add(new Label { Text = "Complete your adopter profile below.", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(26, 60), Size = new Size(580, 34) });

            var cboPet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(26, 120), Width = 586, Font = new Font("Segoe UI", 10) };
            foreach (var a in available) cboPet.Items.Add(new ComboItem($"{a.Name} ({a.GetAnimalType()} / {a.Breed})", a.AnimalId));
            if (cboPet.Items.Count > 0)
            {
                int idx = preselected != null ? available.FindIndex(a => a.AnimalId == preselected.AnimalId) : 0;
                cboPet.SelectedIndex = idx >= 0 ? idx : 0;
            }

            var current = UserSession.CurrentUser;
            var txtName = AddFormField(formCard, "Full Name *", 165, current?.FullName ?? "");
            var txtPhone = AddFormField(formCard, "Contact Number *", 232, current?.ContactNumber ?? "");
            var txtAddress = AddFormField(formCard, "Complete Home Address *", 299, current?.Address ?? "");
            var txtNotes = AddFormField(formCard, "Home Environment / Notes (Optional)", 366, "");

            var btnSubmit = new Button
            {
                Text = "➤ Submit Adoption Application",
                Location = new Point(26, 455),
                Size = new Size(586, 46),
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnSubmit, 10);
            btnSubmit.Click += (_, _) =>
            {
                if (cboPet.SelectedItem is not ComboItem chosen ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Please select an available pet and complete all required fields.", "PawHaven", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var adopter = new Adopter
                {
                    UserId = current?.UserId,
                    FullName = txtName.Text,
                    ContactNumber = txtPhone.Text,
                    Address = txtAddress.Text
                };

                string trxId = _manager.SubmitAdoptionApplication(chosen.Value, adopter, txtNotes.Text);
                MessageBox.Show($"Your adoption application has been submitted successfully.\nTransaction ID: {trxId}\nStatus: Pending", "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowRequestsView();
            };

            formCard.Controls.Add(new Label { Text = "Select Available Pet *", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 98), AutoSize = true });
            formCard.Controls.AddRange(new Control[] { cboPet, btnSubmit });
            _contentHost.Controls.Add(formCard);
        }

        private void ShowPetProfileModal(Animal pet)
        {
            using var modal = new Form
            {
                Text = $"{pet.GetAnimalType().ToUpper()} PROFILE — {pet.AnimalId}",
                Size = new Size(575, 375),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = CardBg
            };
            ApplyRoundedRegion(modal, 16);
            modal.Paint += (_, e) => DrawRoundedBorder(e.Graphics, modal.ClientRectangle, 16, BorderWarm, 1);

            var header = new Panel { Location = new Point(0, 0), Size = new Size(575, 46), BackColor = Olive };
            header.Controls.Add(new Label { Text = $"{pet.GetAnimalType().ToUpper()} PROFILE", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = ColorTranslator.FromHtml("#EEB03C"), Location = new Point(18, 13), AutoSize = true });

            var pillHeaderId = new Label { Text = pet.AnimalId, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.White, BackColor = OliveDark, Location = new Point(132, 11), Size = new Size(64, 24), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillHeaderId, 6);

            var btnCloseX = new Button { Text = "✕", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White, BackColor = Olive, FlatStyle = FlatStyle.Flat, Size = new Size(34, 34), Location = new Point(528, 6), Cursor = Cursors.Hand };
            btnCloseX.FlatAppearance.BorderSize = 0;
            btnCloseX.Click += (_, _) => modal.Close();
            header.Controls.AddRange(new Control[] { pillHeaderId, btnCloseX });

            var avatarBox = new Panel { Location = new Point(22, 64), Size = new Size(106, 106), BackColor = CardHeaderCream };
            ApplyRoundedRegion(avatarBox, 12);
            avatarBox.Cursor = Cursors.Hand;
            var profilePhoto = TryLoadPetBitmap(pet.PhotoPath);
            if (profilePhoto != null)
            {
                var pic = new PictureBox { Image = profilePhoto, SizeMode = PictureBoxSizeMode.StretchImage, Location = new Point(0, 0), Size = avatarBox.Size };
                pic.Disposed += (_, _) => profilePhoto.Dispose();
                pic.Cursor = Cursors.Hand;
                pic.Click += (_, _) => ShowFullPhotoModal(pet);
                avatarBox.Controls.Add(pic);
            }
            else
            {
                avatarBox.Controls.Add(new Label { Text = pet is Dog ? "🐕" : "🐈", Font = new Font("Segoe UI Emoji", 36), Location = new Point(20, 22), AutoSize = true });
            }
            avatarBox.Click += (_, _) => ShowFullPhotoModal(pet);

            var lblViewPicture = new Label
            {
                Text = "🔍 View Picture",
                Font = new Font("Segoe UI", 7.2f, FontStyle.Bold),
                ForeColor = GreenLeaf,
                BackColor = CardHeaderCream,
                Location = new Point(14, 173),
                Size = new Size(122, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblViewPicture.Click += (_, _) => ShowFullPhotoModal(pet);

            var lblName = new Label { Text = pet.Name, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(144, 64), AutoSize = true };
            bool isAvail = pet.Status == AnimalStatus.Available;
            bool isCare = pet.Status == AnimalStatus.UnderCare;
            var pillStatus = new Label { Text = isAvail ? "• Available" : isCare ? "• Under Care" : "• Adopted", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), BackColor = isAvail ? GreenPillBg : isCare ? AmberPillBg : InputBg, ForeColor = isAvail ? GreenLeaf : isCare ? AmberText : Color.DimGray, Location = new Point(450, 70), Size = new Size(110, 24), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillStatus, 11);

            var lblBreed = new Label { Text = pet.Breed, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.DimGray, Location = new Point(146, 105), AutoSize = true };
            var pillAge = new Label { Text = $"Age: {FormatAnimalAge(pet, shortForm: true)}", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = DarkText, BackColor = InputBg, Location = new Point(146, 132), Size = new Size(88, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillAge, 7);
            var pillGender = new Label { Text = $"Gender: {pet.Gender}", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = DarkText, BackColor = InputBg, Location = new Point(242, 132), Size = new Size(140, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillGender, 7);

            string specLabel = pet is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)pet).Color}";
            var pillSpec = new Label { Text = specLabel, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = AmberText, BackColor = AmberPillBg, Location = new Point(146, 166), Size = new Size(150, 26), TextAlign = ContentAlignment.MiddleCenter };
            ApplyRoundedRegion(pillSpec, 7);

            var healthCard = new Panel { Location = new Point(22, 212), Size = new Size(530, 108), BackColor = ColorTranslator.FromHtml("#FAF7F0") };
            ApplyRoundedRegion(healthCard, 12);
            healthCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, healthCard.ClientRectangle, 12, BorderWarm, 1);
            healthCard.Controls.Add(new Label { Text = "🩺  HEALTH & CARE NOTES", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(16, 12), AutoSize = true });
            healthCard.Controls.Add(new Label { Text = pet.HealthNotes, Font = new Font("Segoe UI", 9.2f), ForeColor = DarkText, Location = new Point(18, 36), Size = new Size(494, 38) });
            healthCard.Controls.Add(new Label { Text = $"Date Admitted: {pet.DateAdmitted:yyyy-MM-dd}", Font = new Font("Segoe UI", 8.2f), ForeColor = Color.DimGray, Location = new Point(18, 78), AutoSize = true });

            var btnClose = new Button { Text = "Close", Location = new Point(476, 328), Size = new Size(76, 36), BackColor = InputBg, ForeColor = DarkText, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderColor = BorderWarm;
            btnClose.FlatAppearance.BorderSize = 1;
            ApplyRoundedRegion(btnClose, 8);
            btnClose.Click += (_, _) => modal.Close();

            modal.Controls.AddRange(new Control[] { header, avatarBox, lblViewPicture, lblName, pillStatus, lblBreed, pillAge, pillGender, pillSpec, healthCard, btnClose });
            modal.ShowDialog(this);
        }

        private void ShowFullPhotoModal(Animal pet)
        {
            using var viewer = new Form
            {
                Text = $"{pet.Name} ({pet.AnimalId}) — Full Photo",
                Size = new Size(640, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.None,
                BackColor = CardBg
            };
            ApplyRoundedRegion(viewer, 16);
            viewer.Paint += (_, e) => DrawRoundedBorder(e.Graphics, viewer.ClientRectangle, 16, BorderWarm, 1);

            var header = new Panel { Location = new Point(0, 0), Size = new Size(640, 46), BackColor = Olive };
            header.Controls.Add(new Label
            {
                Text = $"{pet.Name.ToUpper()}  •  {pet.AnimalId}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 13),
                AutoSize = true
            });

            var btnCloseX = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Olive,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(34, 34),
                Location = new Point(594, 6),
                Cursor = Cursors.Hand
            };
            btnCloseX.FlatAppearance.BorderSize = 0;
            btnCloseX.Click += (_, _) => viewer.Close();
            header.Controls.Add(btnCloseX);

            var frame = new Panel
            {
                Location = new Point(22, 60),
                Size = new Size(596, 396),
                BackColor = InputBg
            };
            ApplyRoundedRegion(frame, 12);
            frame.Paint += (_, e) => DrawRoundedBorder(e.Graphics, frame.ClientRectangle, 12, BorderWarm, 1);

            var fullPhoto = TryLoadPetBitmap(pet.PhotoPath);
            if (fullPhoto != null)
            {
                var picLarge = new PictureBox
                {
                    Image = fullPhoto,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(8, 8),
                    Size = new Size(frame.Width - 16, frame.Height - 16),
                    BackColor = InputBg
                };
                picLarge.Disposed += (_, _) => fullPhoto.Dispose();
                frame.Controls.Add(picLarge);
            }
            else
            {
                frame.Controls.Add(new Label
                {
                    Text = pet is Dog ? "🐕" : "🐈",
                    Font = new Font("Segoe UI Emoji", 72),
                    Location = new Point(245, 135),
                    AutoSize = true
                });
            }

            var btnDone = new Button
            {
                Text = "Close",
                Location = new Point(526, 466),
                Size = new Size(92, 38),
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.Click += (_, _) => viewer.Close();

            viewer.Controls.AddRange(new Control[] { header, frame, btnDone });
            viewer.ShowDialog(this);
        }

        private static TextBox AddFormField(Panel parent, string label, int top, string initial)
        {
            parent.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, top), AutoSize = true });
            var txt = new TextBox { Text = initial, Location = new Point(26, top + 20), Width = parent.Width - 52, BackColor = InputBg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
            parent.Controls.Add(txt);
            return txt;
        }

        private static void ApplyCircularClip(PictureBox pb)
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            using var path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
            control.Region = new Region(path);
        }

        private static void DrawRoundedBorder(Graphics g, Rectangle bounds, int radius, Color color, float width)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var path = CreateRoundedPath(rect, radius);
            using var pen = new Pen(color, width);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed record ComboItem(string Label, string Value)
        {
            public override string ToString() => Label;
        }
    }
}