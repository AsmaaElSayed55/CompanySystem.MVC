using Company.DataAccess.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataAccess.Models.EmployeeModule
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; }=null!;
        public int Age { get; set; }
        public string? Address { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; } // check box
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime HiringDate { get; set; }

        // Gender  ==> Enum [Male, Female]
        public Gender Gender { get; set; }
        // EmployeeType ==> Enum [FullTime, PartTime]
        public EmployeeType EmployeeType { get; set; }
    }
}
