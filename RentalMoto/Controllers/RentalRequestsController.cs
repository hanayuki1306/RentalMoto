using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalMoto.Models;
using RentalMoto.Services;
using RentalMoto.ViewModels;

namespace RentalMoto.Controllers;

/// <summary>
/// MODULE-01 (phan quan ly): xem danh sach yeu cau dat thue.
/// MODULE-02: Lap hop dong & thanh toan coc (UC-04).
/// </summary>
[Authorize]
public class RentalRequestsController : Controller
{
    private readonly RentalRequestService _rentalRequestService;
    private readonly RentalContractService _rentalContractService;

    public RentalRequestsController(RentalRequestService rentalRequestService, RentalContractService rentalContractService)
    {
        _rentalRequestService = rentalRequestService;
        _rentalContractService = rentalContractService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(RequestStatus? status = RequestStatus.PENDING)
    {
        ViewBag.StatusFilter = status;
        var requests = await _rentalRequestService.FindByStatusAsync(status);
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _rentalRequestService.CancelAsync(id);
            TempData["SuccessMessage"] = $"Đã hủy yêu cầu #{id}";
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpGet]
    public async Task<IActionResult> CreateContract(int id)
    {
        var request = await _rentalRequestService.GetByIdAsync(id);
        var estimate = RentalContractService.CalculateEstimate(
            request.Vehicle!, request.RentalType, request.RequestedStart, request.RequestedEnd);

        var model = new CreateContractViewModel
        {
            RequestId = request.Id,
            CustomerName = request.Customer!.FullName,
            VehicleLicensePlate = request.Vehicle!.LicensePlate,
            RentalType = request.RentalType,
            EstimatedTotalFee = estimate.totalFee,
        };
        return View(model);
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateContract(CreateContractViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int staffId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            var contract = await _rentalContractService.CreateContractAsync(model.RequestId, staffId, model.DepositAmount!.Value);
            TempData["SuccessMessage"] = $"Đã lập hợp đồng #{contract.Id}. Xe chuyển trạng thái Đang thuê.";
            return RedirectToAction("Index");
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
}
