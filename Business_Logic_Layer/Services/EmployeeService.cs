using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace Business_Logic_Layer.Services;

public class EmployeeService(IRepository<Employee> _repository, IMapper mapper) : IEmployeeService
{
    public int Add(EmployeeRequest request)
    {
        return _repository.Add(mapper.Map<Employee>(request));
    }

    public int Delete(int id)
    {
        var employee = _repository.GetById(id);
        if (employee is not null)
            return _repository.Delete(employee);
        else
            return 0;
    }

    public IEnumerable<EmployeeResponse> GetAll()
    {
        //return _repository.GetAllAsQueryable().Select(e => new EmployeeResponse 
        //{
        //    Age = e.Age,
        //    Email = e.Email,
        //    Id = e.Id,
        //    IsActive = e.IsActive,
        //    EmployeeType = e.EmployeeType.ToString(),
        //    Gender = e.Gender.ToString(),
        //    Name = e.Name,
        //    Salary = e.Salary
        //}).ToList();

        //return _repository.GetAllAsQueryable().Select(e => mapper.Map<EmployeeResponse>(e));
          
        //return _repository.GetAll().Select(e => mapper.Map<EmployeeResponse>(e));

        return _repository.GetAllAsQueryable()
                  .ProjectTo<EmployeeResponse>(mapper.ConfigurationProvider)
                  .ToList();
    }

    public IEnumerable<EmployeeResponse> GetAll(string? searchValue)
    {
        return _repository.GetAllAsQueryable()
            .Where(e => e.Name.Contains(searchValue))
          .ProjectTo<EmployeeResponse>(mapper.ConfigurationProvider)
          .ToList();
    }

    public  EmployeeDetailsResponse? GetById(int id)
    {
        return mapper.Map<EmployeeDetailsResponse>(_repository.GetById(id));
    }

    public EmployeeDetailsResponse? GetByIdWithInclude(int id)
    {
        var emplloyee = _repository.GetAllAsQueryable().Include(e => e.Department).FirstOrDefault(e => e.Id == id);
        return mapper.Map<EmployeeDetailsResponse>(emplloyee);
    }

    public int Update(EmployeeUpdateRequest request)
    {
        return _repository.Update(mapper.Map<Employee>(request));
    }
}
