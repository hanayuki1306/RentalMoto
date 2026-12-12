using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalMoto.Models;
using RentalMoto.Services;
using RentalMoto.ViewModels;

namespace RentalMoto.Controllers;

/// <summary>
/// MODULE-01: Tim kiem xe (UC-02) va Dat thue xe (UC-03).
/// </summary>
[Authorize]
public class VehiclesController : Controller
{
    private readonly VehicleService _vehicleService;
    private readonly RentalRequestService _rentalRequestService;

    public VehiclesController(VehicleService vehicleService, RentalRequestService rentalRequestService)
    {
        _vehicleService = vehicleService;
        _rentalRequestService = rentalRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(VehicleStatus? status = VehicleStatus.AVAILABLE)
    {
        ViewBag.StatusFilter = status;
        var vehicles = await _vehicleService.FindByStatusAsync(status);
        return View(vehicles);
    }

    [HttpGet]
    public async Task<IActionResult> Rent(int id)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        var model = new CreateRentalRequestViewModel
        {
            VehicleId = vehicle.Id,
            VehicleLicensePlate = vehicle.LicensePlate,
            RequestedStart = DateTime.Now.AddHours(1),
            RequestedEnd = DateTime.Now.AddDays(1),
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(CreateRentalRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _rentalRequestService.CreateAsync(model.CustomerId, model.VehicleId,
                model.RequestedStart, model.RequestedEnd);

            TempData["SuccessMessage"] = $"Đã gửi yêu cầu đặt thuê xe {model.VehicleLicensePlate} thành công. Chờ nhân viên xác nhận.";
            return RedirectToAction("Index");
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException or ConflictException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
}
