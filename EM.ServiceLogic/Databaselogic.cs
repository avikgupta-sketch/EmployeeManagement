using EM.Contracts;
using EM.Model;

namespace EM.ServiceLogic
{
    public class DatabaseLogic : IDatabaseLogic
    {
        private static List<EmployeeEntity> _employees = new();

        private static int _id = 1;
        public DatabaseLogic()
        {
            
            if (!_employees.Any())
            {
                Add(new EmployeeEntity { Name = "John Doe", Department = "IT", Salary = 50000 });
                Add(new EmployeeEntity { Name = "Jane Smith", Department = "HR", Salary = 60000 });
            }
        }
        public List<EmployeeEntity> GetAll()
        {
            return _employees;
        }

        public EmployeeEntity Add(EmployeeEntity employee)
        {
            employee.Id = _id++;
            _employees.Add(employee);
            return employee;
        }
        public EmployeeEntity GetById(int id)
        {
            return _employees.FirstOrDefault(x => x.Id == id);
        }
    }
}
