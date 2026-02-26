using EM.Contracts;
using EM.Model;

namespace EM.ServiceLogic
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IDatabaseLogic _database;

        public EmployeeService(IDatabaseLogic database)
        {
            _database = database;
        }

        public List<EmployeeEntity> GetEmployees()
        {
            return _database.GetAll();
        }

        public EmployeeEntity AddEmployee(EmRequest request)
        {
            var employee = new EmployeeEntity
            {
                Name = request.Name,
                Department = request.Department,
                Salary = request.Salary
            };

            return _database.Add(employee);
        }
        public EmResponse GetEmployeeById(int id)
        {
            var EmployeeResponse = _database.GetById(id);

            
            if (EmployeeResponse == null) return null;

            
            return new EmResponse
            {
                Id = EmployeeResponse.Id,
                Name = EmployeeResponse.Name,
                Department = EmployeeResponse.Department,
                Salary = EmployeeResponse.Salary
            };
        }
    }
}
