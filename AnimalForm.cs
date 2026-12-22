<<<<<<< HEAD
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawHaven.Models;

namespace PawHaven.UI;

public class AnimalForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color OliveDark = ColorTranslator.FromHtml("#626847");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color InputBg = ColorTranslator.FromHtml("#FFFFFF");
    private static readonly Color BorderWarm = ColorTranslator.FromHtml("#E2DDD0");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color TulipGold = ColorTranslator.FromHtml("#E2B231");
    private static readonly Color AmberText = ColorTranslator.FromHtml("#BC6402");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");
    private static readonly Color MutedText = ColorTranslator.FromHtml("#7A756B");

    private readonly Animal? _existing;
    private readonly bool _isEdit;

    private readonly ComboBox cboType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtName = new();
    private readonly TextBox txtBreed = new();
    private readonly Label lblExtra = new() { Text = "Size (Dog Attribute) *", AutoSize = true, UseMnemonic = false };
    private readonly ComboBox cboDogSize = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtCatColor = new();
    private readonly TextBox txtAge = new();
    private readonly ComboBox cboAgeUnit = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboGender = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtHealth = new();

    private readonly Panel _photoPreview = new();
    private Image? _selectedPhoto;
    private string? _selectedPhotoPath;

    public Animal? Result { get; private set; }
    public string SelectedAgeUnit { get; private set; } = "Years";
    public string? SelectedPhotoPath => _selectedPhotoPath;

    public AnimalForm(Animal? existing = null, string? initialAgeUnit = null)
    {
        _existing = existing;
        _isEdit = existing != null;

        Text = _isEdit ? $"Edit Animal — {existing!.AnimalId}" : "Register New Animal — PawHaven";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(600, 690);
        BackColor = CardBg;

        BuildLayout();
        ConfigureControls();
        LoadExisting(initialAgeUnit);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawRoundedBorder(e.Graphics, ClientRectangle, 2, BorderWarm, 2);
    }

    private void BuildLayout()
    {
        // Top Header (y = 0..74)
        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(600, 74),
            BackColor = Olive
        };

        var lblEyebrow = new Label
        {
            Text = "SHELTER MANAGEMENT",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = TulipGold,
            Location = new Point(22, 13),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblTitle = new Label
        {
            Text = _isEdit ? "Edit Animal Record" : "Register New Animal",
            Font = new Font("Segoe UI", 16.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 32),
            AutoSize = true,
            UseMnemonic = false
        };

        var btnCloseX = new Button
        {
            Text = "✕",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Olive,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(36, 36),
            Location = new Point(546, 19),
            Cursor = Cursors.Hand
        };
        btnCloseX.FlatAppearance.BorderSize = 0;
        btnCloseX.FlatAppearance.MouseOverBackColor = OliveDark;
        btnCloseX.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        header.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, btnCloseX });

        // Body Area (y = 74..622)
        var body = new Panel
        {
            Location = new Point(0, 74),
            Size = new Size(600, 548),
            BackColor = CardBg
        };

        // Animal Profile Picture Box
        var photoCard = new Panel
        {
            Location = new Point(22, 14),
            Size = new Size(556, 108),
            BackColor = CreamBg
        };
        photoCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, photoCard.ClientRectangle, 10, BorderWarm, 1);

        _photoPreview.Location = new Point(14, 13);
        _photoPreview.Size = new Size(82, 82);
        _photoPreview.BackColor = InputBg;
        _photoPreview.Paint += PaintPhotoPreview;

        var lblPhotoTitle = new Label
        {
            Text = "Animal Profile Picture",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(110, 12),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblPhotoDesc = new Label
        {
            Text = "Upload a clear photo.",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = MutedText,
            Location = new Point(110, 35),
            Size = new Size(428, 28),
            UseMnemonic = false
        };

        var btnUploadPhoto = new Button
        {
            Text = "⬆  Upload Photo",
            Size = new Size(132, 31),
            Location = new Point(110, 64),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUploadPhoto.FlatAppearance.BorderSize = 0;
        btnUploadPhoto.Click += (_, _) => UploadPhoto();

        var btnUseSample = new Button
        {
            Text = "Use Sample Photo",
            Size = new Size(134, 31),
            Location = new Point(250, 64),
            BackColor = InputBg,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUseSample.FlatAppearance.BorderColor = BorderWarm;
        btnUseSample.FlatAppearance.BorderSize = 1;
        btnUseSample.Click += (_, _) => UseSamplePhoto();

        photoCard.Controls.AddRange(new Control[]
        {
            _photoPreview, lblPhotoTitle, lblPhotoDesc, btnUploadPhoto, btnUseSample
        });

        // Row 1: Species * | Animal Name *
        AddFieldLabel(body, "Species *", new Point(22, 134), DarkText);
        StyleCombo(cboType, new Point(22, 156), new Size(268, 36));
        body.Controls.Add(cboType);

        AddFieldLabel(body, "Animal Name *", new Point(308, 134), DarkText);
        StyleTextBox(txtName, new Point(308, 156), new Size(270, 36), "e.g. Bantay");
        body.Controls.Add(txtName);

        // Row 2: Breed * | Size (Dog Attribute) * / Cat Color *
        AddFieldLabel(body, "Breed *", new Point(22, 204), DarkText);
        StyleTextBox(txtBreed, new Point(22, 226), new Size(268, 36), "e.g. Aspin / Puspin");
        body.Controls.Add(txtBreed);

        lblExtra.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblExtra.ForeColor = AmberText;
        lblExtra.Location = new Point(308, 204);
        body.Controls.Add(lblExtra);

        StyleCombo(cboDogSize, new Point(308, 226), new Size(270, 36));
        StyleTextBox(txtCatColor, new Point(308, 226), new Size(270, 36), "e.g. Orange Tabby");
        txtCatColor.Visible = false;
        body.Controls.AddRange(new Control[] { cboDogSize, txtCatColor });

        // Row 3: Age * | Gender * | Shelter Status
        AddFieldLabel(body, "Age *", new Point(22, 274), DarkText);
        StyleTextBox(txtAge, new Point(22, 296), new Size(102, 36), "e.g. 1 yr");
        StyleCombo(cboAgeUnit, new Point(130, 296), new Size(92, 36));
        body.Controls.AddRange(new Control[] { txtAge, cboAgeUnit });

        AddFieldLabel(body, "Gender *", new Point(232, 274), DarkText);
        StyleCombo(cboGender, new Point(232, 296), new Size(164, 36));
        body.Controls.Add(cboGender);

        AddFieldLabel(body, "Shelter Status", new Point(406, 274), DarkText);
        StyleCombo(cboStatus, new Point(406, 296), new Size(172, 36));
        body.Controls.Add(cboStatus);

        // Row 4: Health & Vaccination Notes *
        AddFieldLabel(body, "Health & Vaccination Notes *", new Point(22, 344), DarkText);
        txtHealth.Multiline = true;
        txtHealth.Location = new Point(22, 366);
        txtHealth.Size = new Size(556, 86);
        txtHealth.BackColor = InputBg;
        txtHealth.ForeColor = DarkText;
        txtHealth.Font = new Font("Segoe UI", 9.5f);
        txtHealth.BorderStyle = BorderStyle.FixedSingle;
        txtHealth.PlaceholderText = "Vaccines, spay/neuter status, medical notes...";
        body.Controls.Add(txtHealth);

        body.Controls.Add(photoCard);

        // Bottom Footer (y = 622..690)
        var footer = new Panel
        {
            Location = new Point(0, 622),
            Size = new Size(600, 68),
            BackColor = CardBg
        };
        footer.Paint += (_, e) =>
        {
            using var pen = new Pen(BorderWarm, 1);
            e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
        };

        var btnCancel = new Button
        {
            Text = "Cancel",
            Size = new Size(104, 38),
            Location = new Point(316, 15),
            BackColor = CardBg,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        btnCancel.FlatAppearance.BorderColor = BorderWarm;
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = CreamBg;

        var btnSave = new Button
        {
            Text = _isEdit ? "Save Changes" : "Register Animal",
            Size = new Size(150, 38),
            Location = new Point(428, 15),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += OnSave;

        footer.Controls.AddRange(new Control[] { btnCancel, btnSave });
        CancelButton = btnCancel;

        Controls.AddRange(new Control[] { header, body, footer });
    }

    private void ConfigureControls()
    {
        cboType.Items.Clear();
        cboType.Items.AddRange(new object[] { "Dog", "Cat" });

        cboDogSize.Items.Clear();
        cboDogSize.Items.AddRange(new object[] { "Small", "Medium", "Large" });

        cboAgeUnit.Items.Clear();
        cboAgeUnit.Items.AddRange(new object[] { "Years", "Months" });

        cboGender.Items.Clear();
        cboGender.Items.AddRange(new object[] { "Male", "Female", "Unknown" });

        cboStatus.DataSource = Enum.GetValues<AnimalStatus>();

        cboType.SelectedIndexChanged += (_, _) =>
        {
            bool isDog = IsDogSelected();
            lblExtra.Text = isDog ? "Size *" : "Color *";
            cboDogSize.Visible = isDog;
            txtCatColor.Visible = !isDog;
            _photoPreview.Invalidate();
        };
    }

    private void LoadExisting(string? initialAgeUnit)
    {
        string unit = initialAgeUnit is "Months" or "Years" ? initialAgeUnit : "Years";
        cboAgeUnit.SelectedItem = unit;

        if (_existing == null)
        {
            cboType.SelectedIndex = 0;
            cboDogSize.SelectedIndex = 1; // Medium
            cboGender.SelectedIndex = 0; // Male
            cboStatus.SelectedItem = AnimalStatus.Available;
            return;
        }

        bool isDog = _existing is Dog || string.Equals(_existing.GetAnimalType(), "Dog", StringComparison.OrdinalIgnoreCase);
        cboType.SelectedIndex = isDog ? 0 : 1;
        cboType.Enabled = !_isEdit;

        txtName.Text = _existing.Name;
        txtBreed.Text = _existing.Breed;
        txtAge.Text = _existing.Age > 0 ? _existing.Age.ToString() : "";
        cboGender.SelectedItem = cboGender.Items.Cast<object>().FirstOrDefault(
            item => string.Equals(item.ToString(), _existing.Gender, StringComparison.OrdinalIgnoreCase)) ?? "Unknown";
        cboStatus.SelectedItem = _existing.Status;
        txtHealth.Text = _existing.HealthNotes;

        if (!string.IsNullOrWhiteSpace(_existing.PhotoPath) && File.Exists(_existing.PhotoPath))
        {
            try
            {
                using var stream = File.OpenRead(_existing.PhotoPath);
                using var loaded = Image.FromStream(stream);
                _selectedPhoto?.Dispose();
                _selectedPhoto = new Bitmap(loaded);
                _selectedPhotoPath = _existing.PhotoPath;
                _photoPreview.Invalidate();
            }
            catch
            {
                _selectedPhoto = null;
                _selectedPhotoPath = null;
            }
        }

        if (_existing is Dog dog)
        {
            var matchedSize = cboDogSize.Items.Cast<object>().FirstOrDefault(
                item => string.Equals(item.ToString(), dog.Size, StringComparison.OrdinalIgnoreCase));
            if (matchedSize != null)
                cboDogSize.SelectedItem = matchedSize;
            else if (!string.IsNullOrWhiteSpace(dog.Size))
                cboDogSize.Text = dog.Size;
            else
                cboDogSize.SelectedIndex = 1;
        }
        else if (_existing is Cat cat)
        {
            txtCatColor.Text = cat.Color;
        }
    }

    private bool IsDogSelected() => cboType.SelectedIndex != 1;

    private void UploadPhoto()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select Animal Profile Picture",
            Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            using var loaded = Image.FromStream(stream);
            _selectedPhoto?.Dispose();
            _selectedPhoto = new Bitmap(loaded);
            _selectedPhotoPath = dialog.FileName;
            _photoPreview.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load image: {ex.Message}", "Photo Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UseSamplePhoto()
    {
        _selectedPhoto?.Dispose();
        _selectedPhoto = null;
        _selectedPhotoPath = null;
        _photoPreview.Invalidate();
    }

    private void PaintPhotoPreview(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, _photoPreview.Width - 2, _photoPreview.Height - 2);
        using var path = CreateRoundedPath(rect, 10);
        using var pen = new Pen(OliveDark, 1.5f) { DashStyle = DashStyle.Dash };
        e.Graphics.DrawPath(pen, path);

        if (_selectedPhoto != null)
        {
            e.Graphics.DrawImage(_selectedPhoto, new Rectangle(6, 6, _photoPreview.Width - 12, _photoPreview.Height - 12));
            return;
        }

        string emoji = IsDogSelected() ? "🐕" : "🐈";
        using var font = new Font("Segoe UI Emoji", 28);
        SizeF textSize = e.Graphics.MeasureString(emoji, font);
        float x = (_photoPreview.Width - textSize.Width) / 2f;
        float y = (_photoPreview.Height - textSize.Height) / 2f;
        e.Graphics.DrawString(emoji, font, Brushes.Black, x, y);
    }

    private int ParseAgeValue()
    {
        string raw = txtAge.Text.Trim();
        if (string.IsNullOrEmpty(raw))
            throw new ArgumentException("Age is required.");

        string digitsOnly = new string(raw.TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());
        if (!double.TryParse(digitsOnly, out double parsed) || double.IsNaN(parsed) || double.IsInfinity(parsed))
            throw new ArgumentException("Please enter a valid number for Age.");

        if (parsed < 0)
            throw new ArgumentException("Age cannot be negative.");

        return (int)Math.Round(parsed);
    }

    private void OnSave(object? sender, EventArgs e)
    {
        try
        {
            bool isDog = IsDogSelected();
            int age = ParseAgeValue();
            string unit = cboAgeUnit.SelectedItem?.ToString() ?? "Years";

            Animal animal;
            if (isDog)
            {
                string dogSize = (cboDogSize.SelectedItem?.ToString() ?? cboDogSize.Text).Trim();
                if (string.IsNullOrWhiteSpace(dogSize))
                    throw new ArgumentException("Dog size is required.");

                animal = new Dog { Size = dogSize };
            }
            else
            {
                string catColor = txtCatColor.Text.Trim();
                if (string.IsNullOrWhiteSpace(catColor))
                    throw new ArgumentException("Cat color is required.");

                animal = new Cat { Color = catColor };
            }

            animal.AnimalId = _existing?.AnimalId ?? "";
            animal.Name = txtName.Text;
            animal.Breed = txtBreed.Text;
            animal.Age = age;
            animal.Gender = cboGender.SelectedItem?.ToString() ?? "Unknown";
            animal.Status = cboStatus.SelectedItem is AnimalStatus st ? st : AnimalStatus.Available;
            animal.HealthNotes = txtHealth.Text.Trim();
            animal.PhotoPath = _selectedPhotoPath;
            animal.DateAdmitted = _existing?.DateAdmitted ?? DateTime.Now;

            SelectedAgeUnit = unit;
            Result = animal;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void AddFieldLabel(Control parent, string text, Point location, Color color)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = color,
            Location = location,
            AutoSize = true,
            UseMnemonic = false
        });
    }

    private static void StyleTextBox(TextBox box, Point location, Size size, string placeholder)
    {
        box.Location = location;
        box.Size = size;
        box.BackColor = InputBg;
        box.ForeColor = DarkText;
        box.Font = new Font("Segoe UI", 9.5f);
        box.BorderStyle = BorderStyle.FixedSingle;
        box.PlaceholderText = placeholder;
    }

    private static void StyleCombo(ComboBox combo, Point location, Size size)
    {
        combo.Location = location;
        combo.Size = size;
        combo.BackColor = InputBg;
        combo.ForeColor = DarkText;
        combo.Font = new Font("Segoe UI", 9.5f);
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
        int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        int d = r * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _selectedPhoto?.Dispose();
        }
        base.Dispose(disposing);
    }
=======
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PawHaven.Models;

namespace PawHaven.UI;

public class AnimalForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color OliveDark = ColorTranslator.FromHtml("#626847");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color InputBg = ColorTranslator.FromHtml("#FFFFFF");
    private static readonly Color BorderWarm = ColorTranslator.FromHtml("#E2DDD0");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color TulipGold = ColorTranslator.FromHtml("#E2B231");
    private static readonly Color AmberText = ColorTranslator.FromHtml("#BC6402");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");
    private static readonly Color MutedText = ColorTranslator.FromHtml("#7A756B");

    private readonly Animal? _existing;
    private readonly bool _isEdit;

    private readonly ComboBox cboType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtName = new();
    private readonly TextBox txtBreed = new();
    private readonly Label lblExtra = new() { Text = "Size (Dog Attribute) *", AutoSize = true, UseMnemonic = false };
    private readonly ComboBox cboDogSize = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtCatColor = new();
    private readonly TextBox txtAge = new();
    private readonly ComboBox cboAgeUnit = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboGender = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtHealth = new();

    private readonly Panel _photoPreview = new();
    private Image? _selectedPhoto;
    private string? _selectedPhotoPath;

    public Animal? Result { get; private set; }
    public string SelectedAgeUnit { get; private set; } = "Years";
    public string? SelectedPhotoPath => _selectedPhotoPath;

    public AnimalForm(Animal? existing = null, string? initialAgeUnit = null)
    {
        _existing = existing;
        _isEdit = existing != null;

        Text = _isEdit ? $"Edit Animal — {existing!.AnimalId}" : "Register New Animal — PawHaven";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(600, 690);
        BackColor = CardBg;

        BuildLayout();
        ConfigureControls();
        LoadExisting(initialAgeUnit);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawRoundedBorder(e.Graphics, ClientRectangle, 2, BorderWarm, 2);
    }

    private void BuildLayout()
    {
        // Top Header (y = 0..74)
        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(600, 74),
            BackColor = Olive
        };

        var lblEyebrow = new Label
        {
            Text = "SHELTER MANAGEMENT",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = TulipGold,
            Location = new Point(22, 13),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblTitle = new Label
        {
            Text = _isEdit ? "Edit Animal Record" : "Register New Animal",
            Font = new Font("Segoe UI", 16.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 32),
            AutoSize = true,
            UseMnemonic = false
        };

        var btnCloseX = new Button
        {
            Text = "✕",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Olive,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(36, 36),
            Location = new Point(546, 19),
            Cursor = Cursors.Hand
        };
        btnCloseX.FlatAppearance.BorderSize = 0;
        btnCloseX.FlatAppearance.MouseOverBackColor = OliveDark;
        btnCloseX.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        header.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, btnCloseX });

        // Body Area (y = 74..622)
        var body = new Panel
        {
            Location = new Point(0, 74),
            Size = new Size(600, 548),
            BackColor = CardBg
        };

        // Animal Profile Picture Box
        var photoCard = new Panel
        {
            Location = new Point(22, 14),
            Size = new Size(556, 108),
            BackColor = CreamBg
        };
        photoCard.Paint += (_, e) => DrawRoundedBorder(e.Graphics, photoCard.ClientRectangle, 10, BorderWarm, 1);

        _photoPreview.Location = new Point(14, 13);
        _photoPreview.Size = new Size(82, 82);
        _photoPreview.BackColor = InputBg;
        _photoPreview.Paint += PaintPhotoPreview;

        var lblPhotoTitle = new Label
        {
            Text = "Animal Profile Picture",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = DarkText,
            Location = new Point(110, 12),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblPhotoDesc = new Label
        {
            Text = "Upload a clear photo.",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = MutedText,
            Location = new Point(110, 35),
            Size = new Size(428, 28),
            UseMnemonic = false
        };

        var btnUploadPhoto = new Button
        {
            Text = "⬆  Upload Photo",
            Size = new Size(132, 31),
            Location = new Point(110, 64),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUploadPhoto.FlatAppearance.BorderSize = 0;
        btnUploadPhoto.Click += (_, _) => UploadPhoto();

        var btnUseSample = new Button
        {
            Text = "Use Sample Photo",
            Size = new Size(134, 31),
            Location = new Point(250, 64),
            BackColor = InputBg,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnUseSample.FlatAppearance.BorderColor = BorderWarm;
        btnUseSample.FlatAppearance.BorderSize = 1;
        btnUseSample.Click += (_, _) => UseSamplePhoto();

        photoCard.Controls.AddRange(new Control[]
        {
            _photoPreview, lblPhotoTitle, lblPhotoDesc, btnUploadPhoto, btnUseSample
        });

        // Row 1: Species * | Animal Name *
        AddFieldLabel(body, "Species *", new Point(22, 134), DarkText);
        StyleCombo(cboType, new Point(22, 156), new Size(268, 36));
        body.Controls.Add(cboType);

        AddFieldLabel(body, "Animal Name *", new Point(308, 134), DarkText);
        StyleTextBox(txtName, new Point(308, 156), new Size(270, 36), "e.g. Bantay");
        body.Controls.Add(txtName);

        // Row 2: Breed * | Size (Dog Attribute) * / Cat Color *
        AddFieldLabel(body, "Breed *", new Point(22, 204), DarkText);
        StyleTextBox(txtBreed, new Point(22, 226), new Size(268, 36), "e.g. Aspin / Puspin");
        body.Controls.Add(txtBreed);

        lblExtra.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblExtra.ForeColor = AmberText;
        lblExtra.Location = new Point(308, 204);
        body.Controls.Add(lblExtra);

        StyleCombo(cboDogSize, new Point(308, 226), new Size(270, 36));
        StyleTextBox(txtCatColor, new Point(308, 226), new Size(270, 36), "e.g. Orange Tabby");
        txtCatColor.Visible = false;
        body.Controls.AddRange(new Control[] { cboDogSize, txtCatColor });

        // Row 3: Age * | Gender * | Shelter Status
        AddFieldLabel(body, "Age *", new Point(22, 274), DarkText);
        StyleTextBox(txtAge, new Point(22, 296), new Size(102, 36), "e.g. 1 yr");
        StyleCombo(cboAgeUnit, new Point(130, 296), new Size(92, 36));
        body.Controls.AddRange(new Control[] { txtAge, cboAgeUnit });

        AddFieldLabel(body, "Gender *", new Point(232, 274), DarkText);
        StyleCombo(cboGender, new Point(232, 296), new Size(164, 36));
        body.Controls.Add(cboGender);

        AddFieldLabel(body, "Shelter Status", new Point(406, 274), DarkText);
        StyleCombo(cboStatus, new Point(406, 296), new Size(172, 36));
        body.Controls.Add(cboStatus);

        // Row 4: Health & Vaccination Notes *
        AddFieldLabel(body, "Health & Vaccination Notes *", new Point(22, 344), DarkText);
        txtHealth.Multiline = true;
        txtHealth.Location = new Point(22, 366);
        txtHealth.Size = new Size(556, 86);
        txtHealth.BackColor = InputBg;
        txtHealth.ForeColor = DarkText;
        txtHealth.Font = new Font("Segoe UI", 9.5f);
        txtHealth.BorderStyle = BorderStyle.FixedSingle;
        txtHealth.PlaceholderText = "Vaccines, spay/neuter status, medical notes...";
        body.Controls.Add(txtHealth);

        body.Controls.Add(photoCard);

        // Bottom Footer (y = 622..690)
        var footer = new Panel
        {
            Location = new Point(0, 622),
            Size = new Size(600, 68),
            BackColor = CardBg
        };
        footer.Paint += (_, e) =>
        {
            using var pen = new Pen(BorderWarm, 1);
            e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
        };

        var btnCancel = new Button
        {
            Text = "Cancel",
            Size = new Size(104, 38),
            Location = new Point(316, 15),
            BackColor = CardBg,
            ForeColor = DarkText,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel
        };
        btnCancel.FlatAppearance.BorderColor = BorderWarm;
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = CreamBg;

        var btnSave = new Button
        {
            Text = _isEdit ? "Save Changes" : "Register Animal",
            Size = new Size(150, 38),
            Location = new Point(428, 15),
            BackColor = Orange,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += OnSave;

        footer.Controls.AddRange(new Control[] { btnCancel, btnSave });
        CancelButton = btnCancel;

        Controls.AddRange(new Control[] { header, body, footer });
    }

    private void ConfigureControls()
    {
        cboType.Items.Clear();
        cboType.Items.AddRange(new object[] { "Dog", "Cat" });

        cboDogSize.Items.Clear();
        cboDogSize.Items.AddRange(new object[] { "Small", "Medium", "Large" });

        cboAgeUnit.Items.Clear();
        cboAgeUnit.Items.AddRange(new object[] { "Years", "Months" });

        cboGender.Items.Clear();
        cboGender.Items.AddRange(new object[] { "Male", "Female", "Unknown" });

        cboStatus.DataSource = Enum.GetValues<AnimalStatus>();

        cboType.SelectedIndexChanged += (_, _) =>
        {
            bool isDog = IsDogSelected();
            lblExtra.Text = isDog ? "Size *" : "Color *";
            cboDogSize.Visible = isDog;
            txtCatColor.Visible = !isDog;
            _photoPreview.Invalidate();
        };
    }

    private void LoadExisting(string? initialAgeUnit)
    {
        string unit = initialAgeUnit is "Months" or "Years" ? initialAgeUnit : "Years";
        cboAgeUnit.SelectedItem = unit;

        if (_existing == null)
        {
            cboType.SelectedIndex = 0;
            cboDogSize.SelectedIndex = 1; // Medium
            cboGender.SelectedIndex = 0; // Male
            cboStatus.SelectedItem = AnimalStatus.Available;
            return;
        }

        bool isDog = _existing is Dog || string.Equals(_existing.GetAnimalType(), "Dog", StringComparison.OrdinalIgnoreCase);
        cboType.SelectedIndex = isDog ? 0 : 1;
        cboType.Enabled = !_isEdit;

        txtName.Text = _existing.Name;
        txtBreed.Text = _existing.Breed;
        txtAge.Text = _existing.Age > 0 ? _existing.Age.ToString() : "";
        cboGender.SelectedItem = cboGender.Items.Cast<object>().FirstOrDefault(
            item => string.Equals(item.ToString(), _existing.Gender, StringComparison.OrdinalIgnoreCase)) ?? "Unknown";
        cboStatus.SelectedItem = _existing.Status;
        txtHealth.Text = _existing.HealthNotes;

        if (!string.IsNullOrWhiteSpace(_existing.PhotoPath) && File.Exists(_existing.PhotoPath))
        {
            try
            {
                using var stream = File.OpenRead(_existing.PhotoPath);
                using var loaded = Image.FromStream(stream);
                _selectedPhoto?.Dispose();
                _selectedPhoto = new Bitmap(loaded);
                _selectedPhotoPath = _existing.PhotoPath;
                _photoPreview.Invalidate();
            }
            catch
            {
                _selectedPhoto = null;
                _selectedPhotoPath = null;
            }
        }

        if (_existing is Dog dog)
        {
            var matchedSize = cboDogSize.Items.Cast<object>().FirstOrDefault(
                item => string.Equals(item.ToString(), dog.Size, StringComparison.OrdinalIgnoreCase));
            if (matchedSize != null)
                cboDogSize.SelectedItem = matchedSize;
            else if (!string.IsNullOrWhiteSpace(dog.Size))
                cboDogSize.Text = dog.Size;
            else
                cboDogSize.SelectedIndex = 1;
        }
        else if (_existing is Cat cat)
        {
            txtCatColor.Text = cat.Color;
        }
    }

    private bool IsDogSelected() => cboType.SelectedIndex != 1;

    private void UploadPhoto()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select Animal Profile Picture",
            Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var stream = File.OpenRead(dialog.FileName);
            using var loaded = Image.FromStream(stream);
            _selectedPhoto?.Dispose();
            _selectedPhoto = new Bitmap(loaded);
            _selectedPhotoPath = dialog.FileName;
            _photoPreview.Invalidate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load image: {ex.Message}", "Photo Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UseSamplePhoto()
    {
        _selectedPhoto?.Dispose();
        _selectedPhoto = null;
        _selectedPhotoPath = null;
        _photoPreview.Invalidate();
    }

    private void PaintPhotoPreview(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, _photoPreview.Width - 2, _photoPreview.Height - 2);
        using var path = CreateRoundedPath(rect, 10);
        using var pen = new Pen(OliveDark, 1.5f) { DashStyle = DashStyle.Dash };
        e.Graphics.DrawPath(pen, path);

        if (_selectedPhoto != null)
        {
            e.Graphics.DrawImage(_selectedPhoto, new Rectangle(6, 6, _photoPreview.Width - 12, _photoPreview.Height - 12));
            return;
        }

        string emoji = IsDogSelected() ? "🐕" : "🐈";
        using var font = new Font("Segoe UI Emoji", 28);
        SizeF textSize = e.Graphics.MeasureString(emoji, font);
        float x = (_photoPreview.Width - textSize.Width) / 2f;
        float y = (_photoPreview.Height - textSize.Height) / 2f;
        e.Graphics.DrawString(emoji, font, Brushes.Black, x, y);
    }

    private int ParseAgeValue()
    {
        string raw = txtAge.Text.Trim();
        if (string.IsNullOrEmpty(raw))
            throw new ArgumentException("Age is required.");

        string digitsOnly = new string(raw.TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());
        if (!double.TryParse(digitsOnly, out double parsed) || double.IsNaN(parsed) || double.IsInfinity(parsed))
            throw new ArgumentException("Please enter a valid number for Age.");

        if (parsed < 0)
            throw new ArgumentException("Age cannot be negative.");

        return (int)Math.Round(parsed);
    }

    private void OnSave(object? sender, EventArgs e)
    {
        try
        {
            bool isDog = IsDogSelected();
            int age = ParseAgeValue();
            string unit = cboAgeUnit.SelectedItem?.ToString() ?? "Years";

            Animal animal;
            if (isDog)
            {
                string dogSize = (cboDogSize.SelectedItem?.ToString() ?? cboDogSize.Text).Trim();
                if (string.IsNullOrWhiteSpace(dogSize))
                    throw new ArgumentException("Dog size is required.");

                animal = new Dog { Size = dogSize };
            }
            else
            {
                string catColor = txtCatColor.Text.Trim();
                if (string.IsNullOrWhiteSpace(catColor))
                    throw new ArgumentException("Cat color is required.");

                animal = new Cat { Color = catColor };
            }

            animal.AnimalId = _existing?.AnimalId ?? "";
            animal.Name = txtName.Text;
            animal.Breed = txtBreed.Text;
            animal.Age = age;
            animal.Gender = cboGender.SelectedItem?.ToString() ?? "Unknown";
            animal.Status = cboStatus.SelectedItem is AnimalStatus st ? st : AnimalStatus.Available;
            animal.HealthNotes = txtHealth.Text.Trim();
            animal.PhotoPath = _selectedPhotoPath;
            animal.DateAdmitted = _existing?.DateAdmitted ?? DateTime.Now;

            SelectedAgeUnit = unit;
            Result = animal;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void AddFieldLabel(Control parent, string text, Point location, Color color)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = color,
            Location = location,
            AutoSize = true,
            UseMnemonic = false
        });
    }

    private static void StyleTextBox(TextBox box, Point location, Size size, string placeholder)
    {
        box.Location = location;
        box.Size = size;
        box.BackColor = InputBg;
        box.ForeColor = DarkText;
        box.Font = new Font("Segoe UI", 9.5f);
        box.BorderStyle = BorderStyle.FixedSingle;
        box.PlaceholderText = placeholder;
    }

    private static void StyleCombo(ComboBox combo, Point location, Size size)
    {
        combo.Location = location;
        combo.Size = size;
        combo.BackColor = InputBg;
        combo.ForeColor = DarkText;
        combo.Font = new Font("Segoe UI", 9.5f);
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
        int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        int d = r * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _selectedPhoto?.Dispose();
        }
        base.Dispose(disposing);
    }
>>>>>>> origin/main
}