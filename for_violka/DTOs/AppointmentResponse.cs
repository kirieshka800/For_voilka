namespace for_violka.DTOs;

public record AppointmentResponse(
    int id,
    string PatientName,
    string DoctorName,
    string Specialty,
    DateTime Date);
    