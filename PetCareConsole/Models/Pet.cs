namespace PetCareConsole.Models;

public class Pet : Animal
{
    public string Name { get; private set; }
    public Guid IdOwner { get; private set; }

    
    public Pet(string specieNameCommon, string breed, DateOnly birthDate, string sex, string name, Guid idOwner) 
        : 
        base(
        specieNameCommon, 
        breed,
        birthDate, sex)
    {
        this.Name = name;
        this.IdOwner = idOwner;

    }


    public void ChangePetName(string petName)
    {
        this.Name = petName;
    }

    public void ChangeIdOwner(Guid idOwner)
    {
        this.IdOwner = idOwner;
    }
}