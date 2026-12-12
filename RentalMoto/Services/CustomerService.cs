using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Models;

namespace RentalMoto.Services;

/// <summary>
/// Tra cuu va tao nhanh khach hang phuc vu luong dat thue xe.
/// </summary>
public class CustomerService
{
    private static readonly Regex IdCardRegex = new(@"^([0-9]{9}|[0-9]{12})$", RegexOptions.Compiled);

    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Customer>> SearchAsync(string? keyword, int limit = 10)
    {
        var query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string term = keyword.Trim();
            query = query.Where(c =>
                c.FullName.Contains(term) ||
                (c.Phone != null && c.Phone.Contains(term)) ||
                c.IdCardNo.Contains(term));
        }

        return await query
            .OrderByDescending(c => c.Id)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Customer?> FindByFullNameAsync(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return null;
        }

        string clean = fullName.Trim();
        return await _context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.FullName == clean);
    }

    public async Task<Customer> CreateAsync(string fullName, string idCardNo, string? phone, string? address)
    {
        string cleanName = fullName.Trim();
        string cleanIdCard = idCardNo.Trim();
        string? cleanPhone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        string? cleanAddress = string.IsNullOrWhiteSpace(address) ? null : address.Trim();

        if (string.IsNullOrEmpty(cleanName))
        {
            throw new InvalidStateException("Họ tên khách hàng không được để trống");
        }

        if (string.IsNullOrEmpty(cleanIdCard))
        {
            throw new InvalidStateException("Số Căn cước công dân không được để trống");
        }

        if (!IdCardRegex.IsMatch(cleanIdCard))
        {
            throw new InvalidStateException("Số CCCD/CMND chỉ gồm chữ số và phải dài đúng 9 hoặc 12 số");
        }

        if (cleanAddress is { Length: > 250 })
        {
            throw new InvalidStateException("Địa chỉ không được vượt quá 250 ký tự");
        }

        bool existsIdCard = await _context.Customers.AnyAsync(c => c.IdCardNo == cleanIdCard);
        if (existsIdCard)
        {
            throw new ConflictException($"Số CCCD {cleanIdCard} đã tồn tại trong hệ thống. Vui lòng tìm kiếm và chọn khách hàng này.");
        }

        var customer = new Customer
        {
            FullName = cleanName,
            IdCardNo = cleanIdCard,
            Phone = cleanPhone,
            Address = cleanAddress,
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return customer;
    }
}
