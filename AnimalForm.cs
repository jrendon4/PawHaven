using System.Drawing;
using System.Windows.Forms;
using PawHaven.Models;

namespace PawHaven.UI;

public class AnimalForm : Form
{
    private readonly Animal? _existing;

    private readonly ComboBox cboType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtName = new();
    private readonly TextBox txtBreed = new();
    private readonly NumericUpDown numAge = new() { Minimum = 0, Maximum = 300, Width = 85 };
    private readonly ComboBox cboAgeUnit = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95 };
    private readonly ComboBox cboGender = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cboStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label lblExtra = new() { Text = "Size", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly TextBox txtExtra = new();
    private readonly TextBox txtHealth = new() { Multiline = true, Height = 70 };

    public Animal? Result { get; private set; }
    public string SelectedAgeUnit { get; private set; } = "Years";

    public AnimalForm(Animal? existing = null, string? initialAgeUnit = null)
    {
        _existing = existing;

        Text = existing == null ? "Add Animal" : "Edit Animal";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(390, 410);

        cboType.Items.AddRange(new object[] { "Dog", "Cat" });
        cboAgeUnit.Items.AddRange(new object[] { "Years", "Months" });
        cboGender.Items.AddRange(new object[] { "Male", "Female", "Unknown" });
        cboStatus.DataSource = Enum.GetValues<AnimalStatus>();

        cboType.SelectedIndexChanged += (_, _) =>
            lblExtra.Text = cboType.Text == "Dog" ? "Size" : "Color";

        var agePanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            Margin = new Padding(3, 6, 3, 6)
        };
        numAge.Margin = new Padding(0, 2, 6, 0);
        cboAgeUnit.Margin = new Padding(0, 1, 0, 0);
        agePanel.Controls.AddRange(new Control[] { numAge, cboAgeUnit });

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));

        AddRow(table, "Type", cboType);
        AddRow(table, "Name", txtName);
        AddRow(table, "Breed", txtBreed);
        AddRow(table, "Age", agePanel, fillInput: false);
        AddRow(table, "Gender", cboGender);
        AddRow(table, "Status", cboStatus);
        AddRow(table, lblExtra, txtExtra);
        AddRow(table, "Health notes", txtHealth);

        var btnOk = new Button { Text = "Save", Size = new Size(100, 30) };
        var btnCancel = new Button { Text = "Cancel", Size = new Size(90, 30), DialogResult = DialogResult.Cancel };
        btnOk.Click += OnSave;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 48,
            Padding = new Padding(8)
        };
        buttons.Controls.Add(btnCancel);
        buttons.Controls.Add(btnOk);

        Controls.Add(table);
        Controls.Add(buttons);
        CancelButton = btnCancel;

        LoadExisting(initialAgeUnit);
    }

    private static void AddRow(TableLayoutPanel t, string label, Control input, bool fillInput = true) =>
        AddRow(t, new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, input, fillInput);

    private static void AddRow(TableLayoutPanel t, Label label, Control input, bool fillInput = true)
    {
        if (fillInput)
        {
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(3, 6, 3, 6);
        }
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.Controls.Add(label);
        t.Controls.Add(input);
    }

    private void LoadExisting(string? initialAgeUnit)
    {
        if (_existing == null)
        {
            cboType.SelectedIndex = 0;
            cboAgeUnit.SelectedItem = initialAgeUnit is "Months" or "Years" ? initialAgeUnit : "Years";
            cboGender.SelectedIndex = 2;
            return;
        }

        cboType.Text = _existing.GetAnimalType();
        cboType.Enabled = false; // keep the type fixed while editing
        txtName.Text = _existing.Name;
        txtBreed.Text = _existing.Breed;
        numAge.Value = Math.Clamp(_existing.Age, numAge.Minimum, numAge.Maximum);
        cboAgeUnit.SelectedItem = initialAgeUnit is "Months" or "Years" ? initialAgeUnit : "Years";
        cboGender.Text = _existing.Gender;
        cboStatus.SelectedItem = _existing.Status;
        txtHealth.Text = _existing.HealthNotes;
        txtExtra.Text = _existing switch
        {
            Dog d => d.Size,
            Cat c => c.Color,
            _ => ""
        };
    }

    private void OnSave(object? sender, EventArgs e)
    {
        try
        {
            string extra = txtExtra.Text.Trim();
            Animal animal = cboType.Text == "Dog"
                ? new Dog { Size = extra }
                : new Cat { Color = extra };

            animal.AnimalId = _existing?.AnimalId ?? "";
            animal.Name = txtName.Text;              // throws if empty
            animal.Breed = txtBreed.Text;
            animal.Age = (int)numAge.Value;
            SelectedAgeUnit = cboAgeUnit.SelectedItem?.ToString() ?? "Years";
            animal.Gender = cboGender.Text;
            animal.Status = (AnimalStatus)cboStatus.SelectedItem!;
            animal.HealthNotes = txtHealth.Text.Trim();
            animal.DateAdmitted = _existing?.DateAdmitted ?? DateTime.Now;

            Result = animal;
            DialogResult = DialogResult.OK;          // closes the dialog
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}