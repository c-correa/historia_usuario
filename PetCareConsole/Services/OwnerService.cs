using PetCareConsole.Models;
using PetCareConsole.Repositories;

namespace PetCareConsole.Services
{
    public class OwnerService
    {
        private static readonly OwnerRepository Conection = new OwnerRepository();
        private static readonly MedicalAppointmentRepository ConectionAppointment = new MedicalAppointmentRepository();

        // Add Owner
        public static void AddOwnerService()
        {
            string name = PersonService.AskOwnerName();
            DateOnly date = PersonService.AskBirthdate();
            string phone = PersonService.AskPhoneNumber();
            string address = PersonService.AskAddress();
            string email = PersonService.AskEmail();

            Owner owner = new Owner(name, date, phone, address, email);
            Conection.AddOwner(owner);

            Console.WriteLine("\nOwner added successfully.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        // Edit Owner Name
        public static void EditOwnerNameService()
        {
            if (Conection.Owners.Any())
            {
                string name = PersonService.AskOwnerName();
                Conection.GetAll();
                Guid id = Service.AskForValidGuid();

                while (!Service.IsExistPersonInList(Conection.Owners, id))
                {
                    Console.WriteLine("Invalid Owner Id. Please try again:");
                    id = Service.AskForValidGuid();
                }

                Conection.EditOwnerName(id, name);
                Console.WriteLine("\nOwner name updated successfully.");
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Edit Owner Birthdate
        public static void EditOwnerDateService()
        {
            if (Conection.Owners.Any())
            {
                DateOnly date = PersonService.AskBirthdate();
                Conection.GetAll();
                Guid id = Service.AskForValidGuid();

                while (!Service.IsExistPersonInList(Conection.Owners, id))
                {
                    Console.WriteLine("Invalid Owner Id. Please try again:");
                    id = Service.AskForValidGuid();
                }

                Conection.EditOwnerBirthdate(id, date);
                Console.WriteLine("\nOwner birthdate updated successfully.");
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Edit Owner Address
        public static void EditOwnerAddressService()
        {
            if (Conection.Owners.Any())
            {
                string address = PersonService.AskAddress();
                Conection.GetAll();
                Guid id = Service.AskForValidGuid();

                while (!Service.IsExistPersonInList(Conection.Owners, id))
                {
                    Console.WriteLine("Invalid Owner Id. Please try again:");
                    id = Service.AskForValidGuid();
                }

                Conection.EditOwnerAddress(id, address);
                Console.WriteLine("\nOwner address updated successfully.");
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Edit Owner Phone
        public static void EditOwnerPhoneService()
        {
            if (Conection.Owners.Any())
            {
                string phone = PersonService.AskPhoneNumber();
                Conection.GetAll();
                Guid id = Service.AskForValidGuid();

                while (!Service.IsExistPersonInList(Conection.Owners, id))
                {
                    Console.WriteLine("Invalid Owner Id. Please try again:");
                    id = Service.AskForValidGuid();
                }

                Conection.EditOwnerPhoneNumber(id, phone);
                Console.WriteLine("\nOwner phone updated successfully.");
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Edit Owner Email
        public static void EditOwnerEmailService()
        {
            if (Conection.Owners.Any())
            {
                string email = PersonService.AskEmail();
                Conection.GetAll();
                Guid id = Service.AskForValidGuid();

                while (!Service.IsExistPersonInList(Conection.Owners, id))
                {
                    Console.WriteLine("Invalid Owner Id. Please try again:");
                    id = Service.AskForValidGuid();
                }

                Conection.EditOwnerEmail(id, email);
                Console.WriteLine("\nOwner email updated successfully.");
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Get Owner by ID
        public static void GetOwnerById()
        {
            if (Conection.Owners.Any())
            {
                Guid id = Service.AskForValidGuid();
                Conection.GetById(id);
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Get All Owners
        public static void GetAllOwners()
        {
            if (Conection.Owners.Any())
            {
                Conection.GetAll();
            }
            else
            {
                Console.WriteLine("The Owner List is empty.");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Remove Owner
        public static void RemoveOwnerService()
        {
            if (!Conection.Owners.Any())
            {
                Console.WriteLine("The Owner List is empty.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                return;
            }

            // Pedir ID válido al usuario
            Guid id = Service.AskForValidGuid();

            while (!Service.IsExistPersonInList(Conection.Owners, id))
            {
                Console.WriteLine("Invalid Owner Id. Please try again:");
                id = Service.AskForValidGuid();
            }

            // Eliminar propietario
            Conection.RemoveOwner(id);
            Console.WriteLine("\nOwner removed successfully.");

            // Eliminar todas las citas asociadas a este propietario
            if (ConectionAppointment.MedicalApointments.Any())
            {
                var toRemove = ConectionAppointment.MedicalApointments
                    .Where(a => a.IdOwner == id)
                    .ToList(); // lista temporal

                foreach (var appointment in toRemove)
                {
                    ConectionAppointment.RemoveMedicalApointment(appointment);
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

    }
}
