using System.Drawing;
using System.Windows.Forms;
using PawHaven.Models;

namespace PawHaven.UI;

public class RoleSelectionForm : Form
{
    private static readonly Color Olive = ColorTranslator.FromHtml("#737955");
    private static readonly Color CreamBg = ColorTranslator.FromHtml("#F8F4EA");
    private static readonly Color CardBg = ColorTranslator.FromHtml("#FFFDF7");
    private static readonly Color Orange = ColorTranslator.FromHtml("#FEA401");
    private static readonly Color DarkText = ColorTranslator.FromHtml("#3C382F");

    public RoleSelectionForm()
    {
        Text = "PawHaven - Animal Shelter Management System";
        Size = new Size(1040, 680);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = CreamBg;
        BuildUi();
        DoubleBuffered = true;
        PolkaDotBackground.Apply(this);
    }

    private void BuildUi()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Olive };
        var topLogo = BrandLogo.CreatePictureBox(new Point(8, 6), new Size(40, 40));
        var lblTop = new Label
        {
            Text = "PawHaven",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(56, 13)
        };
        topBar.Controls.AddRange(new Control[] { topLogo, lblTop });

        var centerCard = new Panel
        {
            Size = new Size(680, 490),
            Location = new Point((ClientSize.Width - 680) / 2, 95),
            BackColor = CardBg
        };
        centerCard.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(ColorTranslator.FromHtml("#F0B429"), 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, centerCard.Width - 2, centerCard.Height - 2);
        };

        var lblBrand = new Label
        {
            Text = "PawHaven",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = DarkText,
            Size = new Size(672, 42),
            Location = new Point(4, 26),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblTag = new Label
        {
            Text = "Where Every Paw Finds A Home",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.DimGray,
            Size = new Size(672, 24),
            Location = new Point(4, 68),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblBadge = new Label
        {
            Text = "ANIMAL SHELTER MANAGEMENT SYSTEM",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = ColorTranslator.FromHtml("#BC6402"),
            BackColor = ColorTranslator.FromHtml("#FFF4DC"),
            Size = new Size(310, 26),
            Location = new Point(185, 104),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblWelcome = new Label
        {
            Text = "Welcome to PawHaven",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = DarkText,
            Size = new Size(672, 40),
            Location = new Point(4, 140),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblDesc = new Label
        {
            Text = "Centralized rescue tracking, animal profile care, and seamless pet adoption management.\nSelect your portal role to continue.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.DimGray,
            Size = new Size(600, 40),
            Location = new Point(40, 184),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var adopterCard = CreatePortalCard(
            title: "Adopter Portal",
            desc: "Browse rescued dogs & cats, check health notes, and submit adoption applications.",
            cta: "Enter as Adopter  →",
            bg: CardBg,
            titleColor: DarkText,
            bodyColor: Color.DimGray,
            ctaColor: ColorTranslator.FromHtml("#BC6402"),
            location: new Point(55, 245),
            onClick: () => OpenAuth("Adopter")
        );

        var adminCard = CreatePortalCard(
            title: "Admin / Shelter Staff",
            desc: "Manage animal records, update statuses, and approve adoptions.",
            cta: "Enter as Admin / Shelter Staff  →",
            bg: Olive,
            titleColor: Color.White,
            bodyColor: ColorTranslator.FromHtml("#EAECE2"),
            ctaColor: Orange,
            location: new Point(355, 245),
            onClick: () => OpenAuth("Admin")
        );

        centerCard.Controls.AddRange(new Control[]
        {
            lblBrand, lblTag, lblBadge, lblWelcome, lblDesc, adopterCard, adminCard
        });

        Controls.Add(centerCard);
        Controls.Add(topBar);
    }

    private static Panel CreatePortalCard(
        string title, string desc, string cta,
        Color bg, Color titleColor, Color bodyColor, Color ctaColor,
        Point location, Action onClick)
    {
        var card = new Panel
        {
            Size = new Size(270, 205),
            Location = location,
            BackColor = bg,
            Cursor = Cursors.Hand
        };
        card.Paint += (_, e) =>
            ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, ColorTranslator.FromHtml("#E2D8C3"), ButtonBorderStyle.Solid);

        var iconBadge = new Label
        {
            Text = title.StartsWith("Adopter") ? "🤝" : "🛡️",
            Font = new Font("Segoe UI Emoji", 13),
            BackColor = Orange,
            ForeColor = Color.White,
            Size = new Size(38, 38),
            Location = new Point(20, 18),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = titleColor,
            Location = new Point(20, 68),
            AutoSize = true
        };

        var lblDesc = new Label
        {
            Text = desc,
            Font = new Font("Segoe UI", 8.8f),
            ForeColor = bodyColor,
            Location = new Point(20, 96),
            Size = new Size(230, 62)
        };

        var lblCta = new Label
        {
            Text = cta,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = ctaColor,
            Location = new Point(20, 168),
            AutoSize = true
        };

        foreach (Control c in new Control[] { card, iconBadge, lblTitle, lblDesc, lblCta })
            c.Click += (_, _) => onClick();

        card.Controls.AddRange(new Control[] { iconBadge, lblTitle, lblDesc, lblCta });
        return card;
    }

    private void OpenAuth(string role)
    {
        UserSession.SelectedRole = role;
        var auth = new AuthForm();
        auth.FormClosed += (_, _) => Show();
        auth.Show();
        Hide();
    }
}