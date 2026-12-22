using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI;

public class MainForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color OliveDark = ColorTranslator.FromHtml("#626847");
    private static readonly Color SidebarCardBg = ColorTranslator.FromHtml("#7E8460");
    private static readonly Color SidebarBadgeBg = ColorTranslator.FromHtml("#8B916C");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color CardHeaderCream = ColorTranslator.FromHtml("#F9EBD0");
    private static readonly Color InputBg = ColorTranslator.FromHtml("#F3EFE6");
    private static readonly Color BorderWarm = ColorTranslator.FromHtml("#E2DDD0");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color TulipGold = ColorTranslator.FromHtml("#E2B231");
    private static readonly Color GoldSubtext = ColorTranslator.FromHtml("#EEB03C");
    private static readonly Color GreenLeaf = ColorTranslator.FromHtml("#48700D");
    private static readonly Color GreenPillBg = ColorTranslator.FromHtml("#E3EED6");
    private static readonly Color AmberPillBg = ColorTranslator.FromHtml("#FBE7C6");
    private static readonly Color AmberText = ColorTranslator.FromHtml("#BC6402");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

    private readonly ShelterManager _manager = new();
    private readonly SqlAuthRepository _authRepo = new();
    private readonly bool _isAdmin;
    private readonly Panel _contentHost = new();
    private readonly List<Button> _navButtons = new();

    private Button? _btnSettingsNav;
    private Label? _lblSettingsBadge;
    private Animal? _selectedPetForProfile;
    private bool _loggedOut;

    // Adopter gallery filter state
    private string _adopterSpeciesFilter = "All";
    private string _adopterSearchText = "";
    private bool _adopterAvailableOnly = false;

    public bool DidLogOut => _loggedOut;

    public MainForm()
    {
        _isAdmin = UserSession.CurrentUser?.Role == "Admin";
        Text = $"PawHaven - Animal Shelter Management System ({UserSession.CurrentUser?.FullName})";
        Size = new Size(1280, 800);
        MinimumSize = new Size(1280, 800);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = CreamBg;

        BuildShell();
        if (_isAdmin) ShowAdminDashboard();
        else ShowAdopterGallery();
    }

    private List<Adoption> GetAdoptionsForCurrentUser()
    {
        var all = _manager.GetAllAdoptions();
        var current = UserSession.CurrentUser;
        if (current == null) return new List<Adoption>();

        string fullName = current.FullName.Trim();
        if (string.IsNullOrWhiteSpace(fullName))
            return new List<Adoption>();

        return all.Where(trx =>
            string.Equals(trx.AdopterName.Trim(), fullName, StringComparison.OrdinalIgnoreCase))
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

    private void BuildShell()
    {
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            Width = ClientSize.Width,
            BackColor = Olive
        };

        var topLogoIcon = BrandLogo.CreatePictureBox(new Point(8, 7), new Size(42, 42));

        topBar.Controls.Add(topLogoIcon);
        topBar.Controls.Add(new Label
        {
            Text = "PawHaven",
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(56, 5)
        });
        topBar.Controls.Add(new Label
        {
            Text = "Animal Shelter Management System",
            Font = new Font("Segoe UI", 8f),
            ForeColor = ColorTranslator.FromHtml("#E6E8DE"),
            AutoSize = true,
            Location = new Point(57, 30)
        });

        if (!_isAdmin)
        {
            var btnLogout = new Button
            {
                Text = "↪  Log Out",
                Size = new Size(108, 32),
                Location = new Point(ClientSize.Width - 124, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnLogout, 8);
            btnLogout.Click += (_, _) => LogoutToHome();
            topBar.Controls.Add(btnLogout);
        }

        // Add docked controls in proper WinForms reverse-z-order so Left/Right dock before Fill
        Controls.Add(_contentHost);
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = CreamBg;
        _contentHost.AutoScroll = true;
        _contentHost.HorizontalScroll.Enabled = false;
        _contentHost.HorizontalScroll.Visible = false;
        _contentHost.Padding = new Padding(22);

        if (_isAdmin)
        {
            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 246,
                BackColor = Olive
            };

            var emblem = BrandLogo.CreatePictureBox(new Point(16, 18), new Size(46, 46));

            var lblSidebarTitle = new Label
            {
                Text = "Shelter Management",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(70, 19),
                Size = new Size(165, 22),
                AutoSize = true
            };

            var lblSidebarSub = new Label
            {
                Text = "Admin Console",
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = GoldSubtext,
                Location = new Point(70, 41),
                Size = new Size(155, 20)
            };

            var profileCard = new Panel
            {
                Location = new Point(16, 78),
                Size = new Size(214, 56),
                BackColor = SidebarCardBg,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(profileCard, 12);

            var avatarTile = new PictureBox
            {
                Location = new Point(7, 7),
                Size = new Size(42, 42),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            var avatarPath = Path.Combine(AppContext.BaseDirectory, "Assets", "girl_admin_icon.png");
            if (File.Exists(avatarPath))
            {
                using var avatarImage = Image.FromFile(avatarPath);
                avatarTile.Image = new Bitmap(avatarImage);
            }

            string fullName = UserSession.CurrentUser?.FullName ?? "Jean Xandra M. R...";
            string shortName = fullName.Length > 18 ? fullName[..15] + "..." : fullName;

            var lblAdminName = new Label
            {
                Text = shortName,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(52, 9),
                Size = new Size(134, 20),
                Cursor = Cursors.Hand
            };

            var lblAdminRole = new Label
            {
                Text = "Lead Shelter Administr...",
                Font = new Font("Segoe UI", 7.8f),
                ForeColor = ColorTranslator.FromHtml("#E6E8DE"),
                Location = new Point(52, 29),
                Size = new Size(136, 18),
                Cursor = Cursors.Hand
            };

            var lblChevron = new Label
            {
                Text = ">",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#D6D9CA"),
                Location = new Point(190, 16),
                Size = new Size(16, 22),
                Cursor = Cursors.Hand
            };

            Action openSettings = () =>
            {
                if (_btnSettingsNav != null) HighlightNav(_btnSettingsNav);
                ShowAdminSettings();
            };
            profileCard.Click += (_, _) => openSettings();
            foreach (Control c in new Control[] { avatarTile, lblAdminName, lblAdminRole, lblChevron })
                c.Click += (_, _) => openSettings();

            profileCard.Controls.AddRange(new Control[] { avatarTile, lblAdminName, lblAdminRole, lblChevron });

            int y = 152;
            AddNavButton(sidebar, "📊", "Dashboard Overview", ref y, ShowAdminDashboard, isSettings: false);
            AddNavButton(sidebar, "🐾", "Animal Records", ref y, ShowAdminAnimals, isSettings: false);
            AddNavButton(sidebar, "📄", "Adoptions", ref y, ShowAdminAdoptions, isSettings: false);
            AddNavButton(sidebar, "👥", "Adopter Directory", ref y, ShowAdminAdopters, isSettings: false);
            AddNavButton(sidebar, "⚙️", "Settings", ref y, ShowAdminSettings, isSettings: true);

            var btnReg = new Button
            {
                Text = "Register New Animal",
                Location = new Point(16, 515),
                Size = new Size(214, 42),
                BackColor = ColorTranslator.FromHtml("#EEB03C"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleCenter,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            var plusIconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "plus_icon.png");
            if (File.Exists(plusIconPath))
            {
                using var plusIcon = Image.FromFile(plusIconPath);
                btnReg.Image = new Bitmap(plusIcon, new Size(35, 35));
            }
            btnReg.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnReg, 12);
            btnReg.Click += (_, _) =>
            {
                using var f = new AnimalForm();
                if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
                {
                    f.Result.PhotoPath = f.SelectedPhotoPath;
                    f.Result.AgeUnit = f.SelectedAgeUnit;
                    _manager.AddAnimal(f.Result);
                    ShowAnimalFeedback(
                        "Animal registered",
                        "The animal registration is complete.",
                        "Back to Animal Records",
                        ShowAdminAnimals);
                }
            };

            var btnSwitch = new Button
            {
                Text = "↪  Switch Role",
                Location = new Point(16, 567),
                Size = new Size(214, 42),
                BackColor = SidebarCardBg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSwitch.FlatAppearance.BorderSize = 0;
            ApplyRoundedRegion(btnSwitch, 12);
            btnSwitch.Click += (_, _) => LogoutToHome();

            sidebar.Controls.AddRange(new Control[]
            {
                emblem, lblSidebarTitle, lblSidebarSub, profileCard, btnReg, btnSwitch
            });

            Controls.Add(sidebar);
        }

        Controls.Add(topBar);
    }

    private void AddNavButton(Panel sidebar, string icon, string text, ref int y, Action onClick, bool isSettings)
    {
        var btn = new Button
        {
            Text = $"   {icon}   {text}",
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(16, y),
            Size = new Size(214, 42),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
            BackColor = Olive,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        ApplyRoundedRegion(btn, 12);

        if (isSettings)
        {
            _btnSettingsNav = btn;
        }

        btn.Click += (_, _) =>
        {
            HighlightNav(btn);
            onClick();
        };

        _navButtons.Add(btn);
        sidebar.Controls.Add(btn);
        y += 50;
    }

    private void HighlightNav(Button active)
    {
        foreach (var b in _navButtons)
        {
            bool isSelected = b == active;
            b.BackColor = isSelected ? Orange : Olive;
            b.ForeColor = Color.White;
        }

        if (_lblSettingsBadge != null && _btnSettingsNav != null)
        {
            bool settingsActive = _btnSettingsNav == active;
            _lblSettingsBadge.BackColor = settingsActive ? OliveDark : SidebarBadgeBg;
            _lblSettingsBadge.ForeColor = Color.White;
        }
    }

    // ==================== ADOPTER PORTAL VIEWS ====================

    private Panel BuildAdopterHero(bool isRequestsTab, int totalPets, int myRequestCount)
    {
        var hero = new Panel
        {
            Location = new Point(36, 18),
            Size = new Size(1170, 148),
            BackColor = Olive
        };
        ApplyRoundedRegion(hero, 18);

        var emblem = BrandLogo.CreatePictureBox(new Point(28, 26), new Size(94, 94));

        var pillPortal = new Label
        {
            Text = "  🐾  Adopter Portal  ",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = TulipGold,
            Location = new Point(142, 24),
            Size = new Size(135, 24),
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
            Location = new Point(810, 48),
            Size = new Size(330, 46),
            BackColor = OliveDark
        };
        ApplyRoundedRegion(switchContainer, 14);

        var btnBrowseTab = new Button
        {
            Text = $"Browse Pets ({totalPets})",
            Location = new Point(6, 6),
            Size = new Size(146, 34),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            BackColor = !isRequestsTab ? Orange : OliveDark,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnBrowseTab.FlatAppearance.BorderSize = 0;
        ApplyRoundedRegion(btnBrowseTab, 10);
        btnBrowseTab.Click += (_, _) => ShowAdopterGallery();

        var btnReqTab = new Button
        {
            Text = $"Adoption Requests  {myRequestCount}",
            Location = new Point(156, 6),
            Size = new Size(168, 34),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            BackColor = isRequestsTab ? Orange : OliveDark,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnReqTab.FlatAppearance.BorderSize = 0;
        ApplyRoundedRegion(btnReqTab, 10);
        btnReqTab.Click += (_, _) => ShowAdopterRequests();

        switchContainer.Controls.AddRange(new Control[] { btnBrowseTab, btnReqTab });
        hero.Controls.AddRange(new Control[] { emblem, pillPortal, lblTitle, lblSub, switchContainer });
        return hero;
    }

    private void ShowAdopterGallery()
    {
        _contentHost.Controls.Clear();
        var allAnimals = _manager.GetAllAnimals();
        int totalCount = allAnimals.Count;
        int dogCount = allAnimals.Count(a => a is Dog);
        int catCount = allAnimals.Count(a => a is Cat);
        int myReqCount = GetAdoptionsForCurrentUser().Count;

        var hero = BuildAdopterHero(isRequestsTab: false, totalCount, myReqCount);

        var cardAll = BuildFilterCard(
            "ALL RESCUES", "Dogs & Cats", $"{totalCount} total animals", "🐾",
            new Point(36, 180), _adopterSpeciesFilter == "All",
            () => { _adopterSpeciesFilter = "All"; ShowAdopterGallery(); });

        var cardDogs = BuildFilterCard(
            "DOGS SECTION", "Adopt a Dog", $"{dogCount} registered dogs", "🐕",
            new Point(434, 180), _adopterSpeciesFilter == "Dog",
            () => { _adopterSpeciesFilter = "Dog"; ShowAdopterGallery(); });

        var cardCats = BuildFilterCard(
            "CATS SECTION", "Adopt a Cat", $"{catCount} registered cats", "🐈",
            new Point(832, 180), _adopterSpeciesFilter == "Cat",
            () => { _adopterSpeciesFilter = "Cat"; ShowAdopterGallery(); });

        var searchBarBox = new Panel
        {
            Location = new Point(36, 286),
            Size = new Size(1170, 58),
            BackColor = CardBg
        };
        ApplyRoundedRegion(searchBarBox, 12);
        searchBarBox.Paint += (_, e) => DrawRoundedBorder(e.Graphics, searchBarBox.ClientRectangle, 12, BorderWarm, 1);

        var inputWrap = new Panel
        {
            Location = new Point(14, 10),
            Size = new Size(985, 38),
            BackColor = Color.White
        };
        ApplyRoundedRegion(inputWrap, 8);
        inputWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, inputWrap.ClientRectangle, 8, BorderWarm, 1);

        var lblSearchIcon = new Label
        {
            Text = "🔍",
            Font = new Font("Segoe UI Emoji", 10),
            ForeColor = Color.Gray,
            Location = new Point(10, 8),
            AutoSize = true
        };

        var txtSearch = new TextBox
        {
            Text = _adopterSearchText,
            PlaceholderText = "Search by name, breed, size (Small/Medium/Large), or coat color...",
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 10),
            Location = new Point(45, 8),
            Width = 930
        };
        inputWrap.Controls.AddRange(new Control[] { lblSearchIcon, txtSearch });

        var availWrap = new Panel
        {
            Location = new Point(1012, 10),
            Size = new Size(144, 38),
            BackColor = Color.White
        };
        ApplyRoundedRegion(availWrap, 8);
        availWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, availWrap.ClientRectangle, 8, BorderWarm, 1);

        var chkAvailable = new CheckBox
        {
            Text = "Available Only",
            Checked = _adopterAvailableOnly,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(14, 8),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        availWrap.Controls.Add(chkAvailable);

        searchBarBox.Controls.AddRange(new Control[] { inputWrap, availWrap });

        var galleryFlow = new FlowLayoutPanel
        {
            Location = new Point(36, 360),
            Size = new Size(1190, 520),
            BackColor = CreamBg,
            WrapContents = true,
            AutoScroll = false
        };

        void RenderPetCards()
        {
            galleryFlow.Controls.Clear();
            AnimalStatus? statusFilter = _adopterAvailableOnly ? AnimalStatus.Available : null;
            var pets = _manager.SearchAnimals(txtSearch.Text, _adopterSpeciesFilter, statusFilter);

            int rows = Math.Max(1, (int)Math.Ceiling(pets.Count / 3.0));
            galleryFlow.Height = rows * 372 + 20;

            foreach (var pet in pets)
            {
                galleryFlow.Controls.Add(BuildPetGalleryCard(pet));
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
            _adopterSearchText = txtSearch.Text;
            RenderPetCards();
        };
        chkAvailable.CheckedChanged += (_, _) =>
        {
            _adopterAvailableOnly = chkAvailable.Checked;
            RenderPetCards();
        };

        RenderPetCards();
        _contentHost.Controls.AddRange(new Control[] { hero, cardAll, cardDogs, cardCats, searchBarBox, galleryFlow });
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
        ApplyRoundedRegion(card, 12);
        card.Paint += (_, e) => DrawRoundedBorder(
            e.Graphics,
            card.ClientRectangle,
            12,
            active ? Orange : BorderWarm,
            active ? 2 : 1);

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
            Location = new Point(290, 22),
            AutoSize = true,
            Cursor = Cursors.Hand
        };

        card.Click += (_, _) => onClick();
        foreach (Control c in new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon })
            c.Click += (_, _) => onClick();

        card.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, lblSub, lblIcon });
        return card;
    }

    private Panel BuildPetGalleryCard(Animal pet)
    {
        var card = new Panel
        {
            Size = new Size(374, 354),
            Margin = new Padding(0, 0, 22, 22),
            BackColor = CardBg
        };
        ApplyRoundedRegion(card, 14);
        card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 14, BorderWarm, 1);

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
            Size = new Size(92, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillStatus, 11);

        var pillId = new Label
        {
            Text = $"{pet.GetAnimalType()} • {pet.AnimalId}",
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            BackColor = OliveDark,
            ForeColor = Color.White,
            Location = new Point(256, 12),
            Size = new Size(102, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillId, 10);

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
            var lblAvatar = new Label
            {
                Text = pet is Dog ? "🐕" : "🐈",
                Font = new Font("Segoe UI Emoji", 34),
                Location = new Point(150, 42),
                AutoSize = true
            };
            topVisual.Controls.Add(lblAvatar);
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
            Text = "  " + attrText + "  ",
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            BackColor = AmberPillBg,
            ForeColor = AmberText,
            Location = new Point(18, 204),
            AutoSize = true,
            Padding = new Padding(4, 3, 4, 3)
        };

        var pillVacc = new Label
        {
            Text = "  Vaccinated  ",
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            BackColor = GreenPillBg,
            ForeColor = GreenLeaf,
            Location = new Point(pillAttr.Right + 135, 204),
            AutoSize = true,
            Padding = new Padding(4, 3, 4, 3)
        };

        var lblNotes = new Label
        {
            Text = pet.HealthNotes,
            Font = new Font("Segoe UI", 8.8f),
            ForeColor = Color.DimGray,
            Location = new Point(18, 236),
            Size = new Size(338, 48)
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
        btnView.Click += (_, _) =>
        {
            _selectedPetForProfile = pet;
            ShowPetProfileModal(pet);
        };

        var btnAdopt = new Button
        {
            Text = isAvail ? $"♡  Adopt {pet.Name}" : (isCare ? "Under Care" : "Adopted"),
            Location = new Point(192, 298),
            Size = new Size(164, 38),
            BackColor = isAvail ? Orange : InputBg,
            ForeColor = isAvail ? Color.White : Color.Gray,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Enabled = isAvail,
            Cursor = isAvail ? Cursors.Hand : Cursors.Default
        };
        btnAdopt.FlatAppearance.BorderSize = 0;
        btnAdopt.Click += (_, _) => { _selectedPetForProfile = pet; ShowAdoptionForm(pet); };

        card.Controls.AddRange(new Control[]
        {
            topVisual, lblName, pillAgeGender, lblBreed, pillAttr, pillVacc, lblNotes, btnView, btnAdopt
        });
        return card;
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

        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(575, 46),
            BackColor = Olive
        };

        var lblHeaderTitle = new Label
        {
            Text = $"{pet.GetAnimalType().ToUpper()} PROFILE",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = ColorTranslator.FromHtml("#EEB03C"),
            Location = new Point(18, 13),
            AutoSize = true
        };

        var pillHeaderId = new Label
        {
            Text = pet.AnimalId,
            Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = OliveDark,
            Location = new Point(132, 11),
            Size = new Size(64, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillHeaderId, 6);

        var btnCloseX = new Button
        {
            Text = "✕",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Olive,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(34, 34),
            Location = new Point(528, 6),
            Cursor = Cursors.Hand
        };
        btnCloseX.FlatAppearance.BorderSize = 0;
        btnCloseX.Click += (_, _) => modal.Close();

        header.Controls.AddRange(new Control[] { lblHeaderTitle, pillHeaderId, btnCloseX });

        var avatarBox = new Panel
        {
            Location = new Point(22, 64),
            Size = new Size(106, 106),
            BackColor = CardHeaderCream,
            Cursor = Cursors.Hand
        };
        ApplyRoundedRegion(avatarBox, 12);

        var profilePhoto = TryLoadPetBitmap(pet.PhotoPath);
        if (profilePhoto != null)
        {
            var picProfile = new PictureBox
            {
                Image = profilePhoto,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(0, 0),
                Size = avatarBox.Size,
                BackColor = CardHeaderCream,
                Cursor = Cursors.Hand
            };
            picProfile.Disposed += (_, _) => profilePhoto.Dispose();
            picProfile.Click += (_, _) => ShowFullPhotoModal(pet);
            avatarBox.Controls.Add(picProfile);
        }
        else
        {
            var lblFallbackIcon = new Label
            {
                Text = pet is Dog ? "🐕" : "🐈",
                Font = new Font("Segoe UI Emoji", 36),
                Location = new Point(20, 22),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblFallbackIcon.Click += (_, _) => ShowFullPhotoModal(pet);
            avatarBox.Controls.Add(lblFallbackIcon);
        }

        avatarBox.Click += (_, _) => ShowFullPhotoModal(pet);
        avatarBox.Paint += (_, e) => DrawRoundedBorder(e.Graphics, avatarBox.ClientRectangle, 12, BorderWarm, 1);

        var lblExpandPhoto = new Label
        {
            Text = "🔍 View Full Photo",
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = ColorTranslator.FromHtml("#48700D"),
            Location = new Point(24, 173),
            Size = new Size(104, 20),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        lblExpandPhoto.Click += (_, _) => ShowFullPhotoModal(pet);

        var lblName = new Label
        {
            Text = pet.Name,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(144, 64),
            AutoSize = true
        };

        bool isAvail = pet.Status == AnimalStatus.Available;
        bool isCare = pet.Status == AnimalStatus.UnderCare;
        var pillStatus = new Label
        {
            Text = isAvail ? "• Available" : isCare ? "• Under Care" : "• Adopted",
            Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
            BackColor = isAvail ? GreenPillBg : isCare ? AmberPillBg : InputBg,
            ForeColor = isAvail ? GreenLeaf : isCare ? AmberText : Color.DimGray,
            Location = new Point(450, 70),
            Size = new Size(110, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillStatus, 11);

        var lblBreed = new Label
        {
            Text = pet.Breed,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.DimGray,
            Location = new Point(146, 105),
            AutoSize = true
        };

        var pillAge = new Label
        {
            Text = $"Age: {FormatAnimalAge(pet, shortForm: true)}",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = InputBg,
            Location = new Point(146, 132),
            Size = new Size(88, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillAge, 7);

        var pillGender = new Label
        {
            Text = $"Gender: {pet.Gender}",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = InputBg,
            Location = new Point(242, 132),
            Size = new Size(140, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillGender, 7);

        string specLabel = pet is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)pet).Color}";
        var pillSpec = new Label
        {
            Text = "  " + specLabel + "  ",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = AmberText,
            BackColor = AmberPillBg,
            Location = new Point(146, 166),
            Size = new Size(150, 26),
            Padding = new Padding(0, 2, 0, 0),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillSpec, 7);

        var healthCard = new Panel
        {
            Location = new Point(22, 212),
            Size = new Size(530, 108),
            BackColor = ColorTranslator.FromHtml("#FAF7F0")
        };
        ApplyRoundedRegion(healthCard, 12);
        healthCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, healthCard.ClientRectangle, 12, BorderWarm, 1);

        healthCard.Controls.Add(new Label
        {
            Text = "🩺  HEALTH & CARE NOTES",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = GreenLeaf,
            Location = new Point(16, 12),
            AutoSize = true
        });
        healthCard.Controls.Add(new Label
        {
            Text = pet.HealthNotes,
            Font = new Font("Segoe UI", 9.2f),
            ForeColor = DarkText,
            Location = new Point(18, 36),
            Size = new Size(494, 38)
        });
        healthCard.Controls.Add(new Label
        {
            Text = $"Date Admitted: {pet.DateAdmitted:yyyy-MM-dd}",
            Font = new Font("Segoe UI", 8.2f),
            ForeColor = Color.DimGray,
            Location = new Point(18, 78),
            AutoSize = true
        });

        var btnClose = new Button
        {
            Text = "Close",
            Location = new Point(476, 328),
            Size = new Size(76, 36),
            BackColor = InputBg,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderColor = BorderWarm;
        btnClose.FlatAppearance.BorderSize = 1;
        btnClose.Click += (_, _) => modal.Close();

        modal.Controls.AddRange(new Control[]
        {
            header, avatarBox, lblExpandPhoto, lblName, pillStatus, lblBreed,
            pillAge, pillGender, pillSpec, healthCard, btnClose
        });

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

        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(640, 46),
            BackColor = Olive
        };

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

    private void ShowAdopterRequests()
    {
        _contentHost.Controls.Clear();
        var allAnimals = _manager.GetAllAnimals();
        var myAdoptions = GetAdoptionsForCurrentUser();
        var hero = BuildAdopterHero(isRequestsTab: true, allAnimals.Count, myAdoptions.Count);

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
        btnBack.Click += (_, _) => ShowAdopterGallery();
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
                var row = new Panel
                {
                    Size = new Size(1095, 68),
                    BackColor = CardBg,
                    Margin = new Padding(0)
                };
                row.Paint += (_, e) =>
                {
                    using var pen = new Pen(BorderWarm, 1);
                    e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                row.Controls.Add(new Label
                {
                    Text = trx.AdoptionId,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(16, 23),
                    AutoSize = true
                });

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
                row.Controls.Add(new Label
                {
                    Text = trx.AnimalName,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(268, 14),
                    AutoSize = true
                });
                row.Controls.Add(new Label
                {
                    Text = animal?.Breed ?? trx.AnimalId,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.DimGray,
                    Location = new Point(268, 35),
                    AutoSize = true
                });

                row.Controls.Add(new Label
                {
                    Text = trx.AdopterName,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(540, 14),
                    AutoSize = true
                });
                row.Controls.Add(new Label
                {
                    Text = trx.AdopterContact,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.DimGray,
                    Location = new Point(540, 35),
                    AutoSize = true
                });

                row.Controls.Add(new Label
                {
                    Text = trx.AdoptionDate.ToString("yyyy-MM-dd"),
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.DimGray,
                    Location = new Point(790, 23),
                    AutoSize = true
                });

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

    private void ShowAdoptionForm(Animal? preselected)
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
        btnBack.Click += (_, _) => ShowAdopterGallery();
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

        var btnSubmit = new Button { Text = "➤ Submit Adoption Application", Location = new Point(26, 455), Size = new Size(586, 46), BackColor = Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        btnSubmit.FlatAppearance.BorderSize = 0;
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
            ShowAdopterRequests();
        };

        formCard.Controls.Add(new Label { Text = "Select Available Pet *", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 98), AutoSize = true });
        formCard.Controls.AddRange(new Control[] { cboPet, btnSubmit });
        _contentHost.Controls.Add(formCard);
    }

    // ==================== ADMIN PORTAL VIEWS ====================

    private Panel BuildKpiRow(IEnumerable<Animal>? loadedAnimals = null)
    {
        var animals = loadedAnimals?.ToList() ?? _manager.GetAllAnimals();
        int total = animals.Count;
        int avail = animals.Count(a => a.Status == AnimalStatus.Available);
        int care = animals.Count(a => a.Status == AnimalStatus.UnderCare);
        int adopted = animals.Count(a => a.Status == AnimalStatus.Adopted);

        var row = new Panel { Location = new Point(22, 16), Size = new Size(968, 108) };
        row.Controls.Add(MakeKpiCard("Total Rescues", total.ToString(), "Dogs && Cats in shelter", DarkText, 0));
        row.Controls.Add(MakeKpiCard("Available", avail.ToString(), "Ready for Adoption", GreenLeaf, 244));
        row.Controls.Add(MakeKpiCard("Under Care", care.ToString(), "Medical / recovery", Orange, 488));
        row.Controls.Add(MakeKpiCard("Adopted", adopted.ToString(), "Forever homes found", Olive, 732));
        return row;
    }

    private void ShowAdminLoading(string message)
    {
        _contentHost.SuspendLayout();
        _contentHost.Controls.Clear();
        _contentHost.Controls.Add(new Label
        {
            Text = message,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(22, 24),
            AutoSize = true
        });
        _contentHost.ResumeLayout();
    }

    private void ShowAdminLoadError(Exception ex)
    {
        _contentHost.Controls.Clear();
        _contentHost.Controls.Add(new Label
        {
            Text = $"Could not load this view: {ex.Message}",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.Firebrick,
            Location = new Point(22, 24),
            AutoSize = true
        });
    }

    private static Panel MakeKpiCard(string title, string count, string sub, Color accent, int left)
    {
        var p = new Panel { Location = new Point(left, 0), Size = new Size(232, 102), BackColor = CardBg };
        ApplyRoundedRegion(p, 12);
        p.Paint += (_, e) => DrawRoundedBorder(e.Graphics, p.ClientRectangle, 12, BorderWarm, 1);
        p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.DimGray, Location = new Point(14, 10), AutoSize = true });
        p.Controls.Add(new Label { Text = count, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = accent, Location = new Point(12, 30), AutoSize = true });
        p.Controls.Add(new Label { Text = sub, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(14, 72), Size = new Size(204, 22), AutoSize = false });
        return p;
    }

    private void ShowAdminDashboard()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();
        var animals = _manager.GetAllAnimals();
        var adoptions = _manager.GetAllAdoptions().Take(5).ToList();

        var recentPanel = new Panel { Location = new Point(22, 140), Size = new Size(580, 460), BackColor = CardBg };
        recentPanel.Controls.Add(new Label { Text = "Recent Adoption Transactions", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });

        int y = 58;
        foreach (var trx in adoptions)
        {
            var item = new Panel { Location = new Point(18, y), Size = new Size(540, 68), BackColor = InputBg };
            item.Controls.Add(new Label { Text = $"{trx.AnimalName} → {trx.AdopterName}\n{trx.AdoptionId} • {trx.AdoptionDate:yyyy-MM-dd}", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = DarkText, Location = new Point(12, 12), Size = new Size(280, 44) });
            item.Controls.Add(new Label { Text = trx.Status.ToString(), Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = trx.Status == AdoptionStatus.Completed ? GreenLeaf : Orange, Location = new Point(305, 22), AutoSize = true });

            if (trx.Status == AdoptionStatus.Pending)
            {
                var btnApp = new Button { Text = "Approve", Location = new Point(435, 18), Size = new Size(90, 30), BackColor = Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
                btnApp.FlatAppearance.BorderSize = 0;
                btnApp.Click += (_, _) => { _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Approved); ShowAdminDashboard(); };
                item.Controls.Add(btnApp);
            }
            else if (trx.Status == AdoptionStatus.Approved)
            {
                var btnComp = new Button { Text = "Complete", Location = new Point(435, 18), Size = new Size(90, 30), BackColor = GreenLeaf, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
                btnComp.FlatAppearance.BorderSize = 0;
                btnComp.Click += (_, _) => { _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Completed); ShowAdminDashboard(); };
                item.Controls.Add(btnComp);
            }

            recentPanel.Controls.Add(item);
            y += 78;
        }

        int dogs = animals.Count(a => a is Dog);
        int cats = animals.Count(a => a is Cat);
        int dogPct = animals.Count == 0 ? 0 : (int)Math.Round(dogs * 100.0 / animals.Count);
        int catPct = animals.Count == 0 ? 0 : 100 - dogPct;

        var popPanel = new Panel { Location = new Point(620, 140), Size = new Size(344, 220), BackColor = CardBg };
        popPanel.Controls.Add(new Label { Text = "Shelter Population Breakdown", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 18), AutoSize = true });
        popPanel.Controls.Add(new Label { Text = $"🐶 Dogs ({dogs})  —  {dogPct}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Orange, Location = new Point(18, 68), AutoSize = true });
        popPanel.Controls.Add(new Label { Text = $"🐱 Cats ({cats})  —  {catPct}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(18, 112), AutoSize = true });

        _contentHost.Controls.AddRange(new Control[] { kpis, recentPanel, popPanel });
    }

    private async void ShowAdminAnimals()
    {
        ShowAdminLoading("Loading animal records...");
        List<Animal> allAnimals;
        try
        {
            allAnimals = await Task.Run(() => _manager.GetAllAnimals());
        }
        catch (Exception ex)
        {
            ShowAdminLoadError(ex);
            return;
        }

        _contentHost.SuspendLayout();
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow(allAnimals);

        var card = new Panel
        {
            Location = new Point(22, 136),
            Size = new Size(964, 560),
            BackColor = CardBg
        };
        ApplyRoundedRegion(card, 14);
        card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 14, BorderWarm, 1);

        card.Controls.Add(new Label
        {
            Text = "Animal Record Management",
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(22, 18),
            AutoSize = true
        });
        card.Controls.Add(new Label
        {
            Text = "Add, edit, delete, or update animal shelter (Available, Under Care, Adopted)",
            Font = new Font("Segoe UI", 8.8f),
            ForeColor = Color.DimGray,
            Location = new Point(23, 50),
            AutoSize = true
        });

        var btnAdd = new Button
        {
            Text = "+  Add Animal",
            Location = new Point(806, 20),
            Size = new Size(134, 38),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnAdd.FlatAppearance.BorderSize = 0;
        ApplyRoundedRegion(btnAdd, 12);
        btnAdd.Click += async (_, _) =>
        {
            using var f = new AnimalForm();
            if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
            {
                f.Result.PhotoPath = f.SelectedPhotoPath;
                f.Result.AgeUnit = f.SelectedAgeUnit;
                await Task.Run(() => _manager.AddAnimal(f.Result));
                ShowAnimalFeedback(
                    "Animal registered",
                    "The animal registration is complete.",
                    "Back to Animal Records",
                    ShowAdminAnimals);
            }
        };
        card.Controls.Add(btnAdd);

        var filterBar = new Panel
        {
            Location = new Point(22, 76),
            Size = new Size(920, 48),
            BackColor = ColorTranslator.FromHtml("#FAF7F0")
        };
        ApplyRoundedRegion(filterBar, 10);
        filterBar.Paint += (_, e) => DrawRoundedBorder(e.Graphics, filterBar.ClientRectangle, 10, BorderWarm, 1);

        var searchWrap = new Panel
        {
            Location = new Point(10, 8),
            Size = new Size(584, 32),
            BackColor = Color.White
        };
        ApplyRoundedRegion(searchWrap, 7);
        searchWrap.Paint += (_, e) => DrawRoundedBorder(e.Graphics, searchWrap.ClientRectangle, 7, BorderWarm, 1);

        searchWrap.Controls.Add(new Label
        {
            Text = "🔍",
            Font = new Font("Segoe UI Emoji", 9),
            ForeColor = Color.Gray,
            Location = new Point(8, 6),
            AutoSize = true
        });

        var txtSearch = new TextBox
        {
            PlaceholderText = "Search ID, name, breed...",
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9.5f),
            Location = new Point(36, 6),
            Width = 538
        };
        searchWrap.Controls.Add(txtSearch);

        var cboSpecies = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(604, 8),
            Size = new Size(148, 32),
            BackColor = Color.White,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9f),
            FlatStyle = FlatStyle.Flat
        };
        cboSpecies.Items.AddRange(new object[] { "All Species", "Dog", "Cat" });
        cboSpecies.SelectedIndex = 0;

        var cboStatus = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(762, 8),
            Size = new Size(148, 32),
            BackColor = Color.White,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9f),
            FlatStyle = FlatStyle.Flat
        };
        cboStatus.Items.AddRange(new object[] { "All Statuses", "Available", "Under Care", "Adopted" });
        cboStatus.SelectedIndex = 0;

        filterBar.Controls.AddRange(new Control[] { searchWrap, cboSpecies, cboStatus });
        card.Controls.Add(filterBar);

        var colHeader = new Panel
        {
            Location = new Point(22, 134),
            Size = new Size(920, 38),
            BackColor = ColorTranslator.FromHtml("#F5F1E7")
        };

        Label MakeColHeader(string text, int x, int width, ContentAlignment align = ContentAlignment.MiddleLeft) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(x, 8),
            Size = new Size(width, 22),
            TextAlign = align,
            AutoSize = false
        };

        colHeader.Controls.AddRange(new Control[]
        {
            MakeColHeader("ID & ANIMAL", 14, 195),
            MakeColHeader("SPECIES", 218, 120),
            MakeColHeader("AGE/GENDER", 346, 102),
            MakeColHeader("STATUS", 456, 106),
            MakeColHeader("HEALTH NOTES", 572, 250),
            MakeColHeader("ACTIONS", 828, 76)
        });
        card.Controls.Add(colHeader);

        var rowsPanel = new Panel
        {
            Location = new Point(22, 174),
            Size = new Size(920, 368),
            BackColor = CardBg
        };

        var rowsViewport = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(rowsPanel.Width - SystemInformation.VerticalScrollBarWidth, rowsPanel.Height),
            BackColor = CardBg
        };

        var rowsScrollBar = new VScrollBar
        {
            Dock = DockStyle.Right,
            SmallChange = 86,
            LargeChange = rowsViewport.Height
        };

        void ScrollRows(int delta)
        {
            if (!rowsScrollBar.Visible) return;

            int nextValue = rowsScrollBar.Value - delta;
            rowsScrollBar.Value = Math.Max(rowsScrollBar.Minimum, Math.Min(rowsScrollBar.Maximum, nextValue));
            rowsViewport.Top = -rowsScrollBar.Value;
        }

        rowsScrollBar.Scroll += (_, e) =>
        {
            rowsViewport.Top = -e.NewValue;
        };

        rowsPanel.MouseWheel += (_, e) => ScrollRows(e.Delta / 120 * rowsScrollBar.SmallChange);
        rowsViewport.MouseWheel += (_, e) => ScrollRows(e.Delta / 120 * rowsScrollBar.SmallChange);
        rowsPanel.Controls.AddRange(new Control[] { rowsViewport, rowsScrollBar });

        void RefreshRows()
        {
            rowsViewport.Controls.Clear();
            rowsViewport.Top = 0;
            rowsScrollBar.Value = 0;

            string speciesFilter = cboSpecies.SelectedItem?.ToString() ?? "All Species";
            AnimalStatus? statusFilter = (cboStatus.SelectedItem?.ToString()) switch
            {
                "Available" => AnimalStatus.Available,
                "Under Care" => AnimalStatus.UnderCare,
                "Adopted" => AnimalStatus.Adopted,
                _ => null
            };

            string keyword = txtSearch.Text.Trim();
            var animals = allAnimals.Where(a =>
            {
                bool keywordOk = keyword.Length == 0
                    || a.AnimalId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || a.Breed.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || a.DisplayInfo().Contains(keyword, StringComparison.OrdinalIgnoreCase);

                bool speciesOk = speciesFilter switch
                {
                    "Dog" => a is Dog,
                    "Cat" => a is Cat,
                    _ => true
                };

                bool statusOk = statusFilter == null || a.Status == statusFilter.Value;
                return keywordOk && speciesOk && statusOk;
            }).ToList();

            if (animals.Count == 0)
            {
                rowsViewport.Controls.Add(new Label
                {
                    Text = "No matching animal records found.",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = Color.DimGray,
                    Location = new Point(16, 20),
                    AutoSize = true
                });
                return;
            }

            int rowY = 0;
            foreach (var pet in animals)
            {
                var row = new Panel
                {
                    Location = new Point(0, rowY),
                    Size = new Size(900, 84),
                    BackColor = CardBg
                };
                row.Paint += (_, e) =>
                {
                    using var pen = new Pen(BorderWarm, 1);
                    e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                var thumb = new Panel
                {
                    Location = new Point(12, 18),
                    Size = new Size(46, 46),
                    BackColor = CardHeaderCream
                };
                ApplyRoundedRegion(thumb, 10);

                var thumbPhoto = TryLoadPetBitmap(pet.PhotoPath);
                if (thumbPhoto != null)
                {
                    var cropped = CropToCover(thumbPhoto, thumb.Width, thumb.Height);
                    thumbPhoto.Dispose();
                    var pic = new PictureBox
                    {
                        Image = cropped,
                        SizeMode = PictureBoxSizeMode.Normal,
                        Location = new Point(0, 0),
                        Size = thumb.Size
                    };
                    pic.Disposed += (_, _) => cropped.Dispose();
                    thumb.Controls.Add(pic);
                }
                else
                {
                    thumb.Controls.Add(new Label
                    {
                        Text = pet is Dog ? "🐕" : "🐈",
                        Font = new Font("Segoe UI Emoji", 16),
                        Location = new Point(7, 8),
                        AutoSize = true
                    });
                }

                row.Controls.Add(thumb);
                row.Controls.Add(new Label
                {
                    Text = pet.Name,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(66, 10),
                    Size = new Size(142, 18)
                });
                row.Controls.Add(new Label
                {
                    Text = $"{pet.AnimalId} • {pet.Breed}",
                    Font = new Font("Segoe UI", 8f),
                    ForeColor = Color.DimGray,
                    Location = new Point(66, 29),
                    Size = new Size(144, 44)
                });

                string speciesName = pet is Dog ? "Dog" : "Cat";
                string subAttr = pet is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)pet).Color}";
                Color subAttrColor = pet is Dog ? AmberText : GreenLeaf;

                row.Controls.Add(new Label
                {
                    Text = speciesName,
                    Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(218, 12),
                    Size = new Size(116, 18)
                });
                row.Controls.Add(new Label
                {
                    Text = subAttr,
                    Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                    ForeColor = subAttrColor,
                    Location = new Point(218, 31),
                    Size = new Size(120, 40)
                });

                row.Controls.Add(new Label
                {
                    Text = $"{FormatAnimalAge(pet, shortForm: true)} •\n{pet.Gender}",
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = DarkText,
                    Location = new Point(346, 22),
                    Size = new Size(98, 36)
                });

                var cboRowStatus = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(454, 25),
                    Size = new Size(106, 28),
                    BackColor = Color.White,
                    ForeColor = DarkText,
                    Font = new Font("Segoe UI", 8.5f),
                    FlatStyle = FlatStyle.Flat
                };
                cboRowStatus.Items.AddRange(new object[] { "Available", "Under Care", "Adopted" });
                cboRowStatus.SelectedIndex = pet.Status switch
                {
                    AnimalStatus.Available => 0,
                    AnimalStatus.UnderCare => 1,
                    _ => 2
                };

                cboRowStatus.SelectedIndexChanged += async (_, _) =>
                {
                    var nextStatus = cboRowStatus.SelectedIndex switch
                    {
                        0 => AnimalStatus.Available,
                        1 => AnimalStatus.UnderCare,
                        _ => AnimalStatus.Adopted
                    };
                    if (nextStatus == pet.Status) return;

                    pet.Status = nextStatus;
                    await Task.Run(() => _manager.UpdateAnimal(pet));
                    ShowAnimalFeedback(
                        "Changes saved",
                        "The animal record has been updated.",
                        "Done",
                        ShowAdminAnimals);
                };

                row.Controls.Add(cboRowStatus);

                row.Controls.Add(new Label
                {
                    Text = pet.HealthNotes,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.DimGray,
                    Location = new Point(572, 20),
                    Size = new Size(250, 44)
                });

                var btnEye = new Button
                {
                    Text = "👁",
                    Location = new Point(826, 25),
                    Size = new Size(24, 28),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = CardBg,
                    ForeColor = GreenLeaf,
                    Font = new Font("Segoe UI Emoji", 8.5f),
                    Cursor = Cursors.Hand
                };
                btnEye.FlatAppearance.BorderSize = 0;
                btnEye.Click += (_, _) => ShowPetProfileModal(pet);

                var btnEditRow = new Button
                {
                    Text = "✎",
                    Location = new Point(850, 25),
                    Size = new Size(24, 28),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = CardBg,
                    ForeColor = DarkText,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnEditRow.FlatAppearance.BorderSize = 0;
                btnEditRow.Click += async (_, _) =>
                {
                    using var f = new AnimalForm(pet, pet.AgeUnit);
                    if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
                    {
                        f.Result.PhotoPath = f.SelectedPhotoPath;
                        f.Result.AgeUnit = f.SelectedAgeUnit;
                        await Task.Run(() => _manager.UpdateAnimal(f.Result));
                        ShowAnimalFeedback(
                            "Changes saved",
                            "The animal record has been updated.",
                            "Done",
                            ShowAdminAnimals);
                    }
                };

                var btnDelRow = new Button
                {
                    Text = "🗑",
                    Location = new Point(874, 25),
                    Size = new Size(24, 28),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = CardBg,
                    ForeColor = Color.Firebrick,
                    Font = new Font("Segoe UI Emoji", 8.5f),
                    Cursor = Cursors.Hand
                };
                btnDelRow.FlatAppearance.BorderSize = 0;
                btnDelRow.Click += async (_, _) =>
                {
                    if (ConfirmDeleteAnimal(pet))
                    {
                        await Task.Run(() => _manager.DeleteAnimal(pet.AnimalId));
                        ShowAnimalFeedback(
                            "Record deleted",
                            "The animal record has been removed from Animal Records.",
                            "Done",
                            ShowAdminAnimals);
                    }
                };

                row.Controls.AddRange(new Control[] { btnEye, btnEditRow, btnDelRow });
                rowsViewport.Controls.Add(row);
                rowY += 86;
            }

            rowsViewport.Height = Math.Max(rowsPanel.Height, rowY);
            rowsScrollBar.Maximum = Math.Max(0, rowsViewport.Height - rowsPanel.Height + rowsScrollBar.LargeChange - 1);
            rowsScrollBar.Visible = rowsScrollBar.Maximum > 0;
        }

        txtSearch.TextChanged += (_, _) => RefreshRows();
        cboSpecies.SelectedIndexChanged += (_, _) => RefreshRows();
        cboStatus.SelectedIndexChanged += (_, _) => RefreshRows();

        RefreshRows();
        card.Controls.Add(rowsPanel);
        _contentHost.Controls.AddRange(new Control[] { kpis, card });
        _contentHost.ResumeLayout();
    }

    private async void ShowAdminAdoptions()
    {
        ShowAdminLoading("Loading adoption transactions...");
        (List<Adoption> Adoptions, List<Adopter> Adopters, List<Animal> Animals) data;
        try
        {
            data = await Task.Run(() => (
                Adoptions: _manager.GetAllAdoptions().ToList(),
                Adopters: _manager.GetAllAdopters(),
                Animals: _manager.GetAllAnimals()));
        }
        catch (Exception ex)
        {
            ShowAdminLoadError(ex);
            return;
        }

        _contentHost.SuspendLayout();
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow(data.Animals);
        var adoptions = data.Adoptions;
        var allAdopters = data.Adopters;
        var animalsById = data.Animals.ToDictionary(a => a.AnimalId, StringComparer.OrdinalIgnoreCase);

        const int tableContentWidth = 1080;
        const int headerTop = 86;
        const int headerHeight = 40;
        const int bodyTop = headerTop + headerHeight + 4;
        const int hScrollHeight = 18;

        var card = new Panel
        {
            Location = new Point(22, 136),
            Size = new Size(968, 560),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = CardBg
        };
        ApplyRoundedRegion(card, 14);
        card.Paint += (_, e) => DrawRoundedBorder(e.Graphics, card.ClientRectangle, 14, BorderWarm, 1);

        card.Controls.Add(new Label
        {
            Text = "Adoption Transactions",
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(22, 18),
            AutoSize = true
        });
        card.Controls.Add(new Label
        {
            Text = "Process adopter application and update adoption status (Pending, Approved, Completed, Cancelled)",
            Font = new Font("Segoe UI", 8.8f),
            ForeColor = Color.DimGray,
            Location = new Point(23, 48),
            AutoSize = true
        });

        var pillAutoSync = new Label
        {
            Text = "Auto-Sync Animal Status: ON",
            Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Olive,
            Location = new Point(740, 22),
            Size = new Size(204, 28),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(pillAutoSync, 14);
        card.Controls.Add(pillAutoSync);

        // Clipping frame for horizontally scrollable column headers
        var headerFrame = new Panel
        {
            Location = new Point(22, headerTop),
            Size = new Size(924, headerHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = ColorTranslator.FromHtml("#F5F1E7")
        };

        var colHeader = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(tableContentWidth, headerHeight),
            BackColor = ColorTranslator.FromHtml("#F5F1E7")
        };

        Label MakeHeaderCell(string text, int x, int width, ContentAlignment align = ContentAlignment.MiddleLeft) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(x, 4),
            Size = new Size(width, 32),
            TextAlign = align,
            AutoSize = false
        };

        colHeader.Controls.AddRange(new Control[]
        {
            MakeHeaderCell("ADOPTION\nID", 16, 104),
            MakeHeaderCell("ANIMAL", 128, 162),
            MakeHeaderCell("ADOPTER\nDETAILS", 298, 200),
            MakeHeaderCell("NOTES", 506, 196),
            MakeHeaderCell("STATUS", 710, 114, ContentAlignment.MiddleCenter),
            MakeHeaderCell("PROCESS", 832, 236, ContentAlignment.MiddleRight)
        });
        headerFrame.Controls.Add(colHeader);
        card.Controls.Add(headerFrame);

        var rowsPanel = new Panel
        {
            Location = new Point(22, bodyTop),
            Size = new Size(924, card.Height - bodyTop - 16),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = CardBg
        };

        var rowsScrollBar = new VScrollBar
        {
            Dock = DockStyle.Right,
            SmallChange = 116
        };

        var hScrollBar = new HScrollBar
        {
            Dock = DockStyle.Bottom,
            Height = hScrollHeight,
            SmallChange = 60
        };

        var rowsClip = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(
                Math.Max(100, rowsPanel.Width - SystemInformation.VerticalScrollBarWidth),
                Math.Max(100, rowsPanel.Height - hScrollHeight)),
            BackColor = CardBg
        };

        var rowsViewport = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(tableContentWidth, rowsClip.Height),
            BackColor = CardBg
        };

        rowsClip.Controls.Add(rowsViewport);
        rowsPanel.Controls.AddRange(new Control[] { rowsClip, rowsScrollBar, hScrollBar });
        card.Controls.Add(rowsPanel);

        void SyncHorizontalScroll(int offset)
        {
            rowsViewport.Left = -offset;
            colHeader.Left = -offset;
        }

        bool horizontalPositionInitialized = false;

        void UpdateScrollMetrics()
        {
            for (int i = 0; i < 3; i++)
            {
                rowsClip.Width = Math.Max(100, rowsPanel.Width - (rowsScrollBar.Visible ? rowsScrollBar.Width : 0));
                rowsClip.Height = Math.Max(100, rowsPanel.Height - (hScrollBar.Visible ? hScrollBar.Height : 0));
                hScrollBar.Visible = tableContentWidth > rowsClip.Width;
                rowsScrollBar.Visible = rowsViewport.Height > rowsClip.Height;
            }

            rowsClip.Width = Math.Max(100, rowsPanel.Width - (rowsScrollBar.Visible ? rowsScrollBar.Width : 0));
            rowsClip.Height = Math.Max(100, rowsPanel.Height - (hScrollBar.Visible ? hScrollBar.Height : 0));

            int maxH = Math.Max(0, tableContentWidth - rowsClip.Width);
            hScrollBar.Minimum = 0;
            hScrollBar.LargeChange = Math.Max(1, maxH / 4);
            hScrollBar.Maximum = maxH > 0 ? maxH + hScrollBar.LargeChange - 1 : 0;
            hScrollBar.Visible = maxH > 0;
            if (!hScrollBar.Visible)
            {
                hScrollBar.Value = 0;
                SyncHorizontalScroll(0);
            }
            else
            {
                int initialOffset = horizontalPositionInitialized
                    ? Math.Min(hScrollBar.Value, maxH)
                    : 0;
                hScrollBar.Value = initialOffset;
                SyncHorizontalScroll(initialOffset);
                horizontalPositionInitialized = true;
            }

            int maxV = Math.Max(0, rowsViewport.Height - rowsClip.Height);
            rowsScrollBar.Minimum = 0;
            rowsScrollBar.LargeChange = Math.Max(1, maxV / 4);
            rowsScrollBar.Maximum = maxV > 0 ? maxV + rowsScrollBar.LargeChange - 1 : 0;
            rowsScrollBar.Visible = maxV > 0;
            if (!rowsScrollBar.Visible)
            {
                rowsScrollBar.Value = 0;
                rowsViewport.Top = 0;
            }
            else if (rowsScrollBar.Value > maxV)
            {
                rowsScrollBar.Value = maxV;
                rowsViewport.Top = -rowsScrollBar.Value;
            }
        }

        hScrollBar.Scroll += (_, e) =>
        {
            int maxH = Math.Max(0, tableContentWidth - rowsClip.Width);
            int offset = Math.Max(0, Math.Min(maxH, e.NewValue));
            SyncHorizontalScroll(offset);
        };
        rowsScrollBar.Scroll += (_, e) => rowsViewport.Top = -e.NewValue;

        void HandleWheel(MouseEventArgs e)
        {
            bool horizontal = (ModifierKeys & Keys.Shift) == Keys.Shift || !rowsScrollBar.Visible;
            if (horizontal && hScrollBar.Visible)
            {
                int maxH = Math.Max(0, tableContentWidth - rowsClip.Width);
                int nextH = Math.Max(0, Math.Min(maxH, hScrollBar.Value - (e.Delta / 120) * hScrollBar.SmallChange));
                hScrollBar.Value = nextH;
                SyncHorizontalScroll(nextH);
            }
            else if (rowsScrollBar.Visible)
            {
                int maxV = Math.Max(0, rowsViewport.Height - rowsClip.Height);
                int nextV = Math.Max(0, Math.Min(maxV, rowsScrollBar.Value - (e.Delta / 120) * rowsScrollBar.SmallChange));
                rowsScrollBar.Value = nextV;
                rowsViewport.Top = -nextV;
            }
        }

        rowsPanel.MouseWheel += (_, e) => HandleWheel(e);
        rowsClip.MouseWheel += (_, e) => HandleWheel(e);
        rowsViewport.MouseWheel += (_, e) => HandleWheel(e);
        rowsPanel.SizeChanged += (_, _) => UpdateScrollMetrics();

        if (adoptions.Count == 0)
        {
            rowsViewport.Controls.Add(new Label
            {
                Text = "No adoption transactions recorded yet.",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Location = new Point(16, 22),
                AutoSize = true
            });
        }
        else
        {
            int rowY = 0;
            const int rowHeight = 114;

            foreach (var trx in adoptions)
            {
                animalsById.TryGetValue(trx.AnimalId, out var animal);
                var row = new Panel
                {
                    Location = new Point(0, rowY),
                    Size = new Size(tableContentWidth, rowHeight),
                    BackColor = CardBg
                };
                row.Paint += (_, e) =>
                {
                    using var pen = new Pen(BorderWarm, 1);
                    e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
                };

                // 1. Adoption ID & Date
                row.Controls.Add(new Label
                {
                    Text = trx.AdoptionId,
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(16, 35),
                    Size = new Size(104, 18)
                });
                row.Controls.Add(new Label
                {
                    Text = trx.AdoptionDate.ToString("yyyy-MM-dd"),
                    Font = new Font("Segoe UI", 8.2f),
                    ForeColor = Color.DimGray,
                    Location = new Point(16, 55),
                    Size = new Size(104, 18)
                });

                // 2. Animal badge + Name + ID + Type
                var badge = new Panel
                {
                    Location = new Point(128, 35),
                    Size = new Size(40, 40),
                    BackColor = CardHeaderCream
                };
                ApplyRoundedRegion(badge, 10);

                var thumbPhoto = TryLoadPetBitmap(animal?.PhotoPath);
                if (thumbPhoto != null)
                {
                    var cropped = CropToCover(thumbPhoto, badge.Width, badge.Height);
                    thumbPhoto.Dispose();
                    var pic = new PictureBox
                    {
                        Image = cropped,
                        SizeMode = PictureBoxSizeMode.Normal,
                        Location = new Point(0, 0),
                        Size = badge.Size
                    };
                    pic.Disposed += (_, _) => cropped.Dispose();
                    badge.Controls.Add(pic);
                }
                else
                {
                    badge.Controls.Add(new Label
                    {
                        Text = animal is Cat ? "🐈" : "🐕",
                        Font = new Font("Segoe UI Emoji", 15),
                        Location = new Point(6, 7),
                        AutoSize = true
                    });
                }

                string animalTypeLabel = animal?.GetAnimalType() ?? (animal is Cat ? "Cat" : "Dog");
                row.Controls.Add(badge);
                row.Controls.Add(new Label
                {
                    Text = trx.AnimalName,
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(176, 23),
                    Size = new Size(114, 18)
                });
                row.Controls.Add(new Label
                {
                    Text = $"{trx.AnimalId}\n• {animalTypeLabel}",
                    Font = new Font("Segoe UI", 8.2f),
                    ForeColor = Color.DimGray,
                    Location = new Point(176, 43),
                    Size = new Size(114, 36)
                });

                // 3. Adopter Details (Name, Contact, Address)
                var registeredAdopter = allAdopters.FirstOrDefault(a =>
                    string.Equals(a.FullName.Trim(), trx.AdopterName.Trim(), StringComparison.OrdinalIgnoreCase));
                string adopterAddress = registeredAdopter?.Address ?? "";

                string adopterSubText = string.IsNullOrWhiteSpace(adopterAddress)
                    ? trx.AdopterContact
                    : $"{trx.AdopterContact} •\n{adopterAddress}";

                row.Controls.Add(new Label
                {
                    Text = trx.AdopterName,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = DarkText,
                    Location = new Point(298, 15),
                    Size = new Size(200, 20)
                });
                row.Controls.Add(new Label
                {
                    Text = adopterSubText,
                    Font = new Font("Segoe UI", 8f),
                    ForeColor = Color.DimGray,
                    Location = new Point(298, 36),
                    Size = new Size(200, 64)
                });

                // 4. Notes
                string notesText = string.IsNullOrWhiteSpace(trx.Notes) ? "No notes provided." : trx.Notes;
                row.Controls.Add(new Label
                {
                    Text = notesText,
                    Font = new Font("Segoe UI", 8.2f),
                    ForeColor = Color.DimGray,
                    Location = new Point(506, 22),
                    Size = new Size(196, 70)
                });

                // 5. Status Pill
                bool isCompleted = trx.Status == AdoptionStatus.Completed;
                bool isApproved = trx.Status == AdoptionStatus.Approved;
                bool isCancelled = trx.Status == AdoptionStatus.Cancelled;

                Color pillBg = isCompleted ? GreenPillBg : isCancelled ? InputBg : AmberPillBg;
                Color pillFg = isCompleted ? GreenLeaf : isCancelled ? Color.DimGray : (isApproved ? GreenLeaf : AmberText);

                var pillStatus = new Label
                {
                    Text = $"• {trx.Status}",
                    Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                    BackColor = pillBg,
                    ForeColor = pillFg,
                    Location = new Point(710, 42),
                    Size = new Size(114, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                ApplyRoundedRegion(pillStatus, 14);
                row.Controls.Add(pillStatus);

                // 6. Process Buttons / Closed label (full labels with breathing room)
                if (trx.Status == AdoptionStatus.Pending)
                {
                    var btnApp = new Button
                    {
                        Text = "Approve",
                        Location = new Point(832, 41),
                        Size = new Size(80, 30),
                        BackColor = Orange,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    btnApp.FlatAppearance.BorderSize = 0;
                    ApplyRoundedRegion(btnApp, 7);
                    btnApp.Click += async (_, _) =>
                    {
                        btnApp.Enabled = false;
                        await Task.Run(() =>
                            _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Approved));
                        ShowAdminAdoptions();
                    };

                    var btnComp = new Button
                    {
                        Text = "Complete",
                        Location = new Point(918, 41),
                        Size = new Size(82, 30),
                        BackColor = GreenLeaf,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    btnComp.FlatAppearance.BorderSize = 0;
                    ApplyRoundedRegion(btnComp, 7);
                    btnComp.Click += async (_, _) =>
                    {
                        btnComp.Enabled = false;
                        await Task.Run(() =>
                            _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Completed));
                        ShowAdminAdoptions();
                    };

                    var btnCan = new Button
                    {
                        Text = "Cancel",
                        Location = new Point(1006, 41),
                        Size = new Size(68, 30),
                        BackColor = InputBg,
                        ForeColor = DarkText,
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    btnCan.FlatAppearance.BorderSize = 0;
                    ApplyRoundedRegion(btnCan, 7);
                    btnCan.Click += async (_, _) =>
                    {
                        btnCan.Enabled = false;
                        await Task.Run(() =>
                            _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Cancelled));
                        ShowAdminAdoptions();
                    };

                    row.Controls.AddRange(new Control[] { btnApp, btnComp, btnCan });
                }
                else if (trx.Status == AdoptionStatus.Approved)
                {
                    var btnComp = new Button
                    {
                        Text = "Complete",
                        Location = new Point(918, 41),
                        Size = new Size(82, 30),
                        BackColor = GreenLeaf,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    btnComp.FlatAppearance.BorderSize = 0;
                    ApplyRoundedRegion(btnComp, 7);
                    btnComp.Click += async (_, _) =>
                    {
                        btnComp.Enabled = false;
                        await Task.Run(() =>
                            _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Completed));
                        ShowAdminAdoptions();
                    };

                    var btnCan = new Button
                    {
                        Text = "Cancel",
                        Location = new Point(1006, 41),
                        Size = new Size(68, 30),
                        BackColor = InputBg,
                        ForeColor = DarkText,
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };
                    btnCan.FlatAppearance.BorderSize = 0;
                    ApplyRoundedRegion(btnCan, 7);
                    btnCan.Click += async (_, _) =>
                    {
                        btnCan.Enabled = false;
                        await Task.Run(() =>
                            _manager.UpdateAdoptionStatus(trx.AdoptionId, trx.AnimalId, AdoptionStatus.Cancelled));
                        ShowAdminAdoptions();
                    };

                    row.Controls.AddRange(new Control[] { btnComp, btnCan });
                }
                else
                {
                    row.Controls.Add(new Label
                    {
                        Text = "Closed",
                        Font = new Font("Segoe UI", 8.8f, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Location = new Point(1006, 44),
                        Size = new Size(68, 22),
                        TextAlign = ContentAlignment.MiddleRight
                    });
                }

                rowsViewport.Controls.Add(row);
                rowY += rowHeight + 2;
            }

            rowsViewport.Height = Math.Max(rowsClip.Height, rowY);
        }

        UpdateScrollMetrics();
        _contentHost.Controls.AddRange(new Control[] { kpis, card });
        _contentHost.ResumeLayout();
    }

    private void ShowAdminAdopters()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();

        var card = new Panel { Location = new Point(22, 140), Size = new Size(920, 500), BackColor = CardBg };
        card.Controls.Add(new Label { Text = "Adopter Directory", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });
        card.Controls.Add(new Label { Text = "Registered adopters and their contact information.", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray, Location = new Point(18, 44), AutoSize = true });

        var flow = new FlowLayoutPanel { Location = new Point(18, 76), Size = new Size(880, 402), AutoScroll = true };
        foreach (var adp in _manager.GetAllAdopters())
        {
            var box = new Panel { Size = new Size(415, 115), Margin = new Padding(0, 0, 16, 16), BackColor = InputBg };
            box.Controls.Add(new Label { Text = $"{adp.AdopterId}   ({adp.ApplicationCount} Application(s))", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Olive, Location = new Point(14, 10), AutoSize = true });
            box.Controls.Add(new Label { Text = adp.FullName, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DarkText, Location = new Point(14, 32), AutoSize = true });
            box.Controls.Add(new Label { Text = $"📞 {adp.ContactNumber}\n📍 {adp.Address}", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(14, 60), Size = new Size(385, 44) });
            flow.Controls.Add(box);
        }

        card.Controls.Add(flow);
        _contentHost.Controls.AddRange(new Control[] { kpis, card });
    }

    private void ShowAdminSettings()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();
        var user = UserSession.CurrentUser!;

        var headerCard = new Panel
        {
            Location = new Point(22, 140),
            Size = new Size(920, 108),
            BackColor = CardBg
        };
        ApplyRoundedRegion(headerCard, 14);
        headerCard.Paint += (_, e) =>
            DrawRoundedBorder(e.Graphics, headerCard.ClientRectangle, 14, BorderWarm, 1);

        var headerIcon = new Panel
        {
            Location = new Point(18, 18),
            Size = new Size(48, 48),
            BackColor = Olive
        };
        ApplyRoundedRegion(headerIcon, 10);
        headerIcon.Controls.Add(new Label
        {
            Text = "⚙",
            Font = new Font("Segoe UI Emoji", 13),
            ForeColor = Color.White,
            Location = new Point(0, 0),
            Size = headerIcon.Size,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false
        });
        headerCard.Controls.Add(headerIcon);
        headerCard.Controls.Add(new Label
        {
            Text = "Admin & Shelter System Settings",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(78, 18),
            AutoSize = true,
            UseMnemonic = false
        });
        headerCard.Controls.Add(new Label
        {
            Text = "Manage your administrator profile and change account password.",
            Font = new Font("Segoe UI", 8.8f),
            ForeColor = Color.DimGray,
            Location = new Point(78, 46),
            AutoSize = true
        });

        var sessionPill = new Label
        {
            Text = "Authenticated Admin Session",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkText,
            BackColor = InputBg,
            Location = new Point(18, 76),
            Size = new Size(220, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(sessionPill, 12);
        headerCard.Controls.Add(sessionPill);

        var profileCard = new Panel { Location = new Point(22, 266), Size = new Size(450, 390), BackColor = CardBg };
        profileCard.Controls.Add(new Label { Text = "1. Administrator Profile", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });
        var txtFirst = AddFormField(profileCard, "First Name", 56, user.FirstName);
        var txtLast = AddFormField(profileCard, "Last Name", 122, user.LastName);
        var txtEmail = AddFormField(profileCard, "Admin Email Address", 188, user.Email);
        var txtPhone = AddFormField(profileCard, "Contact Number", 254, user.ContactNumber);

        var btnSaveProfile = new Button { Text = "Save Profile Changes", Location = new Point(18, 328), Size = new Size(410, 38), BackColor = Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        btnSaveProfile.FlatAppearance.BorderSize = 0;
        btnSaveProfile.Click += (_, _) =>
        {
            if (_authRepo.UpdateAdminProfile(user.UserId, txtFirst.Text, txtLast.Text, txtEmail.Text, txtPhone.Text, out string err))
            {
                user.FirstName = txtFirst.Text.Trim();
                user.LastName = txtLast.Text.Trim();
                user.Email = txtEmail.Text.Trim();
                user.ContactNumber = txtPhone.Text.Trim();
                ShowSettingsFeedback(
                    "Profile changes saved",
                    "Your administrator profile was updated successfully.");
            }
            else MessageBox.Show(err, "Error");
        };
        profileCard.Controls.Add(btnSaveProfile);

        var passCard = new Panel { Location = new Point(492, 266), Size = new Size(450, 390), BackColor = CardBg };
        passCard.Controls.Add(new Label { Text = "2. Change Password & Security", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });
        var protectedPill = new Label
        {
            Text = "Protected",
            Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
            ForeColor = GreenLeaf,
            BackColor = GreenPillBg,
            Location = new Point(342, 17),
            Size = new Size(86, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };
        ApplyRoundedRegion(protectedPill, 12);
        passCard.Controls.Add(protectedPill);
        var txtCur = AddFormField(passCard, "Current Password", 56, "", isPassword: true);
        var txtNew = AddFormField(passCard, "New Password (min. 6 chars)", 122, "", isPassword: true);
        var txtConf = AddFormField(passCard, "Confirm New Password", 188, "", isPassword: true);

        var btnUpdatePass = new Button { Text = "Update Admin Password", Location = new Point(18, 265), Size = new Size(410, 38), BackColor = Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        btnUpdatePass.FlatAppearance.BorderSize = 0;
        btnUpdatePass.Click += (_, _) =>
        {
            if (txtNew.Text.Length < 6 || txtNew.Text != txtConf.Text)
            {
                MessageBox.Show("New passwords must match and be at least 6 characters.", "PawHaven", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_authRepo.ChangePassword(user.UserId, txtCur.Text, txtNew.Text, out string err))
            {
                ShowSettingsFeedback(
                    "Admin password updated",
                    "Your administrator password was updated successfully.");
                txtCur.Clear(); txtNew.Clear(); txtConf.Clear();
            }
            else MessageBox.Show(err, "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        passCard.Controls.Add(btnUpdatePass);

        _contentHost.Controls.AddRange(new Control[] { kpis, headerCard, profileCard, passCard });
    }

    private void ShowSettingsFeedback(string title, string subtitle)
    {
        using var feedback = new Form
        {
            Text = title,
            Size = new Size(390, 154),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.None,
            BackColor = CardBg,
            ShowInTaskbar = false
        };
        ApplyRoundedRegion(feedback, 14);
        feedback.Paint += (_, e) =>
            DrawRoundedBorder(e.Graphics, feedback.ClientRectangle, 14, BorderWarm, 1);

        feedback.Controls.Add(new Label
        {
            Text = "ADMIN SETTINGS",
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = AmberText,
            Location = new Point(24, 16),
            AutoSize = true
        });
        feedback.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(24, 38),
            AutoSize = true
        });
        feedback.Controls.Add(new Label
        {
            Text = subtitle,
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.DimGray,
            Location = new Point(24, 72),
            Size = new Size(342, 42),
            AutoSize = false,
            TextAlign = ContentAlignment.TopLeft,
            UseCompatibleTextRendering = true
        });

        var btnDone = CreateFeedbackButton(
            "Done",
            new Point(264, 114),
            new Size(102, 22),
            Olive,
            Color.White,
            () => feedback.Close());
        feedback.Controls.Add(btnDone);
        feedback.ShowDialog(this);
    }

    // ==================== HELPERS ====================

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

    private void ShowAnimalFeedback(string title, string subtitle, string buttonText, Action onDone)
    {
        using var feedback = new Form
        {
            Text = title,
            Size = new Size(390, 154),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.None,
            BackColor = CardBg,
            ShowInTaskbar = false
        };
        ApplyRoundedRegion(feedback, 14);
        feedback.Paint += (_, e) =>
            DrawRoundedBorder(e.Graphics, feedback.ClientRectangle, 14, BorderWarm, 1);

        feedback.Controls.Add(new Label
        {
            Text = "ANIMAL RECORDS",
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = AmberText,
            Location = new Point(24, 16),
            AutoSize = true
        });
        feedback.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(24, 38),
            AutoSize = true
        });
        feedback.Controls.Add(new Label
        {
            Text = subtitle,
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.DimGray,
            Location = new Point(24, 72),
            Size = new Size(342, 42),
            AutoSize = false,
            TextAlign = ContentAlignment.TopLeft,
            UseCompatibleTextRendering = true
        });

        int doneWidth = buttonText.Length > 10 ? 176 : 102;
        var btnDone = new Panel
        {
            Location = new Point(feedback.Width - doneWidth - 24, 114),
            Size = new Size(doneWidth, 26),
            BackColor = Olive,
            Cursor = Cursors.Hand
        };
        ApplyRoundedRegion(btnDone, 10);

        var lblDone = new Label
        {
            Text = buttonText,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Olive,
            AutoSize = false,
            Size = btnDone.Size,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        lblDone.Location = new Point(0, 0);
        btnDone.Controls.Add(lblDone);

        EventHandler doneHandler = (_, _) =>
        {
            feedback.Close();
            onDone();
        };
        btnDone.Click += doneHandler;
        lblDone.Click += doneHandler;
        feedback.Controls.Add(btnDone);
        feedback.ShowDialog(this);
    }

    private bool ConfirmDeleteAnimal(Animal pet)
    {
        using var confirm = new Form
        {
            Text = "Confirm Delete",
            Size = new Size(390, 154),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.None,
            BackColor = CardBg,
            ShowInTaskbar = false
        };
        ApplyRoundedRegion(confirm, 14);
        confirm.Paint += (_, e) =>
            DrawRoundedBorder(e.Graphics, confirm.ClientRectangle, 14, BorderWarm, 1);

        confirm.Controls.Add(new Label
        {
            Text = $"Delete {pet.Name}'s record?",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(24, 22),
            AutoSize = true
        });
        confirm.Controls.Add(new Label
        {
            Text = "This permanently deletes the animal record and all related adoption requests.",
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.DimGray,
            Location = new Point(24, 58),
            Size = new Size(342, 38),
            AutoSize = false,
            UseCompatibleTextRendering = true
        });

        var btnCancel = CreateFeedbackButton(
            "Cancel",
            new Point(176, 108),
            new Size(92, 26),
            InputBg,
            DarkText,
            () => confirm.DialogResult = DialogResult.Cancel);
        var btnDelete = CreateFeedbackButton(
            "Delete record",
            new Point(276, 108),
            new Size(90, 26),
            Color.Firebrick,
            Color.White,
            () => confirm.DialogResult = DialogResult.Yes);

        confirm.Controls.AddRange(new Control[] { btnCancel, btnDelete });
        return confirm.ShowDialog(this) == DialogResult.Yes;
    }

    private static Panel CreateFeedbackButton(
        string text, Point location, Size size, Color backColor, Color foreColor, Action onClick)
    {
        var button = new Panel
        {
            Location = location,
            Size = size,
            BackColor = backColor,
            Cursor = Cursors.Hand
        };
        ApplyRoundedRegion(button, 8);

        var label = new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            ForeColor = foreColor,
            BackColor = backColor,
            AutoSize = false,
            Size = size,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        label.Location = new Point(0, 0);
        button.Controls.Add(label);

        EventHandler handler = (_, _) => onClick();
        button.Click += handler;
        label.Click += handler;
        return button;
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

    private static TextBox AddFormField(Panel parent, string label, int top, string initial, bool isPassword = false)
    {
        parent.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, top), AutoSize = true });
        var txt = new TextBox { Text = initial, Location = new Point(26, top + 20), Width = parent.Width - 52, BackColor = InputBg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), UseSystemPasswordChar = isPassword };
        parent.Controls.Add(txt);
        return txt;
    }

    private sealed record ComboItem(string Label, string Value)
    {
        public override string ToString() => Label;
    }
}