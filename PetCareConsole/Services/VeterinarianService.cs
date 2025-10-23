using PetCareConsole.Models;
using PetCareConsole.Repositories;

namespace PetCareConsole.Services;

public class VeterinarianService
{
    private static readonly VeterinarianRepository Conection = new VeterinarianRepository();
    private static readonly MedicalAppointmentRepository ConectionAppointment = new MedicalAppointmentRepository();
    // --- Add a new Veterinarian ---
    public static void AddVeterinarianService()
    {
        string name = PersonService.AskOwnerName();
        DateOnly date = PersonService.AskBirthdate();
        string phone = PersonService.AskPhoneNumber();
        string address = PersonService.AskAddress();
        string email = PersonService.AskEmail();

        Veterinarian veterinarian = new Veterinarian(name, date, phone, address, email);
        Conection.AddVeterinarian(veterinarian);

        Console.WriteLine("\nVeterinarian added successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Edit Veterinarian Name ---
    public static void EditVeterinarianNameService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        string name = PersonService.AskOwnerName();
        Conection.GetAll();
        Guid id = AskForValidVeterinarianId();

        Conection.EditVeterinarianName(id, name);
        Console.WriteLine("\nVeterinarian name updated successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Edit Veterinarian Birthdate ---
    public static void EditVeterinarianDateService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        DateOnly date = PersonService.AskBirthdate();
        Conection.GetAll();
        Guid id = AskForValidVeterinarianId();

        Conection.EditVeterinarianBirthdate(id, date);
        Console.WriteLine("\nVeterinarian birthdate updated successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Edit Veterinarian Address ---
    public static void EditVeterinarianAddressService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        string address = PersonService.AskAddress();
        Conection.GetAll();
        Guid id = AskForValidVeterinarianId();

        Conection.EditVeterinarianAddress(id, address);
        Console.WriteLine("\nVeterinarian address updated successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Edit Veterinarian Phone ---
    public static void EditVeterinarianPhoneService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        string phone = PersonService.AskPhoneNumber();
        Conection.GetAll();
        Guid id = AskForValidVeterinarianId();

        Conection.EditVeterinarianPhoneNumber(id, phone);
        Console.WriteLine("\nVeterinarian phone updated successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Edit Veterinarian Email ---
    public static void EditVeterinarianEmailService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        string email = PersonService.AskEmail();
        Conection.GetAll();
        Guid id = AskForValidVeterinarianId();

        Conection.EditVeterinarianEmail(id, email);
        Console.WriteLine("\nVeterinarian email updated successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Get Veterinarian by Id ---
    public static void GetVeterinarianByIdService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Guid id = AskForValidVeterinarianId();
        Conection.GetById(id);

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Get All Veterinarians ---
    public static void GetAllVeterinariansService()
    {
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        Conection.GetAll();
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    // --- Remove Veterinarian ---
    public static void RemoveVeterinarianService()
    {
        // Verificar si hay veterinarios
        if (!Conection.Veterinarians.Any())
        {
            Console.WriteLine("The Veterinarian list is empty.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return;
        }

        // Mostrar lista de veterinarios
        Conection.GetAll();

        // Pedir al usuario seleccionar un veterinario válido
        Guid id = AskForValidVeterinarianId();

        // Eliminar veterinario
        Conection.RemoveVeterinarian(id);

        // Eliminar todas las citas asociadas a ese veterinario
        var toRemove = ConectionAppointment.MedicalApointments
            .Where(a => a.IdVeterinarian == id) // usar la propiedad correcta
            .ToList();

        foreach (var appointment in toRemove)
        {
            ConectionAppointment.RemoveMedicalApointment(appointment);
        }

        Console.WriteLine("\nVeterinarian removed successfully.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }




    // --- Internal helper to validate Veterinarian Id ---
    private static Guid AskForValidVeterinarianId()
    {
        Guid id = Service.AskForValidGuid();

        while (!Service.IsExistPersonInList(Conection.Veterinarians, id))
        {
            Console.WriteLine("Invalid Veterinarian Id. Try again:");
            id = Service.AskForValidGuid();
        }
        
        return id;
    }
}
