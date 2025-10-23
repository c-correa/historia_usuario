using PetCareConsole.Interfaces;
using PetCareConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PetCareConsole.Repositories
{
    public class VeterinarianRepository : IVeterinarianRepository
    {
        // Lista interna readonly
        private readonly List<Veterinarian> _veterinarians = Databases.Database.Veterinarians;

        // Exposición solo lectura
        public IReadOnlyList<Veterinarian> Veterinarians => _veterinarians;

        public Veterinarian AddVeterinarian(Veterinarian person)
        {
            _veterinarians.Add(person);
            return person;
        }

        public Veterinarian EditVeterinarianName(Guid Id, string name)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null) vet.ChangeName(name);
            return vet;
        }

        public Veterinarian EditVeterinarianBirthdate(Guid Id, DateOnly date)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null) vet.ChangeBirthdate(date);
            return vet;
        }

        public Veterinarian EditVeterinarianAddress(Guid Id, string address)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null) vet.ChangeAddress(address);
            return vet;
        }

        public Veterinarian EditVeterinarianPhoneNumber(Guid Id, string phoneNumber)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null) vet.ChangePhoneNumber(phoneNumber);
            return vet;
        }

        public Veterinarian EditVeterinarianEmail(Guid Id, string email)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null) vet.ChangeEmail(email);
            return vet;
        }

        public void GetById(Guid Id)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null)
            {
                Console.WriteLine($"Name: {vet.Name}, Birthdate: {vet.Birthdate}, Phone: {vet.PhoneNumber}, Address: {vet.Address}, Email: {vet.Email}");
            }
            else
            {
                Console.WriteLine("No veterinarian found with this Id");
            }
        }

        public void GetAll()
        {
            foreach (var vet in _veterinarians)
            {
                Console.WriteLine($"Id: {vet.IdPerson} Name: {vet.Name}, Birthdate: {vet.Birthdate}, Phone: {vet.PhoneNumber}, Address: {vet.Address}, Email: {vet.Email}");
            }
        }

        public void RemoveVeterinarian(Guid Id)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null)
            {
                _veterinarians.Remove(vet);
                Console.WriteLine("Person deleted successfully");
            }
            else
            {
                Console.WriteLine("No veterinarian found with this Id");
            }
        }

        public void AddThingFromListPerson(MedicalAppointment date, Guid Id)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null)
            {
                vet.Dates.Add(date);
            }
        }

        public void RemoveThingFromListPerson(MedicalAppointment date, Guid Id)
        {
            var vet = _veterinarians.FirstOrDefault(v => v.IdPerson == Id);
            if (vet != null)
            {
                vet.Dates.Remove(date);
            }
        }
    }
}
