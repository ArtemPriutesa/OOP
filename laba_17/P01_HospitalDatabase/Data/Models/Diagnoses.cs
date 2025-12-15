using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace P01_HospitalDatabase.Data.Models
{
    public class Diagnose
    {
        public int DiagnoseId { get; set;}
        [MaxLength(50)]
        public string Name { get; set;}
        [MaxLength(250)]
        public string Comments { get; set;}
        public int PatientID { get; set;}
    }
}