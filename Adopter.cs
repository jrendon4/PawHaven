<<<<<<< HEAD
namespace PawHaven.Models;

public class Adopter
{
    public string AdopterId { get; set; } = "";
    public string? UserId { get; set; }
    public string FullName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string HomeEnvironmentNotes { get; set; } = "";
    public int ApplicationCount { get; set; }

    public void UpdateInfo(string fullName, string contactNumber, string address, string notes = "")
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required.");
        if (string.IsNullOrWhiteSpace(contactNumber)) throw new ArgumentException("Contact number is required.");
        if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Complete home address is required.");

        FullName = fullName.Trim();
        ContactNumber = contactNumber.Trim();
        Address = address.Trim();
        HomeEnvironmentNotes = notes.Trim();
    }

    public string DisplayInfo() => $"{AdopterId} | {FullName} ({ContactNumber}) - {Address}";
=======
namespace PawHaven.Models;

public class Adopter
{
    public string AdopterId { get; set; } = "";
    public string? UserId { get; set; }
    public string FullName { get; set; } = "";
    public string ContactNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string HomeEnvironmentNotes { get; set; } = "";
    public int ApplicationCount { get; set; }

    public void UpdateInfo(string fullName, string contactNumber, string address, string notes = "")
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required.");
        if (string.IsNullOrWhiteSpace(contactNumber)) throw new ArgumentException("Contact number is required.");
        if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Complete home address is required.");

        FullName = fullName.Trim();
        ContactNumber = contactNumber.Trim();
        Address = address.Trim();
        HomeEnvironmentNotes = notes.Trim();
    }

    public string DisplayInfo() => $"{AdopterId} | {FullName} ({ContactNumber}) - {Address}";
>>>>>>> origin/main
}