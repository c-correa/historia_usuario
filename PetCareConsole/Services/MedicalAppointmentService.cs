using PetCareConsole.Models;
using PetCareConsole.Repositories;

namespace PetCareConsole.Services;

public class MedicalAppointmentService
{
    public static readonly MedicalAppointmentRepository Conection = new MedicalAppointmentRepository();
    public static readonly VeterinarianRepository VeterinarianConection = new VeterinarianRepository();
    public static readonly OwnerRepository OwnerConection = new OwnerRepository();
    public static readonly PetRepository PetConection = new PetRepository();

    // ---------- MÉTODOS DE VALIDACIÓN ----------

    private static bool HasResourcesForCreation()
    {
        bool hasVet = VeterinarianConection.Veterinarians.Any();
        bool hasOwnerWithPet = OwnerConection.Owners.Any(o => o.Pets != null && o.Pets.Any());
        return hasVet && hasOwnerWithPet;
    }

    private static bool HasResourcesForDeletion()
    {
        return Conection.MedicalApointments.Any();
    }

    public static Guid ValidationMedicalIdVetWithSchedule(DateTime start, DateTime end)
    {
        Guid idVet = Service.AskForValidGuid();
        bool isValid = false;

        while (!isValid)
        {
            var exists = Service.IsExistPersonInList(VeterinarianConection.Veterinarians, idVet);
            if (!exists)
            {
                Console.WriteLine("Invalid Veterinarian ID. Try again.");
                idVet = Service.AskForValidGuid();
                continue;
            }

            // Verificar si el veterinario ya tiene una cita en el mismo rango
            var overlapping = Conection.MedicalApointments.Any(app =>
                app.IdVeterinarian == idVet &&
                ((start >= app.DateOfStart && start < app.DateOfEnd) ||
                 (end > app.DateOfStart && end <= app.DateOfEnd) ||
                 (start <= app.DateOfStart && end >= app.DateOfEnd)));

            if (overlapping)
            {
                Console.WriteLine("Veterinarian already has an appointment in that time range. Try another.");
                idVet = Service.AskForValidGuid();
            }
            else
            {
                isValid = true;
            }
        }

        return idVet;
    }

    public static Guid ValidationMedicalIdVet()
    {
        Guid idVet = Service.AskForValidGuid();
        while (!Service.IsExistPersonInList(VeterinarianConection.Veterinarians, idVet))
        {
            Console.WriteLine("Please enter a valid Veterinarian ID");
            idVet = Service.AskForValidGuid();
        }

        return idVet;
    }

    public static Guid ValidationMedicalIdOwner()
    {
        Guid idOwner = Service.AskForValidGuid();
        while (!Service.IsExistPersonInList(OwnerConection.Owners, idOwner))
        {
            Console.WriteLine("Please enter a valid Owner ID");
            idOwner = Service.AskForValidGuid();
        }

        return idOwner;
    }

    public static Guid? ValidationMedicalIdPet()
    {
        Guid idPet = Service.AskForValidGuid();
        while (true)
        {
            foreach (var owner in OwnerConection.Owners)
            {
                if (Service.IsExistAnimalInList(owner.Pets, idPet))
                {
                    return idPet;
                }
            }

            Console.WriteLine("Please enter a valid Pet ID");
            idPet = Service.AskForValidGuid();
        }
    }

    public static (DateTime start, DateTime end) AskAndValidateMedicalAppointmentDates()
    {
        DateTime now = DateTime.Now;
        DateTime startDateTime, endDateTime;

        while (true)
        {
            Console.Write("Enter appointment start date and time (yyyy-MM-dd HH:mm): ");
            string input = Console.ReadLine();

            if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out startDateTime))
            {
                if (startDateTime >= now) break;
                Console.WriteLine("Start date and time cannot be in the past.");
            }
            else
            {
                Console.WriteLine("Invalid format. Please use yyyy-MM-dd HH:mm.");
            }
        }

        while (true)
        {
            Console.Write("Enter appointment end date and time (yyyy-MM-dd HH:mm): ");
            string input = Console.ReadLine();

            if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out endDateTime))
            {
                if (endDateTime > startDateTime) break;
                Console.WriteLine("End date and time must be after the start date.");
            }
            else
            {
                Console.WriteLine("Invalid format. Please use yyyy-MM-dd HH:mm.");
            }
        }

        return (startDateTime, endDateTime);
    }

    public static string AskSymptoms()
    {
        while (true)
        {
            Console.Write("Enter symptoms: ");
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Symptoms cannot be empty. Try again.");
        }
    }

    // ---------- MÉTODOS PRINCIPALES ----------

    public static void AddMedicalAppointment()
    {
        if (!HasResourcesForCreation())
        {
            Console.WriteLine("Cannot create appointment. No veterinarians or owners with pets available.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        var (start, end) = AskAndValidateMedicalAppointmentDates();
        Guid idVet = ValidationMedicalIdVetWithSchedule(start, end);
        Guid idOwner = ValidationMedicalIdOwner();
        Guid? idPet = ValidationMedicalIdPet();
        string symptoms = AskSymptoms();

        MedicalAppointment appointment = new MedicalAppointment(idVet, idOwner, idPet, start, end, symptoms);
        Conection.AddMedicalApointment(appointment);

        Console.WriteLine("Medical appointment added successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    public static void RemoveMedicalAppointmentService()
    {
        if (!HasResourcesForDeletion())
        {
            Console.WriteLine("Cannot remove appointment. No appointments available.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Conection.GetAll();

        MedicalAppointment appointmentToRemove = null;
        while (appointmentToRemove == null)
        {
            Console.Write("\nEnter the ID of the medical appointment to remove: ");
            string input = Console.ReadLine() ?? "";
            if (Guid.TryParse(input, out Guid id))
            {
                appointmentToRemove = Conection.MedicalApointments
                    .FirstOrDefault(a => a.IdMedicalApointment == id);
            }

            if (appointmentToRemove == null)
            {
                Console.WriteLine("Invalid ID. Please try again.");
            }
        }

        Conection.RemoveMedicalApointment(appointmentToRemove);
        Console.WriteLine("\nMedical appointment removed successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // ---------- MÉTODOS PARA EDITAR ----------
    // ... Mantén todos los métodos de edición como estaban antes
}



