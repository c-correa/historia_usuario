using PetCareConsole.Interfaces;
using PetCareConsole.Models;

namespace PetCareConsole.Repositories;

public class OwnerRepository : IOwnerRepository
{
    public IReadOnlyList<Owner> Owners => Databases.Database.Owners;
     public Owner AddOwner(Owner person)
    {
        Databases.Database.Owners.Add(person);
        return person;
    }

    public Owner EditOwnerName(Guid Id, string name)
    { 
        Owner obj = null;
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeName(name);
                obj = item;
            }
        }

        return obj;
    }

    public Owner EditOwnerBirthdate(Guid Id, DateOnly date)
    {
        Owner obj = null;
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeBirthdate(date);
                obj = item;
            }
        }

        return obj;
    }

    public Owner EditOwnerAddress(Guid Id, string address)
    {
        Owner obj = null;
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeAddress(address);
                obj = item;
            }
        }

        return obj;
    }

    public Owner EditOwnerPhoneNumber(Guid Id, string phoneNumber)
    {
        Owner obj = null;
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.ChangePhoneNumber(phoneNumber);
                obj = item;
            }
        }

        return obj;
        
    }

    public Owner EditOwnerEmail(Guid Id, string email)
    {
        Owner obj = null;
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.ChangeEmail(email);
                obj = item;
            }
        }

        return obj;
        
    }

    public void GetById(Guid Id)
    {
        foreach (var item in Databases.Database.Owners )
        {
            if (item.IdPerson == Id)
            {
                Console.WriteLine("Id: " + item.IdPerson + 
                                  " Name: " +
                                  item.Name + 
                                  " Birthdate: " + 
                                  item.Birthdate + 
                                  " Phone: " +  
                                  item.PhoneNumber + 
                                  " Addres: " + 
                                  item.Address + 
                                  " Email: " + 
                                  item.Email );
            }

            
            
        }
        Console.WriteLine("Not exist this Id in the Owner list");
        
    }

    public void GetAll()
    {
        foreach (var item in Databases.Database.Owners )
        {
            
            Console.WriteLine("Id: " + item.IdPerson + 
                              " Name: " +
                              item.Name + 
                              " Birthdate: " + 
                              item.Birthdate + 
                              " Phone: " +  
                              item.PhoneNumber + 
                              " Addres: " + 
                              item.Address + 
                              " Email: " + 
                              item.Email );
        }
    }

    public void RemoveOwner(Guid Id)
    {
        Owner obj = Databases.Database.Owners.FirstOrDefault(p => p.IdPerson == Id );
        Databases.Database.Owners.Remove(obj);
        Console.WriteLine("Person deleted successfully");
       
    }
    public void AddThingFromListOwner(Pet pet, Guid Id)
    {
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.Pets.Add(pet);
                
            }
        }

        
    }
    public void RemoveThingFromListOwner(Pet pet, Guid Id )
    {
        foreach (var item in Databases.Database.Owners)
        {
            if (item.IdPerson == Id)
            {
                item.Pets.Remove(pet);
                
            }
        }
        
    }
}


