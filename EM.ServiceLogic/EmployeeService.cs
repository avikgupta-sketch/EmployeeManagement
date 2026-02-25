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
            var entity = _database.GetById(id);

            
            if (entity == null) return null;

            
            return new EmResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                Department = entity.Department,
                Salary = entity.Salary
            };
        }
    }
}
