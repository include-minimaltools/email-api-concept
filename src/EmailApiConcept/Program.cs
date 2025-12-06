using Application;
using Application.Common.Configurations;
using Application.Common.Interfaces;
using EmailApiConcept.Utils;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.Configure<RazorViewEngineOptions>(options =>
{
    options.ViewLocationExpanders.Add(new EmailTemplatesLocationExpander());
});



builder.Services.AddMvc().AddRazorRuntimeCompilation();

builder.Services.AddScoped<IRazorEmailRenderer, RazorEmailRenderer>();
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.Configure<EmailProperties>(
    builder.Configuration.GetSection("EmailProperties")
);

builder.Services.AddApplicationServices();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


public partial class Program { }