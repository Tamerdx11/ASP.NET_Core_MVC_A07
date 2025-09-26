using Business_Logic_Layer.DTOs;

namespace Business_Logic_Layer.Services.Base;

public interface IEmployeeService
{
    EmployeeDetailsResponse? GetById(int id);
    EmployeeDetailsResponse? GetByIdWithInclude(int id);
    IEnumerable<EmployeeResponse> GetAll();
    IEnumerable<EmployeeResponse> GetAll(string? searchValue);
    int Update(EmployeeUpdateRequest request);
    int Delete(int id);
    int Add(EmployeeRequest request);
}
