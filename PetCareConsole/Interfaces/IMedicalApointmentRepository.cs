using PetCareConsole.Models;

namespace PetCareConsole.Interfaces;

public interface IMedicalApointmentRepository
{
    IReadOnlyList<MedicalAppointment> MedicalApointments { get; }
    public MedicalAppointment AddMedicalApointment(MedicalAppointment medicalAppointment);
    public MedicalAppointment EditIdVeterinarianOfDate(Guid Id, Guid veterinarianOfDate);
    public MedicalAppointment EditIdOwnerOfDate(Guid Id, Guid ownerOfDate);
    public MedicalAppointment EditIdPetOfDate(Guid Id, Guid petOfDate);
    public MedicalAppointment EditDateOfStart(Guid Id, DateTime startDate);
    public MedicalAppointment EditDateOfEnd(Guid Id, DateTime endDate);
    public MedicalAppointment EditSymptoms(Guid Id, string symptoms);
    public void RemoveMedicalApointment(MedicalAppointment medicalAppointment);
    public void GetAll();
    public void GetById(Guid Id);

}