namespace PetCareConsole.Models;

public class Veterinarian : Person
{
    public List<MedicalAppointment> Dates { get; private set; }
    
    public Veterinarian(string name,
        DateOnly birthdate, 
        string phoneNumber,
        string address,
        string email) : base(name,birthdate,phoneNumber,address,email)
    {
        this.Dates = new List<MedicalAppointment>(); 
    }
}