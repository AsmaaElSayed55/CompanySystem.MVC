namespace Company.DataAccess.Models.Shared
{
    public class BaseEntity // Include The Common Properties of the Department Table in the Database
    {
        public int Id { get; set; } // Primary Key
        public int CreatedBy { get; set; } // Foreign Key to the User Table
        public DateTime? CreatedOn { get; set; } // Date and Time of Creation the record
        public int ModifiedBy { get; set; } // Foreign Key to the User Table
        public DateTime? ModifiedOn { get; set; } // Date and Time of Modification the record
        public bool IsDeleted { get; set; } // Soft Delete Flag
    }
}