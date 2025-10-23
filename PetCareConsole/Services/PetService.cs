using PetCareConsole.Models;
using PetCareConsole.Repositories;

namespace PetCareConsole.Services
{
    public class PetService
    {
        private static readonly PetRepository Conection = new PetRepository();
        private static readonly OwnerRepository OwnerConection = new OwnerRepository();
        private static readonly MedicalAppointmentRepository ConectionAppointment = new MedicalAppointmentRepository();

        // --- Validation helper methods ---
        public static string AskUntilValidName(string name)
        {
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Try again:");
                name = Console.ReadLine();
            }
            return name.Trim();
        }

        public static Guid AskUntilValidOwnerId(IEnumerable<Owner> owners)
        {
            while (true)
            {
                Guid id = Service.AskForValidGuid();
                if (Service.IsExistPersonInList(owners, id))
                    return id;

                Console.WriteLine("Please enter a valid Owner Id:");
            }
        }

        // --- Data input methods ---
        public static string AskPetName()
        {
            Console.WriteLine("Enter a Pet Name:");
            return AskUntilValidName(Console.ReadLine());
        }

        // --- CRUD service methods ---

        public static void AddPetToSystem()
        {
            if (!OwnerConection.Owners.Any())
            {
                Console.WriteLine("No owners available. Please add an owner first.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            string name = AskPetName();
            string specie = AnimalService.AskPetSpecieCommon();
            string breed = AnimalService.AskPetBreed();
            DateOnly birthdate = AnimalService.AskPetBirthDate();
            string sex = AnimalService.AskAnimalSex();
            OwnerConection.GetAll();
            Guid idOwner = AskUntilValidOwnerId(OwnerConection.Owners);

            Pet pet = new Pet(specie, breed, birthdate, sex, name, idOwner);
            Conection.AddPet(pet);
            OwnerConection.AddThingFromListOwner(pet, idOwner);

            Console.WriteLine("\nPet added successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void EditPetNameService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            string name = AskPetName();
            Guid id = AskForValidPetId();

            Conection.EditPetName(id, name);
            Console.WriteLine("\nPet name updated successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void EditPetSpecieService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            string specie = AnimalService.AskPetSpecieCommon();
            Conection.GetAllPets();
            Guid id = AskForValidPetId();

            Conection.EditPetSpecieNameCommon(id, specie);
            Console.WriteLine("\nPet specie updated successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void EditPetBreedService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            string breed = AnimalService.AskPetBreed();
            Conection.GetAllPets();
            Guid id = AskForValidPetId();

            Conection.EditPetBreed(id, breed);
            Console.WriteLine("\nPet breed updated successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void EditPetBirthDateService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            DateOnly birthdate = AnimalService.AskPetBirthDate();
            Conection.GetAllPets();
            Guid id = AskForValidPetId();

            Conection.EditPetBirthDate(id, birthdate);
            Console.WriteLine("\nPet birthdate updated successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void EditPetSexService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            string sex = AnimalService.AskAnimalSex();
            Conection.GetAllPets();
            Guid id = AskForValidPetId();

            Conection.EditPetSex(id, sex);
            Console.WriteLine("\nPet sex updated successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void RemovePetService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Conection.GetAllPets();
            Guid id = AskForValidPetId();
            var petToRemove = Conection.Pets.FirstOrDefault(p => p.IdAnimal == id);

            if (petToRemove == null)
            {
                Console.WriteLine("Pet not found.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            // Eliminar la mascota del propietario y del repositorio
            OwnerConection.RemoveThingFromListOwner(petToRemove, petToRemove.IdOwner);
            Conection.Remove(petToRemove);

            // Eliminar todas las citas asociadas a esta mascota
            var toRemove = ConectionAppointment.MedicalApointments
                .Where(a => a.IdPet == id) // usar IdPet, no IdOwner
                .ToList();

            foreach (var appointment in toRemove)
            {
                ConectionAppointment.RemoveMedicalApointment(appointment);
            }

            Console.WriteLine("\nPet removed successfully.");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }


        public static void GetPetByIdService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }
            
            Guid id = AskForValidPetId();
            Conection.GetById(id);

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void GetPetAllService()
        {
            if (!Conection.Pets.Any())
            {
                Console.WriteLine("The Pet List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            Conection.GetAllPets();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // --- Internal helper method ---
        private static Guid AskForValidPetId()
        {
            Guid id = Service.AskForValidGuid();
            while (!Service.IsExistAnimalInList(Conection.Pets, id))
            {
                Console.WriteLine("Invalid Pet Id. Try again:");
                id = Service.AskForValidGuid();
            }
            return id;
        }
    }
}
