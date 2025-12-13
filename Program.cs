using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 加入資料庫連線 (請確認 using DreamSavingWeb.Models; 有加在最上面)
// 這裡直接寫上你的連線字串，方便開發
builder.Services.AddDbContext<DreamSavingWeb.Models.DreamSavingDbContext>(options =>
    options.UseSqlServer("Server=LAPTOP-G7143HD9\\SQLEXPRESS01;Database=DreamSavingDB;Trusted_Connection=True;TrustServerCertificate=True;"));
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();

app.MapRazorPages();

app.Run();
