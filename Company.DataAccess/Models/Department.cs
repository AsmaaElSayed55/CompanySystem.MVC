namespace Company.DataAccess.Models
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = null!; // Department Name
        public string Code { get; set; } = null!; // Department Code
        public string? Description { get; set; } // Department Description
    }
}
