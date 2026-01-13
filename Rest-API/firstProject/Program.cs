using Microsoft.EntityFrameworkCore;
using firstProject.Models;
using firstProject.Data;
using Microsoft.EntityFrameworkCore.InMemory;
using MediatR;
 
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(configuration =>
{
    configuration.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("TodoDB"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
