using System.Drawing;
using System.Windows.Forms;
using PawHaven.Models;
using PawHaven.Services;

namespace PawHaven.UI;

public class MainForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color InputBg = ColorTranslator.FromHtml("#F3EFE6");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color GreenLeaf = ColorTranslator.FromHtml("#48700D");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

    private readonly ShelterManager _manager = new();
    private readonly SqlAuthRepository _authRepo = new();
    private readonly bool _isAdmin;
    private readonly Panel _contentHost = new();
    private readonly List<Button> _navButtons = new();
    private readonly Dictionary<string, string> _ageUnits = new(StringComparer.OrdinalIgnoreCase);

    private Animal? _selectedPetForProfile;

    public MainForm()
    {
        _isAdmin = UserSession.CurrentUser?.Role == "Admin";
        Text = $"PawHaven - Animal Shelter Management System ({UserSession.CurrentUser?.FullName})";
        Size = new Size(1240, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = CreamBg;

        BuildShell();
        if (_isAdmin) ShowAdminDashboard();
        else ShowAdopterHome();
    }

    private string GetAgeUnit(string animalId) =>
        _ageUnits.TryGetValue(animalId, out string? unit) ? unit : "Years";

    private string FormatAnimalAge(Animal pet)
    {
        string unit = GetAgeUnit(pet.AnimalId);
        string label = string.Equals(unit, "Months", StringComparison.OrdinalIgnoreCase)
            ? (pet.Age == 1 ? "month" : "months")
            : (pet.Age == 1 ? "year" : "years");
        return $"{pet.Age} {label}";
    }

    private void BuildShell()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Olive };
        topBar.Controls.Add(new Label
        {
            Text = "  🐾  PawHaven   |   Animal Shelter Management System",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(16, 14)
        });

        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 245,
            BackColor = _isAdmin ? Olive : CardBg,
            Padding = new Padding(14)
        };

        var lblPortal = new Label
        {
            Text = _isAdmin ? "🐾 Shelter Management\n     Admin Console" : "🐾 PawHaven\n     ADOPTER NAVIGATION",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = _isAdmin ? Color.White : DarkText,
            Location = new Point(14, 16),
            Size = new Size(215, 44)
        };
        sidebar.Controls.Add(lblPortal);

        int y = 78;
        if (_isAdmin)
        {
            var profileBox = new Panel
            {
                Location = new Point(14, y),
                Size = new Size(215, 52),
                BackColor = ColorTranslator.FromHtml("#626847")
            };
            profileBox.Controls.Add(new Label
            {
                Text = $"👤 {UserSession.CurrentUser?.FullName ?? "Jean Xandra M. Rendon"}\n     Lead Shelter Administrator",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(8, 8),
                Size = new Size(200, 38)
            });
            sidebar.Controls.Add(profileBox);
            y += 66;

            AddNavButton(sidebar, "📊  Dashboard Overview", ref y, ShowAdminDashboard);
            AddNavButton(sidebar, "🐾  Animal Records", ref y, ShowAdminAnimals);
            AddNavButton(sidebar, "📄  Adoptions", ref y, ShowAdminAdoptions);
            AddNavButton(sidebar, "👥  Adopter Directory", ref y, ShowAdminAdopters);
            AddNavButton(sidebar, "⚙️  Settings", ref y, ShowAdminSettings);

            var btnReg = new Button
            {
                Text = "+ Register New Animal",
                Location = new Point(14, 525),
                Size = new Size(215, 40),
                BackColor = Orange,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Click += (_, _) =>
            {
                using var f = new AnimalForm();
                if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
                {
                    _manager.AddAnimal(f.Result);
                    if (!string.IsNullOrWhiteSpace(f.Result.AnimalId))
                        _ageUnits[f.Result.AnimalId] = f.SelectedAgeUnit;
                    ShowAdminAnimals();
                }
            };
            sidebar.Controls.Add(btnReg);
        }
        else
        {
            AddNavButton(sidebar, "🏠  Dogs & Cats", ref y, ShowAdopterHome);
            AddNavButton(sidebar, "🔍  Browse Pets", ref y, () => ShowAdopterBrowse("All"));
            AddNavButton(sidebar, "📋  Pet Profile", ref y, () => ShowPetProfile(_selectedPetForProfile ?? _manager.GetAllAnimals().FirstOrDefault()));
            AddNavButton(sidebar, "💛  Adoption Form", ref y, () => ShowAdoptionForm(_selectedPetForProfile));

            var processBox = new Panel
            {
                Location = new Point(14, 300),
                Size = new Size(215, 155),
                BackColor = Olive
            };
            processBox.Controls.Add(new Label
            {
                Text = "ⓘ Adoption Process\n\n1. Choose a pet\n2. Review health notes\n3. Submit adopter details\n4. Staff verifies & approves!",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = Color.White,
                Location = new Point(12, 12),
                Size = new Size(192, 132)
            });
            sidebar.Controls.Add(processBox);
        }

        var btnSwitch = new Button
        {
            Text = "↪ Switch Role / Logout",
            Location = new Point(14, 575),
            Size = new Size(215, 38),
            BackColor = _isAdmin ? ColorTranslator.FromHtml("#626847") : InputBg,
            ForeColor = _isAdmin ? Color.White : DarkText,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSwitch.FlatAppearance.BorderSize = 0;
        btnSwitch.Click += (_, _) => { UserSession.Clear(); Close(); };
        sidebar.Controls.Add(btnSwitch);

        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = CreamBg;
        _contentHost.AutoScroll = true;
        _contentHost.Padding = new Padding(22);

        Controls.Add(_contentHost);
        Controls.Add(sidebar);
        Controls.Add(topBar);
    }

    private void AddNavButton(Panel sidebar, string text, ref int y, Action onClick)
    {
        var btn = new Button
        {
            Text = "  " + text,
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(14, y),
            Size = new Size(215, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = _isAdmin ? Olive : CardBg,
            ForeColor = _isAdmin ? Color.White : DarkText,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) =>
        {
            HighlightNav(btn);
            onClick();
        };
        _navButtons.Add(btn);
        sidebar.Controls.Add(btn);
        y += 44;
    }

    private void HighlightNav(Button active)
    {
        foreach (var b in _navButtons)
        {
            b.BackColor = b == active ? Orange : (_isAdmin ? Olive : CardBg);
            b.ForeColor = b == active ? Color.White : (_isAdmin ? Color.White : DarkText);
        }
    }

    // ==================== ADOPTER PORTAL VIEWS ====================

    private void ShowAdopterHome()
    {
        _contentHost.Controls.Clear();
        var animals = _manager.GetAllAnimals();
        int dogAvail = animals.Count(a => a is Dog && a.IsAvailable());
        int catAvail = animals.Count(a => a is Cat && a.IsAvailable());

        var hero = new Panel { Location = new Point(22, 20), Size = new Size(920, 155), BackColor = Olive };
        hero.Controls.Add(new Label
        {
            Text = "Find Your New Best Friend",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(26, 22),
            AutoSize = true
        });
        hero.Controls.Add(new Label
        {
            Text = "Every rescued dog and cat at PawHaven is health-checked, loved, and waiting for a forever home.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = ColorTranslator.FromHtml("#EAECE2"),
            Location = new Point(28, 66),
            AutoSize = true
        });
        var btnExplore = new Button
        {
            Text = "Browse All Available Pets  →",
            Location = new Point(28, 102),
            Size = new Size(230, 36),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };
        btnExplore.FlatAppearance.BorderSize = 0;
        btnExplore.Click += (_, _) => ShowAdopterBrowse("All");
        hero.Controls.Add(btnExplore);

        var catDogs = MakeCategoryCard($"🐶 Dogs ({dogAvail} Available)", "Loyal, energetic mixes, and gentle companions of all sizes.",
            "Meet the dogs  →", new Point(22, 195), () => ShowAdopterBrowse("Dog"));
        var catCats = MakeCategoryCard($"🐱 Cats ({catAvail} Available)", "Affectionate, playful, and indoor-ready rescued cats.",
            "Meet the cats  →", new Point(490, 195), () => ShowAdopterBrowse("Cat"));

        _contentHost.Controls.AddRange(new Control[] { hero, catDogs, catCats });
    }

    private static Panel MakeCategoryCard(string title, string desc, string cta, Point loc, Action onClick)
    {
        var p = new Panel { Location = loc, Size = new Size(452, 150), BackColor = CardBg };
        p.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(20, 18), AutoSize = true });
        p.Controls.Add(new Label { Text = desc, Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(20, 52), Size = new Size(410, 42) });
        var btn = new Button { Text = cta, Location = new Point(20, 100), Size = new Size(165, 34), BackColor = Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) => onClick();
        p.Controls.Add(btn);
        return p;
    }

    private void ShowAdopterBrowse(string species)
    {
        _contentHost.Controls.Clear();
        var lblHeader = new Label { Text = "All Shelter Animals", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(22, 18), AutoSize = true };
        var txtSearch = new TextBox { PlaceholderText = "Filter by name, breed, size, or coat color...", Location = new Point(22, 58), Width = 420, Font = new Font("Segoe UI", 10) };
        var cboSpecies = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(455, 58), Width = 130, Font = new Font("Segoe UI", 10) };
        cboSpecies.Items.AddRange(new object[] { "All", "Dog", "Cat" });
        cboSpecies.SelectedItem = species;

        var flow = new FlowLayoutPanel { Location = new Point(22, 100), Size = new Size(930, 560), AutoScroll = true };

        void RenderCards()
        {
            flow.Controls.Clear();
            var pets = _manager.SearchAnimals(txtSearch.Text, cboSpecies.Text, AnimalStatus.Available);
            foreach (var pet in pets)
            {
                var card = new Panel { Size = new Size(285, 225), Margin = new Padding(0, 0, 18, 18), BackColor = CardBg };
                card.Controls.Add(new Label { Text = $"● {pet.Status}   [{pet.AnimalId}]", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(14, 12), AutoSize = true });
                card.Controls.Add(new Label { Text = $"{(pet is Dog ? "🐶" : "🐱")} {pet.Name}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(14, 42), AutoSize = true });
                card.Controls.Add(new Label { Text = $"{pet.Breed}\n{FormatAnimalAge(pet)} • {pet.Gender}", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(14, 76), Size = new Size(255, 42) });

                string attr = pet is Dog d ? $"Size: {d.Size}" : pet is Cat c ? $"Color: {c.Color}" : "";
                card.Controls.Add(new Label { Text = attr, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = DarkText, BackColor = InputBg, Location = new Point(14, 125), Size = new Size(160, 24), TextAlign = ContentAlignment.MiddleCenter });

                var btnView = new Button { Text = "View Profile", Location = new Point(14, 168), Size = new Size(120, 36), BackColor = InputBg, ForeColor = DarkText, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
                btnView.FlatAppearance.BorderSize = 0;
                btnView.Click += (_, _) => { _selectedPetForProfile = pet; ShowPetProfile(pet); };

                var btnAdopt = new Button { Text = "Adopt", Location = new Point(145, 168), Size = new Size(120, 36), BackColor = Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
                btnAdopt.FlatAppearance.BorderSize = 0;
                btnAdopt.Click += (_, _) => { _selectedPetForProfile = pet; ShowAdoptionForm(pet); };

                card.Controls.AddRange(new Control[] { btnView, btnAdopt });
                flow.Controls.Add(card);
            }
        }

        txtSearch.TextChanged += (_, _) => RenderCards();
        cboSpecies.SelectedIndexChanged += (_, _) => RenderCards();
        RenderCards();

        _contentHost.Controls.AddRange(new Control[] { lblHeader, txtSearch, cboSpecies, flow });
    }

    private void ShowPetProfile(Animal? pet)
    {
        if (pet == null)
        {
            ShowAdopterBrowse("All");
            return;
        }

        _contentHost.Controls.Clear();
        var card = new Panel { Location = new Point(22, 24), Size = new Size(900, 430), BackColor = CardBg };
        card.Controls.Add(new Label { Text = $"{pet.GetAnimalType().ToUpper()}  •  Record ID: {pet.AnimalId}", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Olive, Location = new Point(30, 24), AutoSize = true });
        card.Controls.Add(new Label { Text = $"{(pet is Dog ? "🐶" : "🐱")}  {pet.Name}", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 52), AutoSize = true });
        card.Controls.Add(new Label { Text = $"{pet.Breed}   |   Age: {FormatAnimalAge(pet)}   |   Gender: {pet.Gender}   |   {(pet is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)pet).Color}")}", Font = new Font("Segoe UI", 10.5f), ForeColor = Color.DimGray, Location = new Point(30, 106), AutoSize = true });
        card.Controls.Add(new Label { Text = $"Admitted on: {pet.DateAdmitted:yyyy-MM-dd}   |   Status: {pet.Status}", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(30, 140), AutoSize = true });

        var notesBox = new Panel { Location = new Point(30, 180), Size = new Size(830, 130), BackColor = ColorTranslator.FromHtml("#EEF1E6") };
        notesBox.Controls.Add(new Label { Text = "🩺 Health & Care Notes\n\n" + pet.HealthNotes, Font = new Font("Segoe UI", 10), ForeColor = DarkText, Location = new Point(18, 16), Size = new Size(790, 96) });

        var btnApply = new Button { Text = $"♡ Apply to Adopt {pet.Name}", Location = new Point(30, 336), Size = new Size(830, 48), BackColor = Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Enabled = pet.IsAvailable() };
        btnApply.FlatAppearance.BorderSize = 0;
        btnApply.Click += (_, _) => ShowAdoptionForm(pet);

        card.Controls.AddRange(new Control[] { notesBox, btnApply });
        _contentHost.Controls.Add(card);
    }

    private void ShowAdoptionForm(Animal? preselected)
    {
        _contentHost.Controls.Clear();
        var available = _manager.GetAllAnimals().Where(a => a.IsAvailable()).ToList();

        var formCard = new Panel { Location = new Point(22, 20), Size = new Size(580, 560), BackColor = CardBg };
        formCard.Controls.Add(new Label { Text = "Adoption Application", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 20), AutoSize = true });
        formCard.Controls.Add(new Label { Text = "Complete your adopter profile below. Your request will be saved to MySQL for Shelter Staff review.", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, Location = new Point(26, 56), Size = new Size(520, 34) });

        var cboPet = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(26, 120), Width = 520, Font = new Font("Segoe UI", 10) };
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

        var btnSubmit = new Button { Text = "➤ Submit Adoption Application", Location = new Point(26, 450), Size = new Size(520, 46), BackColor = Orange, ForeColor = Color.White, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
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
            MessageBox.Show($"Application recorded in MySQL!\nTransaction ID: {trxId}\nStatus: Pending", "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowAdopterBrowse("All");
        };

        formCard.Controls.Add(new Label { Text = "Select Available Pet *", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = DarkText, Location = new Point(26, 98), AutoSize = true });
        formCard.Controls.AddRange(new Control[] { cboPet, btnSubmit });
        _contentHost.Controls.Add(formCard);
    }

    // ==================== ADMIN PORTAL VIEWS ====================

    private Panel BuildKpiRow()
    {
        var animals = _manager.GetAllAnimals();
        int total = animals.Count;
        int avail = animals.Count(a => a.Status == AnimalStatus.Available);
        int care = animals.Count(a => a.Status == AnimalStatus.UnderCare);
        int adopted = animals.Count(a => a.Status == AnimalStatus.Adopted);

        var row = new Panel { Location = new Point(22, 16), Size = new Size(920, 108) };
        row.Controls.Add(MakeKpiCard("Total Rescues", total.ToString(), "Dogs & Cats in shelter", DarkText, 0));
        row.Controls.Add(MakeKpiCard("Available", avail.ToString(), "Ready for Adoption", GreenLeaf, 234));
        row.Controls.Add(MakeKpiCard("Under Care", care.ToString(), "Medical / recovery", Orange, 468));
        row.Controls.Add(MakeKpiCard("Adopted", adopted.ToString(), "Forever homes found", Olive, 702));
        return row;
    }

    private static Panel MakeKpiCard(string title, string count, string sub, Color accent, int left)
    {
        var p = new Panel { Location = new Point(left, 0), Size = new Size(218, 102), BackColor = CardBg };
        p.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.DimGray,
            Location = new Point(14, 10),
            AutoSize = true
        });
        p.Controls.Add(new Label
        {
            Text = count,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = accent,
            Location = new Point(12, 30),
            AutoSize = true
        });
        p.Controls.Add(new Label
        {
            Text = sub,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.DimGray,
            Location = new Point(14, 72),
            Size = new Size(192, 22),
            AutoSize = false
        });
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

        var popPanel = new Panel { Location = new Point(620, 140), Size = new Size(322, 220), BackColor = CardBg };
        popPanel.Controls.Add(new Label { Text = "Shelter Population Breakdown", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 18), AutoSize = true });
        popPanel.Controls.Add(new Label { Text = $"🐶 Dogs ({dogs})  —  {dogPct}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Orange, Location = new Point(18, 68), AutoSize = true });
        popPanel.Controls.Add(new Label { Text = $"🐱 Cats ({cats})  —  {catPct}%", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = GreenLeaf, Location = new Point(18, 112), AutoSize = true });

        _contentHost.Controls.AddRange(new Control[] { kpis, recentPanel, popPanel });
    }

    private void ShowAdminAnimals()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();

        var card = new Panel { Location = new Point(22, 140), Size = new Size(920, 500), BackColor = CardBg };
        card.Controls.Add(new Label { Text = "Animal Record Management", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });

        var txtSearch = new TextBox { PlaceholderText = "Search ID, name, breed...", Location = new Point(18, 54), Width = 280 };
        var btnAdd = new Button { Text = "+ Add Animal", Location = new Point(540, 50), Size = new Size(115, 32), BackColor = Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        var btnEdit = new Button { Text = "Edit Selected", Location = new Point(665, 50), Size = new Size(115, 32), BackColor = Olive, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        var btnDel = new Button { Text = "Delete", Location = new Point(790, 50), Size = new Size(105, 32), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        btnAdd.FlatAppearance.BorderSize = btnEdit.FlatAppearance.BorderSize = btnDel.FlatAppearance.BorderSize = 0;

        var grid = new DataGridView
        {
            Location = new Point(18, 96),
            Size = new Size(880, 380),
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        void LoadGrid()
        {
            grid.DataSource = _manager.SearchAnimals(txtSearch.Text).Select(a => new
            {
                a.AnimalId,
                a.Name,
                Species = a.GetAnimalType(),
                a.Breed,
                Attribute = a is Dog d ? $"Size: {d.Size}" : $"Color: {((Cat)a).Color}",
                Age = FormatAnimalAge(a),
                a.Gender,
                a.Status,
                a.HealthNotes
            }).ToList();
        }

        txtSearch.TextChanged += (_, _) => LoadGrid();
        btnAdd.Click += (_, _) =>
        {
            using var f = new AnimalForm();
            if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
            {
                _manager.AddAnimal(f.Result);
                if (!string.IsNullOrWhiteSpace(f.Result.AnimalId))
                    _ageUnits[f.Result.AnimalId] = f.SelectedAgeUnit;
                LoadGrid();
            }
        };
        btnEdit.Click += (_, _) =>
        {
            string? id = grid.CurrentRow?.Cells["AnimalId"].Value?.ToString();
            var existing = id == null ? null : _manager.GetAnimalById(id);
            if (existing == null) return;
            using var f = new AnimalForm(existing, GetAgeUnit(existing.AnimalId));
            if (f.ShowDialog(this) == DialogResult.OK && f.Result != null)
            {
                _manager.UpdateAnimal(f.Result);
                _ageUnits[f.Result.AnimalId] = f.SelectedAgeUnit;
                LoadGrid();
            }
        };
        btnDel.Click += (_, _) =>
        {
            string? id = grid.CurrentRow?.Cells["AnimalId"].Value?.ToString();
            if (id == null) return;
            if (MessageBox.Show($"Delete record {id} from MySQL?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _manager.DeleteAnimal(id);
                _ageUnits.Remove(id);
                LoadGrid();
            }
        };

        LoadGrid();
        card.Controls.AddRange(new Control[] { txtSearch, btnAdd, btnEdit, btnDel, grid });
        _contentHost.Controls.AddRange(new Control[] { kpis, card });
    }

    private void ShowAdminAdoptions()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();

        var card = new Panel { Location = new Point(22, 140), Size = new Size(920, 500), BackColor = CardBg };
        card.Controls.Add(new Label { Text = "Adoption Transactions (Auto-Sync Animal Status: ON)", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });

        var grid = new DataGridView
        {
            Location = new Point(18, 96),
            Size = new Size(880, 380),
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        var btnApprove = new Button { Text = "Approve", Location = new Point(18, 52), Size = new Size(110, 32), BackColor = Orange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        var btnComplete = new Button { Text = "Complete (Mark Adopted)", Location = new Point(138, 52), Size = new Size(195, 32), BackColor = GreenLeaf, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(343, 52), Size = new Size(100, 32), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        btnApprove.FlatAppearance.BorderSize = btnComplete.FlatAppearance.BorderSize = btnCancel.FlatAppearance.BorderSize = 0;

        void LoadGrid()
        {
            grid.DataSource = _manager.GetAllAdoptions().Select(t => new
            {
                t.AdoptionId,
                Date = t.AdoptionDate.ToString("yyyy-MM-dd"),
                t.AnimalId,
                Animal = t.AnimalName,
                Adopter = t.AdopterName,
                Contact = t.AdopterContact,
                t.Status,
                t.Notes
            }).ToList();
        }

        void ChangeSelectedStatus(AdoptionStatus status)
        {
            string? trxId = grid.CurrentRow?.Cells["AdoptionId"].Value?.ToString();
            string? animalId = grid.CurrentRow?.Cells["AnimalId"].Value?.ToString();
            if (trxId == null || animalId == null) return;
            _manager.UpdateAdoptionStatus(trxId, animalId, status);
            ShowAdminAdoptions();
        }

        btnApprove.Click += (_, _) => ChangeSelectedStatus(AdoptionStatus.Approved);
        btnComplete.Click += (_, _) => ChangeSelectedStatus(AdoptionStatus.Completed);
        btnCancel.Click += (_, _) => ChangeSelectedStatus(AdoptionStatus.Cancelled);

        LoadGrid();
        card.Controls.AddRange(new Control[] { btnApprove, btnComplete, btnCancel, grid });
        _contentHost.Controls.AddRange(new Control[] { kpis, card });
    }

    private void ShowAdminAdopters()
    {
        _contentHost.Controls.Clear();
        var kpis = BuildKpiRow();

        var card = new Panel { Location = new Point(22, 140), Size = new Size(920, 500), BackColor = CardBg };
        card.Controls.Add(new Label { Text = "Adopter Directory", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });

        var flow = new FlowLayoutPanel { Location = new Point(18, 58), Size = new Size(880, 420), AutoScroll = true };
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

        var profileCard = new Panel { Location = new Point(22, 140), Size = new Size(450, 390), BackColor = CardBg };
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
                MessageBox.Show("Admin profile updated in MySQL!", "Settings Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else MessageBox.Show(err, "Error");
        };
        profileCard.Controls.Add(btnSaveProfile);

        var passCard = new Panel { Location = new Point(492, 140), Size = new Size(450, 390), BackColor = CardBg };
        passCard.Controls.Add(new Label { Text = "2. Change Password & Security", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = DarkText, Location = new Point(18, 16), AutoSize = true });
        var txtCur = AddFormField(passCard, "Current Password", 56, "", isPassword: true);
        var txtNew = AddFormField(passCard, "New Password (min. 6 chars)", 122, "", isPassword: true);
        var txtConf = AddFormField(passCard, "Confirm New Password", 188, "", isPassword: true);

        var btnUpdatePass = new Button { Text = "Update Admin Password", Location = new Point(18, 265), Size = new Size(410, 38), BackColor = Olive, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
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
                MessageBox.Show("Admin password updated in MySQL!", "Security Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCur.Clear(); txtNew.Clear(); txtConf.Clear();
            }
            else MessageBox.Show(err, "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        passCard.Controls.Add(btnUpdatePass);

        _contentHost.Controls.AddRange(new Control[] { kpis, profileCard, passCard });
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