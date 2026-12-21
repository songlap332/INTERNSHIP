using Week5.EmployeeApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<EmployeeStore>();

var app = builder.Build();
app.MapControllers();
app.Run();
