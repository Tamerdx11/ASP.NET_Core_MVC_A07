using Business_Logic_Layer.DTOs;

namespace Business_Logic_Layer.Services.Base;

public interface IDepartmentService
{
    DepartmentDetailsResponse? GetById(int id); 
    IEnumerable<DepartmentResponse> GetAll();
    int Update(DepartmentUpdateRequest request);
    int Delete(int id);
    int Add(DepartmentRequest request);

    public IQueryable<DepartmentSelection> GetAllNames();
}
