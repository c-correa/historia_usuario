namespace PetCareConsole.Services;

public class AnimalService
{
    

    public static string AskUntilValidBreed(string breed)
    {
        while (string.IsNullOrWhiteSpace(breed))
        {
            Console.WriteLine("Breed cannot be empty. Try again:");
            breed = Console.ReadLine();
        }

        return breed.Trim();
    }
    
    public static DateOnly AskUntilValidBirthDate(string input)
    {
        while (true)
        {
            DateOnly date;
            bool valid = DateOnly.TryParse(input, out date);

            if (valid)
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                if (date <= today)
                {
                    return date;
                }
            }

            Console.WriteLine("Invalid date or date is in the future. Try again (format: yyyy-MM-dd):");
            input = Console.ReadLine().Trim();
        }
    }
    
    // Ask

    public static string AskPetSpecieCommon()
    {
        while (true)
        {
            Console.WriteLine("Choose a Pet Specie Name: " +
                              "\n 1. Dog " +
                              "\n 2. Cat " +
                              "\n 3. Parrot " +
                              "\n 4. Turtle " +
                              "\n 5. Rabbit");
            string specie = Console.ReadLine().Trim();
            switch (specie)
            {
                case "1":
                    return "Dog";
                case "2":
                    return "Cat";
                case "3":
                    return "Parrot";
                case "4":
                    return "Turtle";
                case "5":
                    return "Rabbit";
                default:
                    Console.WriteLine("Invalid specie. Try again:");
                    break;
                
            }
        }
    }

    public static string AskPetBreed()
    {
        Console.WriteLine("Enter a Animal Breed: ");
        return AskUntilValidBreed(Console.ReadLine().Trim());
    }

    public static DateOnly AskPetBirthDate()
    {
        Console.WriteLine("Enter a Animal brithdate");
        return AskUntilValidBirthDate(Console.ReadLine().Trim());
    }

    public static string AskAnimalSex()
    {
        while (true)
        {
            Console.WriteLine("Enter Animal Sex " +
                              "\n 1. Male" +
                              "\n 2. Female");
            string sex =  Console.ReadLine().Trim();
            switch (sex)
            {
                case "1":
                    return "Male";
                case "2":
                    return "Female";
                default:
                    Console.WriteLine("Error, Choose a correct option");
                    break;
            
            }
            
        }

        
    }



}