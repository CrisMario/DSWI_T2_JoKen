using DSWI_T2_JoKen.Data;
using Microsoft.EntityFrameworkCore;
// using DSWI_T2_JoKen.Repositories;
// using DSWI_T2_JoKen.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a la base de datos (cadena en appsettings.json)
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"))
    );

// Inyección de dependencias (Pregunta 01): interfaz -> clase
// Se descomentan cuando se creen las interfaces y clases
// builder.Services.AddScoped<IStudentRepository, StudentRepository>();
// builder.Services.AddScoped<IStudentService, StudentService>();

// AutoMapper (busca los Profile de este proyecto, ej. Mappings/AutoMapperProfile)
builder.Services.AddAutoMapper(config => { },
    typeof(Program).Assembly);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "ReglaCORS", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ReglaCORS");
app.UseAuthorization();
app.MapControllers();

app.Run();
