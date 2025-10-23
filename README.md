# 🐾 PetCare System

PetCare is a C#-based console application designed to manage veterinary clinic operations efficiently. 
It provides functionality for registering owners, pets, and veterinarians, as well as scheduling and managing medical appointments. 
This project showcases object-oriented programming (OOP) principles such as encapsulation, inheritance, and abstraction, applied in a real-world healthcare context.

---

## 🧩 Project Overview

PetCare was created as a learning and demonstration project to understand the fundamentals of software architecture, 
object-oriented programming, and clean code practices in **C# (.NET 8.0)**.

The main goal of this project is to simulate a small veterinary management system that could be expanded into a real-world application with a graphical interface or a web backend.

---

## ⚙️ Key Features

- 🐶 **Pet Management:** Register, update, and list pets with details such as species, breed, and medical history.
- 👩‍⚕️ **Veterinarian Management:** Store information about veterinarians including specialties and assigned appointments.
- 👤 **Owner Management:** Track pet owners’ information and associate them with their pets.
- 📅 **Appointment Scheduling:** Create, view, and cancel medical appointments between pets and veterinarians.
- 💾 **Data Persistence (optional):** Can be extended to use a database or file storage.

---

## 🏗️ Project Structure

```
PetCare/
│
├── Models/
│   ├── Appointment.cs       # Represents a medical appointment
│   ├── Owner.cs             # Represents the pet owner
│   ├── Pet.cs               # Represents the pet entity
│   ├── Veterinarian.cs      # Represents the veterinarian entity
│
├── Repository/
│   ├── IGenericRepository.cs  # Interface for repository pattern
│   ├── PetRepository.cs       # Implementation for managing Pet entities
│   ├── AppointmentRepository.cs # Manages Appointment data
│
├── Services/
│   ├── AppointmentService.cs  # Handles logic for scheduling appointments
│   ├── PetService.cs          # Business logic for managing pets
│
├── Program.cs                 # Application entry point
└── README.md                  # Documentation
```

---

## 💡 Object-Oriented Concepts Applied

### 1. **Encapsulation**
Each entity (Pet, Owner, Veterinarian) encapsulates its own data and exposes methods for interaction through public properties and constructors.

### 2. **Abstraction**
The repository interfaces (e.g., `IGenericRepository`) hide the complexity of data handling from the main program.

### 3. **Inheritance**
Common properties could be shared by extending base classes, e.g., both `Owner` and `Veterinarian` could inherit from a `Person` class.

### 4. **Polymorphism**
Repository implementations demonstrate polymorphism through the use of interfaces and dependency injection.

---

## 🚀 How to Run the Project

### ✅ Prerequisites
Make sure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Any C# IDE (e.g., Visual Studio, Rider, VS Code with C# extension)

### ▶️ Steps

1. Clone the repository or extract the ZIP file:
   ```bash
   git clone https://github.com/c-correa/historia_usuario
   cd PetCare
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

---

## 🧠 Key Files Explained

| File | Description |
|------|--------------|
| **Program.cs** | Entry point of the application. Instantiates main services and runs the system loop. |
| **Appointment.cs** | Defines the structure of a medical appointment. |
| **EmailSender.cs** | (If included) Handles the process of sending appointment confirmation emails using SMTP. |
| **Repository Pattern** | Provides an abstraction layer between the data access logic and the business logic. |

---

## 💻 Example: Appointment Creation Flow

1. The user inputs a pet and a veterinarian.
2. The `AppointmentService` validates the data.
3. The system creates an instance of `Appointment`.
4. The `AppointmentRepository` saves the appointment.
5. The confirmation email (optional) is sent through `EmailSender`.

```csharp
var appointment = new Appointment(date, reason, pet, veterinarian);
appointmentRepository.Add(appointment);
```

---

## 📧 SMTP & Email Explanation

SMTP (Simple Mail Transfer Protocol) is the protocol used to send emails.  
In the `EmailSender.cs` file, the system configures the SMTP client to send emails using credentials and server configuration like Gmail.

```csharp
var smtp = new SmtpClient("smtp.gmail.com")
{
    Port = 587,
    Credentials = new NetworkCredential("yourEmail@gmail.com", "appPassword"),
    EnableSsl = true,
};
smtp.Send("yourEmail@gmail.com", toEmail, subject, body);
```

---

## 🔧 Future Improvements

- 🌐 Implement a Web API version using ASP.NET Core.
- 🗃️ Connect to a SQL Server or MongoDB database.
- 📱 Build a responsive web interface using React or Blazor.
- 📊 Add reporting and analytics for appointments and pet health tracking.
- 🧩 Implement dependency injection for better scalability.

---

## 👩‍💻 Author

**Cristian Correa**
Clan: Caiman
https://github.com/c-correa

---

## 📜 License

This project is open-source under the [MIT License](https://opensource.org/licenses/MIT).

---

⭐ **If you find this project useful, please consider giving it a star on GitHub!**
