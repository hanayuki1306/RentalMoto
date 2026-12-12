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
    private readonly CustomerService _customerService;
    private readonly RentalRequestService _rentalRequestService;

    public VehiclesController(
        VehicleService vehicleService,
        CustomerService customerService,
        RentalRequestService rentalRequestService)
    {
        _vehicleService = vehicleService;
        _customerService = customerService;
        _rentalRequestService = rentalRequestService;
    }

    private bool IsStaffOrManager => User.IsInRole(nameof(Role.STAFF)) || User.IsInRole(nameof(Role.MANAGER));

    [HttpGet]
    public async Task<IActionResult> Index(
        string? status = null,
        string? type = null,
        string? brand = null)
    {
        VehicleStatus? parsedStatus;
        if (status == null)
        {
            parsedStatus = VehicleStatus.AVAILABLE;
        }
        else if (string.IsNullOrWhiteSpace(status) || status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            parsedStatus = null;
        }
        else if (Enum.TryParse<VehicleStatus>(status, ignoreCase: true, out var s))
        {
            parsedStatus = s;
        }
        else
        {
            parsedStatus = VehicleStatus.AVAILABLE;
        }

        ViewBag.StatusFilter = parsedStatus;
        ViewBag.TypeFilter = type;
        ViewBag.BrandFilter = brand;
        ViewBag.PendingVehicleIds = await _vehicleService.GetPendingVehicleIdsAsync();
        var vehicles = await _vehicleService.FindByStatusAsync(parsedStatus, type, brand);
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

        if (vehicle.Status != VehicleStatus.AVAILABLE || await _vehicleService.HasPendingRequestAsync(id))
        {
            TempData["ErrorMessage"] = $"Xe {vehicle.LicensePlate} hiện không khả dụng hoặc đang có yêu cầu đặt thuê chờ xác nhận.";
            return RedirectToAction("Index");
        }

        var now = DateTime.Now;
        var roundedNow = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

        var model = new CreateRentalRequestViewModel
        {
            VehicleId = vehicle.Id,
            VehicleLicensePlate = vehicle.LicensePlate,
            VehicleDisplayName = $"{vehicle.Brand} {vehicle.Model}".Trim(),
            DailyPrice = vehicle.DailyPrice,
            HourlyPrice = vehicle.HourlyPrice ?? Math.Ceiling(vehicle.DailyPrice / 6m),
            RentalType = RentalType.DAILY,
            RequestedStart = roundedNow,
            RequestedEnd = roundedNow.AddDays(1),
        };

        if (!IsStaffOrManager)
        {
            await BindCurrentCustomerAsync(model);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(CreateRentalRequestViewModel model)
    {
        // Tai khoan CUSTOMER chi duoc dat thue cho chinh minh, khong duoc chon CustomerId cua nguoi khac
        if (!IsStaffOrManager)
        {
            ModelState.Remove(nameof(model.CustomerId));
            await BindCurrentCustomerAsync(model);
            if (!model.CustomerId.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy hồ sơ khách hàng gắn với tài khoản của bạn. Vui lòng liên hệ nhân viên cửa hàng.");
                await PopulateVehicleAndCustomerAsync(model);
                return View(model);
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateVehicleAndCustomerAsync(model);
            return View(model);
        }

        try
        {
            await _rentalRequestService.CreateAsync(
                model.CustomerId!.Value,
                model.VehicleId,
                model.RequestedStart,
                model.RequestedEnd,
                model.RentalType);

            TempData["SuccessMessage"] = $"Đã gửi yêu cầu đặt thuê xe {model.VehicleLicensePlate} thành công. Chờ nhân viên xác nhận.";
            return RedirectToAction("Index");
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException or ConflictException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateVehicleAndCustomerAsync(model);
            return View(model);
        }
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteMaintenance(int id, string? returnStatus = null)
    {
        try
        {
            var vehicle = await _vehicleService.CompleteMaintenanceAsync(id);
            TempData["SuccessMessage"] = $"Xe {vehicle.LicensePlate} đã hoàn tất bảo trì và chuyển về trạng thái Sẵn sàng.";
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Index", new { status = returnStatus ?? nameof(VehicleStatus.MAINTENANCE) });
    }

    [Authorize(Roles = "MANAGER")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id, string? returnStatus = null)
    {
        try
        {
            var vehicle = await _vehicleService.ReactivateAsync(id);
            TempData["SuccessMessage"] = $"Xe {vehicle.LicensePlate} đã được mở lại hoạt động (Sẵn sàng).";
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Index", new { status = returnStatus ?? nameof(VehicleStatus.INACTIVE) });
    }

    private async Task BindCurrentCustomerAsync(CreateRentalRequestViewModel model)
    {
        string? fullName = User.FindFirst("FullName")?.Value;
        var customer = fullName != null ? await _customerService.FindByFullNameAsync(fullName) : null;
        if (customer != null)
        {
            model.CustomerId = customer.Id;
            model.SelectedCustomerName = customer.FullName;
            model.SelectedCustomerIdCard = customer.IdCardNo;
            model.SelectedCustomerPhone = customer.Phone;
        }
        else
        {
            model.CustomerId = null;
            model.SelectedCustomerName = null;
            model.SelectedCustomerIdCard = null;
            model.SelectedCustomerPhone = null;
        }
    }

    private async Task PopulateVehicleAndCustomerAsync(CreateRentalRequestViewModel model)
    {
        var vehicle = await _vehicleService.GetByIdAsync(model.VehicleId);
        if (vehicle != null)
        {
            model.VehicleLicensePlate = vehicle.LicensePlate;
            model.VehicleDisplayName = $"{vehicle.Brand} {vehicle.Model}".Trim();
            model.DailyPrice = vehicle.DailyPrice;
            model.HourlyPrice = vehicle.HourlyPrice ?? Math.Ceiling(vehicle.DailyPrice / 6m);
        }

        if (!model.CustomerId.HasValue || model.CustomerId.Value <= 0)
        {
            return;
        }

        var customer = await _customerService.GetByIdAsync(model.CustomerId.Value);
        if (customer != null)
        {
            model.SelectedCustomerName = customer.FullName;
            model.SelectedCustomerIdCard = customer.IdCardNo;
            model.SelectedCustomerPhone = customer.Phone;
        }
    }
}
