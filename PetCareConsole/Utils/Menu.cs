using System;
using PetCareConsole.Models;

namespace PetCare.Utils
{
    public static class Menu
    {
        public static void ShowMainMenu()
        {
            string option;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("       🐾 PET CARE SYSTEM 🐾");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Manage Owners");
                Console.WriteLine("2. Manage Veterinarians");
                Console.WriteLine("3. Manage Pets");
                Console.WriteLine("4. Manage Medical Appointments");
                Console.WriteLine("0. Exit");
                Console.WriteLine("====================================");
                Console.Write("Choose an option: ");

                option = Console.ReadLine() ?? "";

                switch (option)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("👉 Opening Owner Management Menu...");
                        OwnerMenu.Show(); 
                        Pause();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("👉 Opening Veterinarian Management Menu...");
                        VeterinarianMenu.Show(); 
                        Pause();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("👉 Opening Pet Management Menu...");
                        PetMenu.Show();
                        Pause();
                        break;

                    case "4":
                        Console.Clear();
                        Console.WriteLine("👉 Opening Medical Appointment Management Menu...");
                        MedicalAppointmentMenu.Show();
                        Pause();
                        break;

                    case "0":
                        Console.WriteLine("👋 Exiting the system. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }

            } while (option != "0");
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}

