namespace ForViolka.Dtos;

public sealed record AppointmentResponse(
    int Id,
    string DoctorName,
    string Specialty,
    DateTime Date);
