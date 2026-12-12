using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalMoto.Models;
using RentalMoto.Services;
using RentalMoto.ViewModels;

namespace RentalMoto.Controllers;

/// <summary>
/// MODULE-03: Tra xe & tinh phi phat sinh (UC-05).
/// </summary>
[Authorize]
public class ContractsController : Controller
{
    private readonly RentalContractService _rentalContractService;
    private readonly CustomerService _customerService;

    public ContractsController(RentalContractService rentalContractService, CustomerService customerService)
    {
        _rentalContractService = rentalContractService;
        _customerService = customerService;
    }

    private bool IsStaffOrManager => User.IsInRole(nameof(Role.STAFF)) || User.IsInRole(nameof(Role.MANAGER));

    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        ContractStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<ContractStatus>(status, ignoreCase: true, out var s))
            {
                parsedStatus = s;
            }
        }

        ViewBag.StatusFilter = parsedStatus;

        if (!IsStaffOrManager)
        {
            var customerId = await ResolveCurrentCustomerIdAsync();
            if (!customerId.HasValue)
            {
                return View(new List<RentalContract>());
            }

            var ownContracts = await _rentalContractService.FindAllAsync(parsedStatus, customerId.Value);
            return View(ownContracts);
        }

        var contracts = await _rentalContractService.FindAllAsync(parsedStatus);
        return View(contracts);
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(id);
            if (contract.Status != ContractStatus.ACTIVE)
            {
                TempData["ErrorMessage"] = $"Hợp đồng #{id} đã hoàn tất hoặc không còn ở trạng thái Đang hoạt động.";
                return RedirectToAction("Index");
            }

            var now = DateTime.Now;
            var model = new ReturnVehicleViewModel
            {
                ContractId = contract.Id,
                CustomerName = contract.Customer!.FullName,
                VehicleLicensePlate = contract.Vehicle!.LicensePlate,
                RentalType = contract.RentalType,
                StartTime = contract.StartTime,
                EndTime = contract.EndTime,
                DepositAmount = contract.DepositAmount,
                ActualReturnTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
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
    public async Task<IActionResult> Return(ReturnVehicleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateContractHeaderAsync(model);
            return View(model);
        }

        try
        {
            var result = await _rentalContractService.ProcessReturnAsync(
                model.ContractId,
                model.ActualReturnTime,
                model.DamageFee,
                model.PostReturnVehicleStatus,
                model.DamageReason);

            await PopulateContractHeaderAsync(model);
            model.RentalFee = result.RentalFee;
            model.LateFee = result.LateFee;
            model.DamageFee = result.DamageFee;
            model.DamageReason = result.DamageReason;
            model.ResultingVehicleStatus = result.NewVehicleStatus;
            model.TotalCharge = result.TotalCharge;
            model.DepositAmount = result.DepositAmount;
            model.AmountDue = result.AmountDue;
            model.RefundAmount = result.RefundAmount;

            return View("ReturnResult", model);
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContractHeaderAsync(model);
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

    private async Task PopulateContractHeaderAsync(ReturnVehicleViewModel model)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(model.ContractId);
            model.CustomerName = contract.Customer!.FullName;
            model.VehicleLicensePlate = contract.Vehicle!.LicensePlate;
            model.RentalType = contract.RentalType;
            model.StartTime = contract.StartTime;
            model.EndTime = contract.EndTime;
            model.DepositAmount = contract.DepositAmount;
        }
        catch (NotFoundException)
        {
            // Giu nguyen du lieu hien tai
        }
    }
}
