using Microsoft.AspNetCore.Mvc;
using SimuVeterianaria.DTO.VeterinarioDTO;
using SimuVeterianaria.Interfaces;

namespace SimuVeterianaria.Controllers;

public class VeterinarioController : Controller
{
  private readonly IVeterinarioService _veterinarioService;

  public VeterinarioController(IVeterinarioService veterinarioService)
  {
    _veterinarioService = veterinarioService;
  }
  
  [HttpGet]
  public async Task<IActionResult> Index()
  {
    var response = await _veterinarioService.GetAll();
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return View(new List<VeterinarioResponseDTO>());
    }
    return View(response.Data);
  }
  
  [HttpGet]
  public async Task<IActionResult> Show(int id)
  {
    var response = await _veterinarioService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index");
    }
    return View(response.Data);
  }

  [HttpGet]
  public IActionResult Create()
  {
    return View(new CreateVeterinarioDTO());
  }

  [HttpPost]
  public async Task<IActionResult> Store(CreateVeterinarioDTO dto)
  {
    if (!ModelState.IsValid)
      return View("Create", dto);

    var response = await _veterinarioService.Create(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Index");
    }

    TempData["Error"] = response.Message;
    return View("Create", dto);
  }
  
  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var response = await _veterinarioService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index");
    }

    var dto = new UpdateVeterinarioDTO
    {
      Id           = response.Data.Id,
      Nombre       = response.Data.Nombre,
      Especialidad = response.Data.Especialidad
    };

    return View(dto);
  }
  
  [HttpPost]
  public async Task<IActionResult> Update(UpdateVeterinarioDTO dto)
  {
    if (!ModelState.IsValid)
      return View("Edit", dto);

    var response = await _veterinarioService.Update(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Index");
    }

    TempData["Error"] = response.Message;
    return View("Edit", dto);
  }
  
  [HttpPost]
  public async Task<IActionResult> Delete(int id)
  {
    var response = await _veterinarioService.Delete(id);
    TempData[response.Success ? "Success" : "Error"] = response.Message;
    return RedirectToAction("Index");
  }
}