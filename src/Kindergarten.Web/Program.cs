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

// Bản publish có wwwroot nằm cạnh file exe. Khi đó lấy thư mục chứa exe làm gốc,
// để mở exe từ thư mục nào cũng tìm thấy appsettings.json và wwwroot.
// Chạy bằng dotnet run thì để mặc định, tức thư mục project Web.
var isPublished = Directory.Exists(Path.Combine(AppContext.BaseDirectory, "wwwroot"));
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = isPublished ? AppContext.BaseDirectory : null
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();

// Database SQLite: đường dẫn trong appsettings.json tính từ thư mục project Web.
// Tách hai trường hợp: bản publish để database cạnh file exe (thư mục data/) nên chép sang máy khác vẫn chạy;
// khi phát triển (appsettings.Development.json) thì để ở thư mục data/ ngoài cùng của repo như cũ
var dataFile = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath,
    builder.Configuration["DataFile"] ?? throw new InvalidOperationException("Thiếu cấu hình DataFile trong appsettings.json.")));
builder.Services.AddSingleton<IKindergartenRepository>(_ => new SqliteKindergartenRepository(dataFile));

// Nghiệp vụ. Muốn thêm luật giảm học phí thì chỉ cần đăng ký thêm một IDiscountRule
builder.Services.AddSingleton<HealthMonitor>();
builder.Services.AddSingleton<IDiscountRule, SiblingDiscountRule>();
builder.Services.AddSingleton<IDiscountRule, PolicyDiscountRule>();
builder.Services.AddSingleton<TuitionFeeCalculator>();

// Các service cho giao diện
builder.Services.AddSingleton<ChildService>();
builder.Services.AddSingleton<EnrollmentService>();
builder.Services.AddSingleton<AttendanceService>();
builder.Services.AddSingleton<HealthService>();
builder.Services.AddSingleton<MenuService>();
builder.Services.AddSingleton<TuitionService>();
builder.Services.AddSingleton<DashboardService>();

// Vai trò đang chọn, mỗi phiên người dùng một vai trò riêng
builder.Services.AddScoped<RoleState>();

var app = builder.Build();

// Mở kho dữ liệu ngay khi chạy, để file lỗi thì biết luôn
try
{
    Directory.CreateDirectory(Path.GetDirectoryName(dataFile)!);
    app.Services.GetRequiredService<IKindergartenRepository>();
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Không mở được database tại {DataFile}. Kiểm tra quyền ghi thư mục hoặc file có bị hỏng không.", dataFile);
    await app.DisposeAsync(); // để log kịp ghi ra trước khi thoát
    return 1;
}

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
return 0;
