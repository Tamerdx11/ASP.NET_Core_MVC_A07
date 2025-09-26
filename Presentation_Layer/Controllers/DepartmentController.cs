namespace Presentation_Layer.Controllers;

public class DepartmentController(IDepartmentService Service, ILogger<DepartmentController> logger, IWebHostEnvironment env) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var departments = Service.GetAll();
        return View(departments);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create([FromForm] DepartmentRequest request)
    {
        // Validation => Server side
        if (!ModelState.IsValid)
            return View(request);

        try
        {
            var result = Service.Add(request);
            if (result > 0)
                return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, "Unable to add a Department right now!");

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
        if (!id.HasValue)
            return BadRequest();
        var department = Service.GetById(id.Value);
        if (department is null)
            return NotFound();
        return View(department);
    }
    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var department = Service.GetById(id.Value);
        if (department is null)
            return NotFound();
        return View(department.ToUpdateRequest());
    }

    [HttpPost]
    public IActionResult Edit([FromRoute] int? id, DepartmentUpdateRequest request)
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
            ModelState.AddModelError(string.Empty, "Unable to Update a Department right now!");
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
        var department = Service.GetById(id.Value);
        if (department is null)
            return NotFound();
        return View(department);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult ConfirmDelete(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var department = Service.GetById(id.Value);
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
             
        }

        return View(department);
    }
}
