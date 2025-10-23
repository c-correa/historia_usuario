using PetCareConsole.Models;
using System.Collections.Generic;

namespace PetCareConsole.Services;

public class Service
{
    public static bool IsExistPersonInList<T>(IEnumerable<T> list, Guid id) where T : Person
    {
        foreach (var i in list)
        {
            if (i.IdPerson == id)
            {
                return true;
            }
        }
        return false;
    }
    
    public static bool IsExistAnimalInList<T>(IEnumerable<T> list, Guid id) where T : Animal
    {
        foreach (var i in list)
        {
            if (i.IdAnimal == id)
            {
                return true;
            }
        }
        return false;
    }
    
    public static bool IsExistMedicalApointmentInList(IEnumerable<MedicalAppointment> list, Guid id)
    {
        foreach (var i in list)
        {
            if (i.IdMedicalApointment == id)
            {
                return true;
            }
        }
        return false;
    }
    
    public static Guid AskForValidGuid()
    {
        while (true)
        {
            Console.Write("Please enter a valid ID (GUID): ");
            string? input = Console.ReadLine();

            if (Guid.TryParse(input, out Guid validGuid))
            {
                return validGuid;
            }

            Console.WriteLine(" The value entered is not a valid GUID. Please try again.\n");
        }
    }
}