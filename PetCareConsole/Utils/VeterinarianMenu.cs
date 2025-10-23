using PetCareConsole.Services;

namespace PetCare.Utils
{
    public class VeterinarianMenu
    {
        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("       🩺 VETERINARIAN MANAGEMENT");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add Veterinarian");
                Console.WriteLine("2. List Veterinarians");
                Console.WriteLine("3. Update Veterinarian Name");
                Console.WriteLine("4. Update Veterinarian Date");
                Console.WriteLine("5. Update Veterinarian Email");
                Console.WriteLine("6. Update Veterinarian Phone");
                Console.WriteLine("7. Update Veterinarian Address");
                Console.WriteLine("8. Delete Veterinarian");
                Console.WriteLine("9. Get Veterinarian By Id");
                Console.WriteLine("10. Get All Veterinarians");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        // Add a new veterinarian
                        VeterinarianService.AddVeterinarianService();
                        break;

                    case "2":
                        // List all veterinarians
                        VeterinarianService.GetAllVeterinariansService();
                        break;

                    case "3":
                        // Update veterinarian's name
                        VeterinarianService.EditVeterinarianNameService();
                        break;

                    case "4":
                        // Update veterinarian's date of birth or join date
                        VeterinarianService.EditVeterinarianDateService();
                        break;

                    case "5":
                        // Update veterinarian's email
                        VeterinarianService.EditVeterinarianEmailService();
                        break;

                    case "6":
                        // Update veterinarian's phone number
                        VeterinarianService.EditVeterinarianPhoneService();
                        break;

                    case "7":
                        // Update veterinarian's address
                        VeterinarianService.EditVeterinarianAddressService();
                        break;

                    case "8":
                        // Delete a veterinarian
                        VeterinarianService.RemoveVeterinarianService();
                        break;

                    case "9":
                        // Get a veterinarian by ID
                        VeterinarianService.GetVeterinarianByIdService();
                        break;

                    case "10":
                        // List all veterinarians (same as option 2)
                        VeterinarianService.GetAllVeterinariansService();
                        break;

                    case "0":
                        // Return to main menu
                        exit = true;
                        break;

                    default:
                        // Handle invalid option
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
