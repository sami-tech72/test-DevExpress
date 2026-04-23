using DevExpress.Application;
using DevExpress.Infrastructure;
using DevExpress.WebApi.Database;
using DevExpress.WebApi.Exporting;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ExportDocumentService>();
builder.Services.AddScoped<EmployeeSchemaInitializer>();

var app = builder.Build();

QuestPDF.Settings.License = LicenseType.Community;

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<EmployeeSchemaInitializer>();
    await initializer.InitializeAsync(CancellationToken.None);
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
