using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.DataAccess.Models;
namespace Company.BusinessLogic.DTOs.Department
{
    public class GetDepartmentByIdDto
    {

        public int Id { get; set; } 
        public int CreatedBy { get; set; } // User ID of the creator 
        public DateTime? CreatedOn { get; set; }  // Date and time of creation
        public int ModifiedBy { get; set; } // User ID of the modifier
        public DateTime? ModifiedOn { get; set; } // Date and time of modification
        public bool IsDeleted { get; set; } 
        public string Name { get; set; } = string.Empty; 
        public string Code { get; set; } = string.Empty; 
        public string? Description  { get; set; }

        

        
    }
}
