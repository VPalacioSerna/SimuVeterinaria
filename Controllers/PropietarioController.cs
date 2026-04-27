using Microsoft.AspNetCore.Mvc;
using SimuVeterianaria.DTO.PropietarioDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Services;

namespace SimuVeterianaria.Controllers;

public class PropietarioController : Controller
{
  private readonly IPropietarioService _propietarioService;

  public PropietarioController(IPropietarioService propietarioService)
  {
    _propietarioService =  propietarioService;
  }

  [HttpGet]
  public async Task<IActionResult> Index()
  {
    var response = await _propietarioService.GetAll();
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return View(new List<PropietarioResponseDTO>());
    }
    return View(response.Data);
  }

  [HttpGet]
  public async Task<IActionResult> Show(int id)
  {
    var response = await _propietarioService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return View(new List<PropietarioResponseDTO>());
    }
    return View(response.Data);
  }
  
  [HttpGet]
  public IActionResult Create()
  {
    return View(new CreatePropietarioDTO());
  }

  [HttpPost]
  public async Task<IActionResult> Store(CreatePropietarioDTO dto)
  {
    if (!ModelState.IsValid)
      return View("Create", dto);

    var response = await _propietarioService.Create(dto);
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
    var response = await _propietarioService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index");
    }

    var dto = new UpdatePropietarioDTO
    {
      Id        = response.Data.Id,
      Nombre    = response.Data.Nombre,
      Documento = response.Data.Documento,
      Telefono  = response.Data.Telefono,
      Email     = response.Data.Email
    };

    return View(dto);
  }

  [HttpPost]
  public async Task<IActionResult> Update(UpdatePropietarioDTO dto)
  {
    if (!ModelState.IsValid)
      return View("Edit", dto);

    var response = await _propietarioService.Update(dto);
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
    var response = await _propietarioService.Delete(id);
    TempData[response.Success ? "Success" : "Error"] = response.Message;
    return RedirectToAction("Index");
  }
  
} //fin class