using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation_Layer.Controllers;

public class EmployeeController(IEmployeeService Service, ILogger<EmployeeController> logger,
    IWebHostEnvironment env, IMapper mapper, IDepartmentService departmentService) : Controller
{
    [HttpGet]
    public IActionResult Index(string? searchValue)
    {
        if (string.IsNullOrWhiteSpace(searchValue))
            return View(Service.GetAll());
        return View(Service.GetAll(searchValue));
    }

    [HttpGet]
    public IActionResult Create()
    {
        var departments = departmentService.GetAllNames().ToList();
        var selectList = new SelectList(departments, "Id", "Name");
        ViewBag.DepartmentName = selectList;
        return View();
    }

    [HttpPost]
    public IActionResult Create([FromForm] EmployeeRequest request)
    {
        // Validation => Server side
        if (!ModelState.IsValid)
            return View(request);
        try
        {
            var result = Service.Add(request);
            if (result > 0)
            {
                TempData["Message"] = "Employee Added Successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["Message"] = "Employee Can Not Be Added!";
            //ModelState.AddModelError(string.Empty, "Unable to add a Employee right now!");

        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }
        return View(request);
    }

    [HttpGet]
    public IActionResult Details(int? id)
    {
        EmployeeDetailsResponse? Employee;
        (bool flowControl, IActionResult value) = ValidateEmployeeId(id, out Employee);
        if (!flowControl)
            return value;
        return View(Employee);
    }

    [HttpGet]
    public IActionResult Edit(int? id)
    {
        EmployeeDetailsResponse? Employee;
        (bool flowControl, IActionResult value) = ValidateEmployeeId(id, out Employee);
        if (!flowControl)
            return value;
        var departments = departmentService.GetAllNames().ToList();
        var selectList = new SelectList(departments, "Id", "Name", Employee!.DepartmentId); // add selected one
        ViewBag.DepartmentName = selectList; 

        return View(mapper.Map<EmployeeUpdateRequest>(Employee));
    }


    [HttpPost]
    public IActionResult Edit([FromRoute] int? id, EmployeeUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);
        if (!id.HasValue)
            return BadRequest();
        if (id.Value != request.Id)
            return BadRequest();

        try
        {
            var result = Service.Update(request);
            if (result > 0)
                return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, "Unable to Update a Employee right now!");
        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }
        return View(request);
    }

    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var Employee = Service.GetById(id.Value);
        if (Employee is null)
            return NotFound();
        return View(Employee);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult ConfirmDelete(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var Employee = Service.GetById(id.Value);
        try
        {
            var isDeleted = Service.Delete(id.Value);
            if (isDeleted > 0)
                return RedirectToAction(nameof(Index));
            else
                return BadRequest();
        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }

        return View(Employee);
    }
    private (bool flowControl, IActionResult value) ValidateEmployeeId(int? id, out EmployeeDetailsResponse? Employee)
    {

        if (!id.HasValue)
        {
            Employee = default!;
            return (flowControl: false, value: BadRequest());
        }
        Employee = Service.GetByIdWithInclude(id.Value);
        if (Employee is null)
            return (flowControl: false, value: NotFound());
        return (flowControl: true, value: null);
    }
}
