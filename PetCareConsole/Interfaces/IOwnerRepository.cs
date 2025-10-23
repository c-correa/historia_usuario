using PetCareConsole.Models;

namespace PetCareConsole.Interfaces;

public interface IOwnerRepository
{
    IReadOnlyList<Owner> Owners { get; }
    Owner AddOwner(Owner person);
    Owner EditOwnerName(Guid Id, string name);
    Owner EditOwnerBirthdate(Guid Id, DateOnly date);
    Owner EditOwnerAddress(Guid Id, string address);
    Owner EditOwnerPhoneNumber(Guid Id, string phoneNumber);
    Owner EditOwnerEmail(Guid Id, string email);
    void GetById(Guid Id);
    void GetAll();
    void RemoveOwner(Guid Id);
    void AddThingFromListOwner(Pet pet, Guid Id);
    void RemoveThingFromListOwner(Pet pet, Guid Id);
}