using Microsoft.Extensions.FileProviders;
using PayrollApi.Data;
using PayrollApi.Repositories;
using PayrollApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IPayrollRepository, PayrollRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IPayrollService, PayrollService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// UI Layer — HTML / CSS / JavaScript (assessment architecture)
var uiLayerPath = Path.Combine(builder.Environment.ContentRootPath, "UILayer");
if (!Directory.Exists(uiLayerPath))
{
    throw new DirectoryNotFoundException(
        $"UI Layer folder not found: {uiLayerPath}. Ensure PayrollApi/UILayer exists.");
}

var uiFileProvider = new PhysicalFileProvider(uiLayerPath);

app.UseCors();
app.UseHttpsRedirection();

app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = uiFileProvider,
    DefaultFileNames = ["index.html"]
});
app.UseStaticFiles(new StaticFileOptions { FileProvider = uiFileProvider });

app.MapControllers();

// UI Layer — serve index.html for browser routes (Swagger stays at /swagger)
app.MapFallbackToFile("index.html", new StaticFileOptions { FileProvider = uiFileProvider });

app.Run();
