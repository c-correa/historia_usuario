using PetCareConsole.Models;

namespace PetCareConsole.Interfaces;

public interface IPersonRepository
{
    Person AddPerson<T>(T person, List<T> people) where T : Person;
    Person EditPersonName<T>(Guid Id, List<T> people, string name) where T : Person;
    Person EditPersonBirthdate<T>(Guid Id, List<T> people, DateOnly date) where T : Person;
    Person EditPersonAddress<T>(Guid Id, List<T> people, string address) where T : Person;
    Person EditPersonPhoneNumber<T>(Guid Id, List<T> people, string phoneNumber) where T : Person;
    Person EditPersonEmail<T>(Guid Id, List<T> people, string email) where T : Person;
    void GetById<T>(Guid Id, List<T> people) where T : Person;
    void GetAll<T>(List<T> people) where T : Person;
    void RemovePerson<T>(Guid Id, List<T> people) where T : Person;
    
}