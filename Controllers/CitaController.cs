using Microsoft.AspNetCore.Mvc;
using SimuVeterianaria.DTO.CitaDTO;
using SimuVeterianaria.Interfaces;
using SimuVeterianaria.Models;

namespace SimuVeterianaria.Controllers;

public class CitaController : Controller
{
  private readonly ICitaService       _citaService;
  private readonly IMascotaService    _mascotaService;
  private readonly IVeterinarioService _veterinarioService;

  public CitaController(
    ICitaService citaService,
    IMascotaService mascotaService,
    IVeterinarioService veterinarioService)
  {
    _citaService        = citaService;
    _mascotaService     = mascotaService;
    _veterinarioService = veterinarioService;
  }
  
  [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _citaService.GetAll();
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<CitaResponseDTO>());
        }
        return View(response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var response = await _citaService.GetById(id);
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
        await CargarViewBags();
        return View(new CreateCitaDTO { FechaInicio = DateTime.Now, FechaFin = DateTime.Now.AddHours(1) });
    }

    [HttpPost]
    public async Task<IActionResult> Store(CreateCitaDTO dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarViewBags();
            return View("Create", dto);
        }

        var response = await _citaService.Create(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Error"] = response.Message;
        await CargarViewBags();
        return View("Create", dto);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _citaService.GetById(id);
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }

        if (response.Data.Estado == EstadoCita.Cancelada.ToString() ||
            response.Data.Estado == EstadoCita.Atendida.ToString())
        {
            TempData["Error"] = "No se puede modificar una cita cancelada o atendida";
            return RedirectToAction("Index");
        }

        ViewBag.Estados = Enum.GetValues<EstadoCita>();

        var dto = new UpdateCitaDTO
        {
            Id          = response.Data.Id,
            FechaInicio = response.Data.FechaInicio,
            FechaFin    = response.Data.FechaFin,
            Estado      = Enum.Parse<EstadoCita>(response.Data.Estado)
        };

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateCitaDTO dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Estados = Enum.GetValues<EstadoCita>();
            return View("Edit", dto);
        }

        var response = await _citaService.Update(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Error"] = response.Message;
        ViewBag.Estados = Enum.GetValues<EstadoCita>();
        return View("Edit", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _citaService.Delete(id);
        TempData[response.Success ? "Success" : "Error"] = response.Message;
        return RedirectToAction("Index");
    }

    // Método privado para no repetir la carga de selects
    private async Task CargarViewBags()
    {
        var mascotas     = await _mascotaService.GetAll();
        var veterinarios = await _veterinarioService.GetAll();
        ViewBag.Mascotas     = mascotas.Data;
        ViewBag.Veterinarios = veterinarios.Data;
    }
}