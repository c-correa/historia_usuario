using PetCareConsole.Databases;
using PetCareConsole.Interfaces;
using PetCareConsole.Models;

namespace PetCareConsole.Repositories;

public class PetRepository : IPetRepository
{
    public IReadOnlyList<Pet> Pets => Databases.Database.Pets;
    public Pet AddPet(Pet pet)
    {
        Databases.Database.Pets.Add(pet);
        return pet;
    }

    public Pet EditPetName(Guid Id, string name)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangePetName(name);
                obj = item;
            }
        }

        return obj;
    }

    public Pet EditPetSpecieNameCommon(Guid Id, string name)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangeSpecieNameCommon(name);
                obj = item;
            }
        }

        return obj;
        
    }

    public Pet EditPetBreed(Guid Id, string breed)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangeBreed(breed);
                obj = item;
            }
        }

        return obj;
    }

    public Pet EditPetBirthDate(Guid Id, DateOnly birthDate)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangeBirthDate(birthDate);
                obj = item;
            }
        }

        return obj;
    }

    public Pet EditPetSex(Guid Id, string sex)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangeSex(sex);
                obj = item;
            }
        }

        return obj;
    }

    public Pet EditPetOwner(Guid Id, Guid owner)
    {
        Pet obj = null;
        foreach (var item in Databases.Database.Pets)
        {
            if (item.IdAnimal == Id)
            {
                item.ChangeIdOwner(owner);
                obj = item;
            }
        }

        return obj;
    }

    public void Remove(Pet pet)
    {
        Databases.Database.Pets.Remove(pet);
    }

    public void GetById(Guid Id)
    {
        foreach (var pet in Databases.Database.Pets)
        {
            if (pet.IdAnimal == Id)
            {
                Console.WriteLine("Id: " + pet.IdAnimal 
                                         + " Name: " + pet.Name 
                                         + " Breed: " + pet.Breed 
                                         + "SpecieNameCommon: " +  pet.SpecieNameCommon
                                         + "BirthDate: " + pet.BirthDate
                                         + "Sex: " + pet.Sex 
                                         + "Owner: " + pet.IdOwner);
            }
        }
    }

    public void GetAllPets()
    {
        foreach (var pet in Databases.Database.Pets)
        {
            
            Console.WriteLine("Id: " + pet.IdAnimal 
                              + " Name: " + pet.Name 
                              + " Breed: " + pet.Breed 
                              + "SpecieNameCommon: " +  pet.SpecieNameCommon
                              + "BirthDate: " + pet.BirthDate
                              + "Sex: " + pet.Sex 
                              + "Owner: " + pet.IdOwner);
            
        }
    }
    
    
}