using EM.Model;

namespace EM.Contracts
{
    public interface IEmployeeService
    {
        List<EmployeeEntity> GetEmployees();
        EmployeeEntity AddEmployee(EmRequest request);
        EmResponse GetEmployeeById(int id);
    }
}