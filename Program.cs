var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.UseExceptionHandler("/api/ErrorAPI");
app.MapControllers();
app.Run();
