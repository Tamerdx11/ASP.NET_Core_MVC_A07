using AutoMapper.QueryableExtensions;
using Business_Logic_Layer.DTOs;
using Business_Logic_Layer.Services.Base;
using Data_Access_Layer.Entites;
using Data_Access_Layer.Repositories.BaseRepository;

namespace Business_Logic_Layer.Services;

public class DepartmentService(IRepository<Department> _repository, IMapper mapper) : IDepartmentService
{
    public int Add(DepartmentRequest request)
    {
        return _repository.Add(request.ToDepartment());
    }

    public int Delete(int id)
    {
        var department = _repository.GetById(id);
        if (department is not null)
            return _repository.Delete(department);
        else
            return 0;
    }

    public IEnumerable<DepartmentResponse> GetAll()
    {
        return _repository.GetAll().Select(d => d.ToResponse());
    }

    public DepartmentDetailsResponse? GetById(int id)
    {
        return _repository.GetById(id)?.ToDetailsResponse();
    }

    public int Update(DepartmentUpdateRequest request)
    {
        return _repository.Update(request.ToDepartment());
    }

    public IQueryable<DepartmentSelection> GetAllNames()
    {
        return _repository.GetAllAsQueryable().ProjectTo<DepartmentSelection>(mapper.ConfigurationProvider);
    }

}
