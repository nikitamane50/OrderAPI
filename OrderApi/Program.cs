using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Swashbuckle.AspNetCore.SwaggerUI; // Add this if needed for Swagger UI extensions

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Requires Swashbuckle.AspNetCore package and using Swashbuckle.AspNetCore.SwaggerUI;
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
