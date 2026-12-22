using PawHaven.UI;
using PawHaven.UI.Admin;
using PawHaven.UI.Auth;
using PawHaven.UI.RoleEntry;

namespace PawHaven;

static class Program
{
    [STAThread]
    static void Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            var roleEntry = new RoleEntryForm();
            roleEntry.RoleSelected += (_, roleKey) =>
            {
                roleEntry.Hide();

                Form auth = roleKey == "Adopter"
                    ? new AdopterLoginForm()
                    : new AdminLoginForm();

                auth.FormClosed += (_, _) => roleEntry.Show();
                auth.Show();
            };

            Application.Run(roleEntry);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "PawHaven error");
        }
    }
}