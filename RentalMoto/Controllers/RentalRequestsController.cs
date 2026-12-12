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
    private readonly CustomerService _customerService;

    public RentalRequestsController(
        RentalRequestService rentalRequestService,
        RentalContractService rentalContractService,
        CustomerService customerService)
    {
        _rentalRequestService = rentalRequestService;
        _rentalContractService = rentalContractService;
        _customerService = customerService;
    }

    private bool IsStaffOrManager => User.IsInRole(nameof(Role.STAFF)) || User.IsInRole(nameof(Role.MANAGER));

    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        RequestStatus? parsedStatus;
        if (status == null)
        {
            parsedStatus = RequestStatus.PENDING;
        }
        else if (string.IsNullOrWhiteSpace(status) || status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            parsedStatus = null;
        }
        else if (Enum.TryParse<RequestStatus>(status, ignoreCase: true, out var s))
        {
            parsedStatus = s;
        }
        else
        {
            parsedStatus = RequestStatus.PENDING;
        }

        ViewBag.StatusFilter = parsedStatus;

        if (!IsStaffOrManager)
        {
            var customerId = await ResolveCurrentCustomerIdAsync();
            if (!customerId.HasValue)
            {
                return View(new List<RentalRequest>());
            }

            var ownRequests = await _rentalRequestService.FindByStatusAsync(parsedStatus, customerId.Value);
            return View(ownRequests);
        }

        var requests = await _rentalRequestService.FindByStatusAsync(parsedStatus);
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            int? restrictToCustomerId = null;
            if (!IsStaffOrManager)
            {
                restrictToCustomerId = await ResolveCurrentCustomerIdAsync() ?? -1;
            }

            await _rentalRequestService.CancelAsync(id, restrictToCustomerId);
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
        try
        {
            var request = await _rentalRequestService.GetByIdAsync(id);
            if (request.Status != RequestStatus.PENDING)
            {
                TempData["ErrorMessage"] = $"Yêu cầu #{id} không còn ở trạng thái Chờ xác nhận.";
                return RedirectToAction("Index");
            }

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
        catch (NotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Index");
        }
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateContract(CreateContractViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRequestHeaderAsync(model);
            return View(model);
        }

        int staffId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        try
        {
            var contract = await _rentalContractService.CreateContractAsync(model.RequestId, staffId, model.DepositAmount!.Value);
            TempData["SuccessMessage"] = $"Đã lập hợp đồng #{contract.Id}. Xe chuyển trạng thái Đang thuê.";
            return RedirectToAction("Index", "Contracts");
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateRequestHeaderAsync(model);
            return View(model);
        }
    }

    private async Task<int?> ResolveCurrentCustomerIdAsync()
    {
        string? fullName = User.FindFirst("FullName")?.Value;
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return null;
        }

        var customer = await _customerService.FindByFullNameAsync(fullName);
        return customer?.Id;
    }

    private async Task PopulateRequestHeaderAsync(CreateContractViewModel model)
    {
        try
        {
            var request = await _rentalRequestService.GetByIdAsync(model.RequestId);
            var estimate = RentalContractService.CalculateEstimate(
                request.Vehicle!, request.RentalType, request.RequestedStart, request.RequestedEnd);

            model.CustomerName = request.Customer!.FullName;
            model.VehicleLicensePlate = request.Vehicle!.LicensePlate;
            model.RentalType = request.RentalType;
            model.EstimatedTotalFee = estimate.totalFee;
        }
        catch (NotFoundException)
        {
            // Giu nguyen du lieu hien tai de hien thi loi
        }
    }
}
