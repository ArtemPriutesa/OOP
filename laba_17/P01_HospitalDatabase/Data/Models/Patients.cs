using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace P01_HospitalDatabase.Data.Models
{
public class Patient
{
    public int PatientId { get; set;}
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set;}
    [Required]
    [MaxLength(50)]
    public string LastName { get; set;} 
    [Required]
    [MaxLength(250)]
    public string Address { get; set;}
    [Required]
    [MaxLength(80)]
    public string Email { get; set;}
    public bool HasInsurance { get; set;}

    public ICollection<PatientMedicament> Prescriptions { get; set; } = new List<PatientMedicament>();
    public ICollection<Visitation> Visitation { get; set; } = new List<Visitation>();
    public ICollection<Diagnose> Diagnose { get; set; } = new List<Diagnose>();
}
}