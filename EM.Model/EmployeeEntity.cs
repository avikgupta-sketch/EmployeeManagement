namespace EM.Model
{
    public class EmployeeEntity
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Department { get; set; }

        public decimal Salary { get; set; }

        //public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
