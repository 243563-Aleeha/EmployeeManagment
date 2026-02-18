using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace EmployeeManagment
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [Required]
        public string Name { get; set; }

        public string FatherName { get; set; }

        // CNIC stored as string because it can start with zero, but must be 13 digits
        [Required]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "CNIC must be 13 digits.")]
        public string CNIC { get; set; }

        public string Designation { get; set; }

        public decimal Salary { get; set; }

        public string Department { get; set; }

        public DateTime HireDate { get; set; }
    }
}
