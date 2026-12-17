using CleanArchitectureDemo.Application.Interfaces;
using CleanArchitectureDemo.Application.Services;
using CleanArchitectureDemo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Web layer
builder.Services.AddControllersWithViews();

// Application layer
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// Infrastructure layer (DbContext + Repositories)
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");

app.Run();
