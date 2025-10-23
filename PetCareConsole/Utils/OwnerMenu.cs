using PetCareConsole.Models;
using PetCareConsole.Services;

namespace PetCare.Utils
{
    public static class OwnerMenu
    {

        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("        🧑 OWNER MANAGEMENT");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add Owner");
                Console.WriteLine("2. List Owners");
                Console.WriteLine("3. Update Owner Name");
                Console.WriteLine("4. Update Owner Date");
                Console.WriteLine("5. Update Owner Email");
                Console.WriteLine("6. Update Owner Phone");
                Console.WriteLine("7. Update Owner Address");
                Console.WriteLine("8. Delete Owner");
                Console.WriteLine("9. Get Owner By Id");
                Console.WriteLine("10. Get All Owner");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        OwnerService.AddOwnerService();
                        break;
                    case "2":
                        OwnerService.GetAllOwners();
                        break;
                    case "3":
                        OwnerService.EditOwnerNameService();
                        break;
                    case "4":
                        OwnerService.EditOwnerDateService();
                        break;
                    case "5":
                        OwnerService.EditOwnerEmailService();
                        break;
                    case "6":
                        OwnerService.EditOwnerPhoneService();
                        break;
                    case "7":
                        OwnerService.EditOwnerAddressService();
                        break;
                    case "8":
                        OwnerService.RemoveOwnerService();
                        break;
                    case "9":
                        OwnerService.GetOwnerById();
                        break;
                    case "10":
                        OwnerService.GetAllOwners();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}