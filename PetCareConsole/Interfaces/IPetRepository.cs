using PetCareConsole.Models;

namespace PetCareConsole.Interfaces;

public interface IPetRepository
{
    IReadOnlyList<Pet> Pets { get; }
    public Pet AddPet(Pet pet);
    public Pet EditPetName(Guid Id, string name);
    public Pet EditPetSpecieNameCommon(Guid Id, string name);
    public Pet EditPetBreed(Guid Id, string breed);
    public Pet EditPetBirthDate(Guid Id, DateOnly birthDate);
    public Pet EditPetSex(Guid Id, string sex);
    public Pet EditPetOwner(Guid Id, Guid owner);
    public void Remove(Pet pet);
    public void GetById(Guid Id);
    public void GetAllPets();
    
}