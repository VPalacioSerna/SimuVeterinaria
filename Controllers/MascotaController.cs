using Microsoft.AspNetCore.Mvc;
using SimuVeterianaria.DTO.MascotaDTO;
using SimuVeterianaria.Interfaces;

namespace SimuVeterianaria.Controllers;

public class MascotaController : Controller
{
  private readonly IMascotaService _mascotaService;
  private readonly IPropietarioService _propietarioService;
  
  public MascotaController(IMascotaService mascotaService, IPropietarioService propietarioService)
  {
    _mascotaService =  mascotaService;
    _propietarioService = propietarioService;
  }
  
  [HttpGet]
  public async Task<IActionResult> Index()
  {
    var response = await _mascotaService.GetAll();
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return View(new List<MascotaResponseDTO>());
    }
    return View(response.Data);
  }

  [HttpGet]
  public async Task<IActionResult> Show(int id)
  {
    var response = await _mascotaService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index");
    }
    return View(response.Data);
  }

  [HttpGet]
  public async Task<IActionResult> Create()
  {
    var propietarios = await _propietarioService.GetAll();
    ViewBag.Propietarios = propietarios.Data;
    return View(new CreateMascotaDTO());
  }
  
  [HttpPost]
  public async Task<IActionResult> Store(CreateMascotaDTO dto)
  {
    if (!ModelState.IsValid)
    {
      var propietarios = await _propietarioService.GetAll();
      ViewBag.Propietarios = propietarios.Data;
      return View("Create", dto);
    }

    var response = await _mascotaService.Create(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Index");
    }

    TempData["Error"] = response.Message;
    var propietariosRetry = await _propietarioService.GetAll();
    ViewBag.Propietarios = propietariosRetry.Data;
    return View("Create", dto);
  }
  
  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var response = await _mascotaService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index");
    }

    var propietarios = await _propietarioService.GetAll();
    ViewBag.Propietarios = propietarios.Data;

    var dto = new UpdateMascotaDTO
    {
      Id             = response.Data.Id,
      Nombre         = response.Data.Nombre,
      Especie        = response.Data.Especie,
      Raza           = response.Data.Raza,
      Edad           = response.Data.Edad,
      Peso           = response.Data.Peso,
      Propietario_id = response.Data.Propietario_id
    };

    return View(dto); //le lleva a la vista los datos actuales
  }
  
  [HttpPost]
  public async Task<IActionResult> Update(UpdateMascotaDTO dto)
  {
    if (!ModelState.IsValid)
    {
      var propietarios = await _propietarioService.GetAll();
      ViewBag.Propietarios = propietarios.Data;
      return View("Edit", dto);
    }

    var response = await _mascotaService.Update(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Index");
    }

    //si da error vuelve a cargar los datos
    TempData["Error"] = response.Message;
    var propietariosRetry = await _propietarioService.GetAll();
    ViewBag.Propietarios = propietariosRetry.Data;
    return View("Edit", dto);
  }
  
  [HttpPost]
  public async Task<IActionResult> Delete(int id)
  {
    var response = await _mascotaService.Delete(id);
    TempData[response.Success ? "Success" : "Error"] = response.Message;
    return RedirectToAction("Index");
  }
  
  
}