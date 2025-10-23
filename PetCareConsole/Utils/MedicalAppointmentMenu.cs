using PetCareConsole.Models;
using PetCareConsole.Services;

namespace PetCare.Utils
{
    public static class MedicalAppointmentMenu
    {
        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("       🩺 MEDICAL APPOINTMENTS");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Create Medical Appointment");
                Console.WriteLine("2. Remove Medical Appointment");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        MedicalAppointmentService.AddMedicalAppointment();
                        break;
                    case "2":
                        MedicalAppointmentService.RemoveMedicalAppointmentService();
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