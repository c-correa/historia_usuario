using PetCareConsole.Interfaces;
using PetCareConsole.Models;

namespace PetCareConsole.Repositories;

public class MedicalAppointmentRepository : IMedicalApointmentRepository
{
    public IReadOnlyList<MedicalAppointment> MedicalApointments => Databases.Database.MedicalAppointments;
    public MedicalAppointment AddMedicalApointment(MedicalAppointment medicalAppointment)
    {
        Databases.Database.MedicalAppointments.Add(medicalAppointment);
        return medicalAppointment;
    }

    public MedicalAppointment EditIdVeterinarianOfDate(Guid Id, Guid veterinarianOfDate)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeIdVeterinarian(veterinarianOfDate);
                medical = m;
            }
        }

        return medical;
    }

    public MedicalAppointment EditIdOwnerOfDate(Guid Id, Guid ownerOfDate)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeIdOwner(ownerOfDate);
                medical = m;
            }
        }

        return medical;
    }

    public MedicalAppointment EditIdPetOfDate(Guid Id, Guid petOfDate)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeIdPet(petOfDate);
                medical = m;
            }
        }

        return medical;
    }

    public MedicalAppointment EditDateOfStart(Guid Id, DateTime startDate)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeDateOfStart(startDate);
                medical = m;
            }
        }

        return medical;
    }

    public MedicalAppointment EditDateOfEnd(Guid Id, DateTime endDate)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeDateOfEnd(endDate);
                medical = m;
            }
        }

        return medical;
    }

    public MedicalAppointment EditSymptoms(Guid Id, string symptoms)
    {
        MedicalAppointment medical = null;
        foreach (var m in Databases.Database.MedicalAppointments)
        {
            if (m.IdMedicalApointment == Id)
            {
                m.ChangeSymptoms(symptoms);
                medical = m;
            }
        }

        return medical;
    }

    public void RemoveMedicalApointment(MedicalAppointment medicalAppointment)
    {
        Databases.Database.MedicalAppointments.Remove(medicalAppointment);
        
    }

    public void GetAll()
    {
        foreach (var item in Databases.Database.MedicalAppointments)
        {
            Console.WriteLine("Id Date: " + item.IdMedicalApointment 
                                          + "Id Veterinarian: " + item.IdVeterinarian 
                                          + "Id Owner: " + item.IdOwner 
                                          + "Id Pet: " + item.IdPet 
                                          + "Date Date: " + item.DateOfStart 
                                          + "Date of Start: " + item.DateOfStart 
                                          + "Date of End: " + item.DateOfEnd);
        }
    }

    public void GetById(Guid Id)
    {
        foreach (var item in Databases.Database.MedicalAppointments )
        {
            if (item.IdMedicalApointment == Id)
            {
                Console.WriteLine("Id Date: " + item.IdMedicalApointment 
                                              + "Id Veterinarian: " + item.IdVeterinarian 
                                              + "Id Owner: " + item.IdOwner 
                                              + "Id Pet: " + item.IdPet 
                                              + "Date Date: " + item.DateOfStart 
                                              + "Date of Start: " + item.DateOfStart 
                                              + "Date of End: " + item.DateOfEnd);
            }

            
            
        }
    }
}