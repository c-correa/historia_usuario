
namespace PetCareConsole.Models;

public class Owner : Person
{
    public List<Pet> Pets { get; private set; }
    
    public Owner(string name,
        DateOnly birthdate, 
        string phoneNumber,
        string address,
        string email) : base(name,birthdate,phoneNumber,address,email)
    {
        this.Pets = new List<Pet>(); 
    }

}