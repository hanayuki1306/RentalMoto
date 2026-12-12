using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public ContractsController(RentalContractService rentalContractService)
    {
        _rentalContractService = rentalContractService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var contracts = await _rentalContractService.FindAllAsync();
        return View(contracts);
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpGet]
    public async Task<IActionResult> Return(int id)
    {
        var contract = await _rentalContractService.GetByIdAsync(id);

        var now = DateTime.Now;
        var model = new ReturnVehicleViewModel
        {
            ContractId = contract.Id,
            CustomerName = contract.Customer!.FullName,
            VehicleLicensePlate = contract.Vehicle!.LicensePlate,
            ActualReturnTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0),
        };
        return View(model);
    }

    [Authorize(Roles = "MANAGER,STAFF")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(ReturnVehicleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var (rentalFee, lateFee, refundAmount) = await _rentalContractService.ProcessReturnAsync(
                model.ContractId, model.ActualReturnTime, model.DamageFee);

            model.RentalFee = rentalFee;
            model.LateFee = lateFee;
            model.RefundAmount = refundAmount;

            return View("ReturnResult", model);
        }
        catch (Exception ex) when (ex is NotFoundException or InvalidStateException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
}
