using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalMoto.Services;
using RentalMoto.ViewModels;

namespace RentalMoto.Controllers;

/// <summary>
/// Tim kiem va tao nhanh khach hang ngay trong luong dat thue xe (chi danh cho STAFF/MANAGER).
/// </summary>
[Authorize(Roles = "MANAGER,STAFF")]
public class CustomersController : Controller
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q)
    {
        var customers = await _customerService.SearchAsync(q, limit: 10);
        var result = customers.Select(c => new
        {
            id = c.Id,
            fullName = c.FullName,
            idCardNo = c.IdCardNo,
            phone = c.Phone,
            address = c.Address,
        });

        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreate([FromForm] CreateCustomerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(kv => kv.Value?.Errors.Count > 0)
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new { message = "Dữ liệu khách hàng chưa hợp lệ", errors });
        }

        try
        {
            var customer = await _customerService.CreateAsync(
                model.FullName,
                model.IdCardNo,
                model.Phone,
                model.Address);

            return Ok(new
            {
                id = customer.Id,
                fullName = customer.FullName,
                idCardNo = customer.IdCardNo,
                phone = customer.Phone,
                address = customer.Address,
            });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidStateException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
