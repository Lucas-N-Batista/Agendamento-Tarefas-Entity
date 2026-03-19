using AgendaTarefas.Api.Filters;
using AgendaTarefas.Api.Middleware;
using AgendaTarefas.Application;
using AgendaTarefas.Infrastructure;
using AgendaTarefas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ─── Serviços ──────────────────────────────────────────────────────────────────
builder.Services.AdicionarInfraestrutura(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=agenda_tarefas.db");

builder.Services.AdicionarAplicacao();

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ValidacaoFluentFilter>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Desativar validação automática de ModelState para que FluentValidation assuma o controle
        options.SuppressModelStateInvalidFilter = true;
    });
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Agenda de Tarefas API",
        Version = "v1",
        Description = "API RESTful para gerenciamento de tarefas com Entity Framework Core e TDD."
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// ─── Pipeline ─────────────────────────────────────────────────────────────────
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AgendaDbContext>();
    if (!app.Environment.IsEnvironment("Testing"))
        db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Agenda de Tarefas v1"));
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Necessário para os testes de integração
public partial class Program { }
