using Dashboard.Application;
using Dashboard.Application.Commands.Agreement;
using Dashboard.Application.Dtos;
using Dashboard.Application.Dtos.Agreement;
using Dashboard.Infrastructure;
using Dashboard.Infrastructure.Data;
using Dashboard.Presentation;
using Dashboard.WebApi.Extensions;
using Dashboard.WebApi.Filters;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddApplication().AddInfrastructure().AddPresentation();

// Add validation filters
builder.Services.AddScoped<ValidationEndpointFilter>();
builder.Services.AddScoped<GlobalValidationFilter>(); 
var app = builder.Build();

// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors(builder =>
    builder.WithOrigins("http://localhost:4200")
           .AllowAnyMethod()
           .AllowAnyHeader());

app.Run();
