namespace WebApi_Error_Handling_App.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }

        // Navigation property
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }

}
