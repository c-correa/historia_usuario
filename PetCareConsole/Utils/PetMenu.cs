using PetCareConsole.Models;
using PetCareConsole.Services;

namespace PetCare.Utils
{
    public static class PetMenu
    {
        // Local in-memory list (optional)
        private static List<Pet> pets = new List<Pet>();

        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("          🐾 PET MANAGEMENT");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add Pet");
                Console.WriteLine("2. List All Pets");
                Console.WriteLine("3. Get Pet by ID");
                Console.WriteLine("4. Update Pet Name");
                Console.WriteLine("5. Update Pet Specie");
                Console.WriteLine("6. Update Pet Breed");
                Console.WriteLine("7. Update Pet Birthday");
                Console.WriteLine("8. Delete Pet");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        PetService.AddPetToSystem();
                        break;

                    case "2":
                        PetService.GetPetAllService();
                        break;

                    case "3":
                        PetService.GetPetByIdService();
                        break;

                    case "4":
                        PetService.EditPetNameService();
                        break;

                    case "5":
                        PetService.EditPetSpecieService();
                        break;

                    case "6":
                        PetService.EditPetBreedService();
                        break;

                    case "7":
                        PetService.EditPetBirthDateService();
                        break;

                    case "8":
                        PetService.RemovePetService();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("\n Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
