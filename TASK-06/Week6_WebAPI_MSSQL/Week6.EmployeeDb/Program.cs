using Week6.EmployeeDb.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<EmployeeRepository>();

var app = builder.Build();
app.MapControllers();
app.Run();
