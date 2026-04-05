var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Add services to the container here, e.g. builder.Services.AddControllers(), builder.Services.AddDbContext(), etc.


//app.MapGet("/", () => "Hello World!");
// Configure HTTP request pipeline here, e.g. app.UseAuthentication(), app.UseAuthorization(), etc.

app.Run();
