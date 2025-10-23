namespace PetCareConsole.Models;

public class Animal
{
    public Guid IdAnimal { get;  }
    public string SpecieNameCommon { get; protected set; }
    public string Breed { get; protected set; }
    public DateOnly BirthDate { get; protected set; }
    public string Sex  { get; protected set; }
    
    
    public Animal(string specieNameCommon, string breed, DateOnly birthDate,string sex)
    {
        IdAnimal =  Guid.NewGuid();
        this.SpecieNameCommon = specieNameCommon;
        this.Breed = breed;
        this.BirthDate = birthDate;
        this.Sex = sex;

    }

    public void ChangeSpecieNameCommon(string specieNameCommon)
    {
        this.SpecieNameCommon = specieNameCommon;
    }

    public void ChangeBreed(string breed)
    {
        this.Breed = breed;
    }

    public void ChangeBirthDate(DateOnly birthDate)
    {
        this.BirthDate = birthDate;
    }

    public void ChangeSex(string sex)
    {
        this.Sex = sex;
    }


}