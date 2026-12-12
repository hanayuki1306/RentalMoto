using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalMoto.Models;
using RentalMoto.Services;
using RentalMoto.ViewModels;

namespace RentalMoto.Controllers;

/// <summary>
/// MODULE-03: Tra xe, tinh phi phat sinh & xac nhan thanh toan (UC-05).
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

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(id);

            if (!IsStaffOrManager)
            {
                var currentCustomerId = await ResolveCurrentCustomerIdAsync();
                if (!currentCustomerId.HasValue || contract.CustomerId != currentCustomerId.Value)
                {
                    return Forbid();
                }
            }

            var payments = await _rentalContractService.GetPaymentsByContractIdAsync(contract.Id);

            decimal serviceRentalFee;
            decimal serviceLateFee;
            bool isServiceActual = contract.ActualReturnTime.HasValue;

            if (isServiceActual)
            {
                var actual = RentalContractService.CalculateActualFees(contract, contract.ActualReturnTime!.Value);
                serviceRentalFee = actual.rentalFee;
                serviceLateFee = actual.lateFee;
            }
            else
            {
                var estimate = RentalContractService.CalculateEstimate(
                    contract.Vehicle!,
                    contract.RentalType,
                    contract.StartTime,
                    contract.EndTime);
                serviceRentalFee = estimate.baseFee;
                serviceLateFee = estimate.overtimeFee;
            }

            decimal serviceCollected = payments
                .Where(p => p.PaymentType == PaymentType.DEPOSIT || p.PaymentType == PaymentType.FINAL)
                .Sum(p => p.Amount);

            decimal serviceRefunded = payments
                .Where(p => p.PaymentType == PaymentType.REFUND)
                .Sum(p => p.Amount);

            decimal damageCollected = payments
                .Where(p => p.PaymentType == PaymentType.DAMAGE)
                .Sum(p => p.Amount);

            var model = new ContractDetailsViewModel
            {
                Contract = contract,
                Payments = payments,
                DepositAmount = contract.DepositAmount,
                ServiceRentalFee = serviceRentalFee,
                ServiceLateFee = serviceLateFee,
                IsServiceActual = isServiceActual,
                ServiceCollected = serviceCollected,
                ServiceRefunded = serviceRefunded,
                DamageFee = contract.DamageFee ?? 0m,
                DamageCollected = damageCollected,
                TotalPaymentsCollected = serviceCollected + damageCollected,
                TotalPaymentsRefunded = serviceRefunded,
            };

            return View(model);
        }
        catch (NotFoundException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Index");
        }
    }

    // ---------------------------------------------------------------
    // Buoc 1: Ghi nhan tra xe -> chuyen hop dong sang Cho thanh toan (PENDING_PAYMENT)
    // ---------------------------------------------------------------
    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(id);
            if (contract.Status == ContractStatus.PENDING_PAYMENT)
            {
                return RedirectToAction("ConfirmPayment", new { id = contract.Id });
            }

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
            await _rentalContractService.RecordReturnAsync(
                model.ContractId,
                model.ActualReturnTime,
                model.DamageFee,
                model.PostReturnVehicleStatus,
                model.DamageReason);

            TempData["SuccessMessage"] = $"Đã ghi nhận trả xe cho hợp đồng #{model.ContractId}. Vui lòng xác nhận thanh toán để hoàn tất hợp đồng.";
            return RedirectToAction("ConfirmPayment", new { id = model.ContractId });
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContractHeaderAsync(model);
            return View(model);
        }
    }

    // ---------------------------------------------------------------
    // Buoc 2: Xac nhan da thanh toan -> ghi Payments & chuyen COMPLETED
    // ---------------------------------------------------------------
    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpGet]
    public async Task<IActionResult> ConfirmPayment(int id)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(id);
            if (contract.Status == ContractStatus.COMPLETED)
            {
                TempData["SuccessMessage"] = $"Hợp đồng #{id} đã được xác nhận thanh toán và hoàn tất.";
                return RedirectToAction("Details", new { id });
            }

            if (contract.Status != ContractStatus.PENDING_PAYMENT)
            {
                TempData["ErrorMessage"] = $"Hợp đồng #{id} chưa được ghi nhận trả xe để xác nhận thanh toán.";
                return RedirectToAction("Index");
            }

            var model = new ConfirmPaymentViewModel
            {
                ContractId = contract.Id,
                Contract = contract,
                Settlement = RentalContractService.CalculateSettlement(contract),
                PaymentMethod = "CASH",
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
    public async Task<IActionResult> ConfirmPayment(ConfirmPaymentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateConfirmPaymentModelAsync(model);
            return View(model);
        }

        try
        {
            await _rentalContractService.ConfirmPaymentAsync(model.ContractId, model.PaymentMethod);
            TempData["SuccessMessage"] = $"Đã xác nhận thanh toán và hoàn tất hợp đồng #{model.ContractId} thành công.";
            return RedirectToAction("Details", new { id = model.ContractId });
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateConfirmPaymentModelAsync(model);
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

    private async Task PopulateConfirmPaymentModelAsync(ConfirmPaymentViewModel model)
    {
        try
        {
            var contract = await _rentalContractService.GetByIdAsync(model.ContractId);
            model.Contract = contract;
            model.Settlement = RentalContractService.CalculateSettlement(contract);
        }
        catch (NotFoundException)
        {
            // Giu nguyen du lieu hien tai
        }
    }
}
