using auto.ecom.api.Model;
using auto.ecom.api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();

builder.Services.AddDbContext<AutoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("conStr")));

builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
// Apply existing migrations and create/update the database.
using (var scope=app.Services.CreateScope())
{
    var db=scope.ServiceProvider.GetRequiredService<AutoDbContext>();
    db.Database.Migrate();
}
app.Run();
