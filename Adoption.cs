<<<<<<< HEAD
namespace PawHaven.Models;

public class Adoption
{
    public string AdoptionId { get; set; } = "";
    public string AnimalId { get; set; } = "";
    public string AdopterId { get; set; } = "";
    public string? UserId { get; set; }
    public DateTime AdoptionDate { get; set; } = DateTime.Now;
    public AdoptionStatus Status { get; set; } = AdoptionStatus.Pending;
    public string Notes { get; set; } = "";

    // Joined display fields from SQL
    public string AnimalName { get; set; } = "";
    public string AnimalSpecies { get; set; } = "";
    public string AdopterName { get; set; } = "";
    public string AdopterContact { get; set; } = "";
    public string AdopterAddress { get; set; } = "";

    public void UpdateStatus(AdoptionStatus newStatus) => Status = newStatus;

    public string DisplayAdoption() =>
        $"{AdoptionId} | {AnimalName} ({AnimalId}) -> {AdopterName} [{Status}]";
=======
namespace PawHaven.Models;

public class Adoption
{
    public string AdoptionId { get; set; } = "";
    public string AnimalId { get; set; } = "";
    public string AdopterId { get; set; } = "";
    public string? UserId { get; set; }
    public DateTime AdoptionDate { get; set; } = DateTime.Now;
    public AdoptionStatus Status { get; set; } = AdoptionStatus.Pending;
    public string Notes { get; set; } = "";

    // Joined display fields from SQL
    public string AnimalName { get; set; } = "";
    public string AnimalSpecies { get; set; } = "";
    public string AdopterName { get; set; } = "";
    public string AdopterContact { get; set; } = "";
    public string AdopterAddress { get; set; } = "";

    public void UpdateStatus(AdoptionStatus newStatus) => Status = newStatus;

    public string DisplayAdoption() =>
        $"{AdoptionId} | {AnimalName} ({AnimalId}) -> {AdopterName} [{Status}]";
>>>>>>> origin/main
}