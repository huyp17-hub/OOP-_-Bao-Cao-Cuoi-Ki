/*************************************************
Mã sinh viên: 202418915
Họ tên:       Phạm Quốc Huy
*************************************************/

using Kindergarten.Application.Abstractions;
using Kindergarten.Application.Services;
using Kindergarten.Domain.Entities;
using Kindergarten.Domain.Tuition;
using Kindergarten.Infrastructure.Persistence;
using Kindergarten.Web.Components;
using Kindergarten.Web.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();

// Database SQLite: đường dẫn trong appsettings.json tính từ thư mục project Web
var dataFile = Path.Combine(builder.Environment.ContentRootPath,
    builder.Configuration["DataFile"] ?? throw new InvalidOperationException("Thiếu cấu hình DataFile trong appsettings.json."));
builder.Services.AddSingleton<IKindergartenRepository>(_ => new SqliteKindergartenRepository(dataFile));

// Nghiệp vụ. Muốn thêm luật giảm học phí thì chỉ cần đăng ký thêm một IDiscountRule
builder.Services.AddSingleton<HealthMonitor>();
builder.Services.AddSingleton<IDiscountRule, SiblingDiscountRule>();
builder.Services.AddSingleton<IDiscountRule, PolicyDiscountRule>();
builder.Services.AddSingleton<TuitionFeeCalculator>();

// Các service cho giao diện
builder.Services.AddSingleton<ChildService>();
builder.Services.AddSingleton<EnrollmentService>();
builder.Services.AddSingleton<HealthService>();
builder.Services.AddSingleton<MenuService>();
builder.Services.AddSingleton<TuitionService>();
builder.Services.AddSingleton<DashboardService>();

// Vai trò đang chọn, mỗi phiên người dùng một vai trò riêng
builder.Services.AddScoped<RoleState>();

var app = builder.Build();

// Mở kho dữ liệu ngay khi chạy, để file lỗi thì biết luôn
app.Services.GetRequiredService<IKindergartenRepository>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
