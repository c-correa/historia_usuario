using System.Runtime.InteropServices.JavaScript;

namespace PetCareConsole.Models;

public abstract class Person
{
    public Guid IdPerson { get; }
    public string Name { get; protected set; }
    public DateOnly Birthdate { get; protected set; }
    public string PhoneNumber { get; protected set; }
    public string Address { get; protected set; }
    
    public string Email { get; protected set; }
    

    public Person(string name,DateOnly birthdate, string phoneNumber,string address, string email)
    {
        IdPerson = Guid.NewGuid();
        this.Name = name;
        this.Birthdate = birthdate;
        this.Address = address;
        this.PhoneNumber = phoneNumber;
        this.Email = email;
    }

    public void ChangeName(string name)
    {
        this.Name = name;
    }

    public void ChangeBirthdate(DateOnly birthdate)
    {
        this.Birthdate = birthdate;
    }

    public void ChangePhoneNumber(string phoneNumber)
    {
        this.PhoneNumber = phoneNumber;
    }

    public void ChangeAddress(string address)
    {
        this.Address = address;
    }

    public void ChangeEmail(string email)
    {
        this.Email = email;
    }






}