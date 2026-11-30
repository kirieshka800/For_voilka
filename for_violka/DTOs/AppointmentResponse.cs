namespace for_violka.DTOs;

public record AppointmentResponse(
    int Id,
    string PatientName,
    string DoctorName,
    string Specialty,
    DateTime Date);
    