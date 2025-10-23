using PetCareConsole.Models;

namespace PetCareConsole.Interfaces;

public interface IVeterinarianRepository
{
    IReadOnlyList<Veterinarian> Veterinarians { get; }
    Veterinarian AddVeterinarian(Veterinarian person);
    Veterinarian EditVeterinarianName(Guid Id, string name);
    Veterinarian EditVeterinarianBirthdate(Guid Id, DateOnly date);
    Veterinarian EditVeterinarianAddress(Guid Id, string address);
    Veterinarian EditVeterinarianPhoneNumber(Guid Id, string phoneNumber);
    Veterinarian EditVeterinarianEmail(Guid Id, string email);
    void GetById(Guid Id);
    void GetAll();
    void RemoveVeterinarian(Guid Id);
    void AddThingFromListPerson(MedicalAppointment date, Guid Id);
    void RemoveThingFromListPerson(MedicalAppointment date, Guid Id);
}