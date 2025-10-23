namespace PetCareConsole.Models;

public class MedicalAppointment
{
    public Guid IdMedicalApointment { get; private set; }
    public Guid IdVeterinarian { get; private set; }
    public Guid IdOwner { get; private set; }
    public Guid? IdPet { get; private set; }
    public DateTime DateOfStart { get; private set; }
    public DateTime DateOfEnd { get; private set; }
    public string Symptoms { get; private set; }

    public MedicalAppointment(Guid idVeterinarian, Guid idOwner,Guid? idPet, DateTime dateOfStart, DateTime dateOfEnd, string symptoms)
    {
        IdMedicalApointment = Guid.NewGuid();
        IdVeterinarian = idVeterinarian;
        IdOwner = idOwner;
        IdPet = idPet;
        DateOfStart = dateOfStart;
        DateOfEnd = dateOfEnd;
        Symptoms = symptoms;
        
    }

    public void ChangeIdVeterinarian(Guid idVeterinarian)
    {
        IdVeterinarian = idVeterinarian;
    }

    public void ChangeIdOwner(Guid idOwner)
    {
        IdOwner = idOwner;
    }

    public void ChangeIdPet(Guid? idPet)
    {
        IdPet = idPet;
    }

    public void ChangeDateOfStart(DateTime dateOfStart)
    {
        DateOfStart = dateOfStart;
    }

    public void ChangeDateOfEnd(DateTime dateOfEnd)
    {
        DateOfEnd = dateOfEnd;
    }

    public void ChangeSymptoms(string symptoms)
    {
        Symptoms = symptoms;
    }
}