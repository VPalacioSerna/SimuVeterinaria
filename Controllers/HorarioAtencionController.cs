using Microsoft.AspNetCore.Mvc;
using SimuVeterianaria.DTO.HorarioAtencionDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;

namespace SimuVeterianaria.Controllers;

public class HorarioAtencionController : Controller
{
  private readonly IHorarioAtencionService _horarioService;

  public HorarioAtencionController(IHorarioAtencionService horarioService)
  {
    _horarioService = horarioService;
  }
  
  [HttpGet]
  public IActionResult Create(int veterinarioId)
  {
    ViewBag.Dias = Enum.GetValues<DiaSemana>();
    return View(new CreateHorarioAtencionDTO { Veterinario_id = veterinarioId });
  }
  
  [HttpPost]
  public async Task<IActionResult> Store(CreateHorarioAtencionDTO dto)
  {
    if (!ModelState.IsValid)
    {
      ViewBag.Dias = Enum.GetValues<DiaSemana>();
      return View("Create", dto);
    }

    var response = await _horarioService.Create(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Show", "Veterinario", new { id = dto.Veterinario_id });
    }

    TempData["Error"] = response.Message;
    ViewBag.Dias = Enum.GetValues<DiaSemana>();
    return View("Create", dto);
  }
  
  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var response = await _horarioService.GetById(id);
    if (!response.Success)
    {
      TempData["Error"] = response.Message;
      return RedirectToAction("Index", "Veterinario");
    }

    ViewBag.Dias = Enum.GetValues<DiaSemana>();

    var dto = new UpdateHorarioAtencionDTO
    {
      Id             = response.Data.Id,
      Veterinario_id = response.Data.Veterinario_id,
      Dia            = response.Data.Dia,
      HoraInicio     = response.Data.HoraInicio,
      HoraFin        = response.Data.HoraFin
    };

    return View(dto);
  }
  
  [HttpPost]
  public async Task<IActionResult> Update(UpdateHorarioAtencionDTO dto)
  {
    if (!ModelState.IsValid)
    {
      ViewBag.Dias = Enum.GetValues<DiaSemana>();
      return View("Edit", dto);
    }

    var response = await _horarioService.Update(dto);
    if (response.Success)
    {
      TempData["Success"] = response.Message;
      return RedirectToAction("Show", "Veterinario", new { id = dto.Veterinario_id });
    }

    TempData["Error"] = response.Message;
    ViewBag.Dias = Enum.GetValues<DiaSemana>();
    return View("Edit", dto);
  }

  [HttpPost]
  public async Task<IActionResult> Delete(int id, int veterinarioId)
  {
    var response = await _horarioService.Delete(id);
    TempData[response.Success ? "Success" : "Error"] = response.Message;
    return RedirectToAction("Show", "Veterinario", new { id = veterinarioId });
  }
}