namespace WebApi_Error_Handling_App.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        // Foreign Key
        public int DepartmentId { get; set; }

        // Navigation property
        public Department Department { get; set; }
    }

}
