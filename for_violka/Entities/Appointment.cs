namespace for_violka.Entities;

public class Appointment
{
    public int id { get; set; }
    public string Patientname { get; set; } = string.Empty;
    public string Doctorname { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsCanseled { get; set; }
    
}