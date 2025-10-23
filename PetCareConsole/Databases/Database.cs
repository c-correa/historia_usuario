using PetCareConsole.Models;

namespace PetCareConsole.Databases;

public static class Database
{
    public static List<Owner> Owners { get; set; } = new List<Owner>();
    public static List<Pet> Pets { get; set; } = new List<Pet>();
    public static List<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
    public static List<MedicalAppointment> MedicalAppointments { get; set; } = new List<MedicalAppointment>();
}


