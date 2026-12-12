using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Services;

var builder = WebApplication.CreateBuilder(args);

// Thong nhat dinh dang so dung dau phay hang nghin (VD: 500,000 VND) dong bo server & client
var appCulture = new CultureInfo("vi-VN");
appCulture.NumberFormat.NumberGroupSeparator = ",";
appCulture.NumberFormat.NumberDecimalSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = appCulture;
CultureInfo.DefaultThreadCurrentUICulture = appCulture;

// ---- MVC + Thong bao loi Model Binding tieng Viet ----
builder.Services.AddControllersWithViews(options =>
{
    var mp = options.ModelBindingMessageProvider;
    mp.SetValueMustBeANumberAccessor(name => $"{name} phải là một số hợp lệ.");
    mp.SetValueIsInvalidAccessor(val => $"Giá trị '{val}' không hợp lệ.");
    mp.SetAttemptedValueIsInvalidAccessor((val, name) => $"Giá trị '{val}' không hợp lệ cho {name}.");
    mp.SetValueMustNotBeNullAccessor(_ => "Giá trị này không được để trống.");
    mp.SetMissingBindRequiredValueAccessor(name => $"Thiếu giá trị cho {name}.");
    mp.SetMissingKeyOrValueAccessor(() => "Vui lòng nhập giá trị.");
    mp.SetMissingRequestBodyRequiredValueAccessor(() => "Thiếu dữ liệu gửi lên.");
    mp.SetNonPropertyAttemptedValueIsInvalidAccessor(val => $"Giá trị '{val}' không hợp lệ.");
    mp.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Giá trị nhập vào không hợp lệ.");
    mp.SetNonPropertyValueMustBeANumberAccessor(() => "Giá trị phải là một số hợp lệ.");
    mp.SetUnknownValueIsInvalidAccessor(name => $"Giá trị không hợp lệ cho {name}.");
});

// ---- Database (SQL Server + EF Core) ----
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Cac Service nghiep vu (4 module da chon xay dung) ----
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<RentalRequestService>();
builder.Services.AddScoped<RentalContractService>();

// ---- Dang nhap bang Cookie Authentication (thay cho JWT vi day la MVC server-render) ----
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ---- Tu dong ap dung Migrations va sinh du lieu mau khi khoi dong (chi de demo) ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Seed(db, app.Environment.IsDevelopment());
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(appCulture),
    SupportedCultures = new[] { appCulture },
    SupportedUICultures = new[] { appCulture }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehicles}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
