using PetCareConsole.Interfaces;
using PetCareConsole.Models;

namespace PetCareConsole.Repositories;

public class PersonRepository: IPersonRepository
{
    public Person AddPerson<T>(T person, List<T> people) where T : Person
    {
        people.Add(person);
        return person;
    }

    public Person EditPersonName<T>(Guid Id, List<T> people, string name) where T : Person
    {
        Person obj = null;
        foreach (var item in people)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeName(name);
                obj = item;
            }
        }

        return obj;
    }

    public Person EditPersonBirthdate<T>(Guid Id, List<T> people, DateOnly date) where T : Person
    {
        Person obj = null;
        foreach (var item in people)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeBirthdate(date);
                obj = item;
            }
        }

        return obj;
    }

    public Person EditPersonAddress<T>(Guid Id, List<T> people, string address) where T : Person
    {
        Person obj = null;
        foreach (var item in people)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeAddress(address);
                obj = item;
            }
        }

        return obj;
    }

    public Person EditPersonPhoneNumber<T>(Guid Id, List<T> people, string phoneNumber) where T : Person
    {
        Person obj = null;
        foreach (var item in people)
        {
            if (item.IdPerson == Id)
            {
                item.ChangePhoneNumber(phoneNumber);
                obj = item;
            }
        }

        return obj;
        
    }

    public Person EditPersonEmail<T>(Guid Id, List<T> people, string email) where T : Person
    {
        Person obj = null;
        foreach (var item in people)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeEmail(email);
                obj = item;
            }
        }

        return obj;
        
    }

    public void GetById<T>(Guid Id, List<T> people) where T : Person
    {
        foreach (var item in people )
        {
            if (item.IdPerson == Id)
            {
                Console.WriteLine("Name: " +
                                  item.Name + 
                                  "Birthdate: " + 
                                  item.Birthdate + 
                                  "Phone: " +  
                                  item.PhoneNumber + 
                                  "Addres: " + 
                                  item.Address + 
                                  "Email: " + 
                                  item.Email );
            }

            
            
        }
        
    }

    public void GetAll<T>(List<T> people) where T : Person
    {
        foreach (var item in people )
        {
            
                Console.WriteLine("Name: " +
                                  item.Name + 
                                  "Birthdate: " + 
                                  item.Birthdate + 
                                  "Phone: " +  
                                  item.PhoneNumber + 
                                  "Addres: " + 
                                  item.Address + 
                                  "Email: " + 
                                  item.Email );
            }

            
            
        
    }

    public void RemovePerson<T>(Guid Id, List<T> people) where T : Person
    {
        foreach (var item in people)
        {
            people.Remove(item);
            Console.WriteLine("Person deleted successfully");
        }
    }

    
}