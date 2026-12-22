<<<<<<< HEAD
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI;

internal static class BrandLogo
{
    public static PictureBox CreatePictureBox(Point location, Size size)
    {
        var imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "pawhaven_logo.png");
        using var source = Image.FromFile(imagePath);

        return new PictureBox
        {
            Location = location,
            Size = size,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = new Bitmap(source)
        };
    }
}
=======
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PawHaven.UI;

internal static class BrandLogo
{
    public static PictureBox CreatePictureBox(Point location, Size size)
    {
        var imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "pawhaven_logo.png");
        using var source = Image.FromFile(imagePath);

        return new PictureBox
        {
            Location = location,
            Size = size,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = new Bitmap(source)
        };
    }
}
>>>>>>> origin/main
