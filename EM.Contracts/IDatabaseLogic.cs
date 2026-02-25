using EM.Model;

namespace EM.Contracts
{
    public interface IDatabaseLogic
    {
        List<EmployeeEntity> GetAll();
        EmployeeEntity Add(EmployeeEntity employee);
        EmployeeEntity GetById(int id);
    }
}
