using System.Text.RegularExpressions;

namespace PetCareConsole.Services;

public static class PersonService
{
    // Validations
    public static string PersonNameValidation(string name)
    {
        while (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Please enter a valid name");
            name = Console.ReadLine().Trim();
        }

        return name;
    }


    public static DateOnly PersonBirthdate(string date)
    {
        DateOnly birthdate = DateOnly.MinValue;
        while (!DateOnly.TryParse(date, out birthdate))
        {
            Console.WriteLine("Please enter a valid date");
            date = Console.ReadLine().Trim();
        }

        return birthdate;
    }

    public static string PersonPhoneNumber(string number)
    {
        while (number.Length != 10 || !number.All(char.IsDigit))
        {
            Console.WriteLine("Please enter a valid number");
            number = Console.ReadLine().Trim();
        }

        return number;
    }

    public static string PersonAddress(string address)
    {
        while (string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Please enter a valid address");
            address = Console.ReadLine();
        }

        return address;
    }

    public static string PersonEmailValidation(string email)
    {
        string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        while (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, patron))
        {
            Console.WriteLine("Correo inválido. Ingrese un correo válido:");
            email = Console.ReadLine();
        }

        return email;
    }
    
    // Asks
    public static string AskOwnerName()
    {
        Console.WriteLine("Enter a Person Name:");
        return PersonNameValidation(Console.ReadLine().Trim());
    }

    public static DateOnly AskBirthdate()
    {
        Console.WriteLine("Enter a Person Date:");
        return PersonBirthdate(Console.ReadLine());
    }

    public static string AskAddress()
    {
        Console.WriteLine("Enter a Person Address:");
        return PersonAddress(Console.ReadLine().Trim());
    }

    public static string AskPhoneNumber()
    {
        Console.WriteLine("Enter a Person Phone Number:");
        return PersonPhoneNumber(Console.ReadLine().Trim());
    }

    public static string AskEmail()
    {
        Console.WriteLine("Enter a Email:");
        return PersonEmailValidation(Console.ReadLine());
    }
    
    

}