using Contracts;
using Microsoft.EntityFrameworkCore;
using PetFamily.Application;
using PetFamily.Domain;
using PetFamily.infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer(); 

builder.Services.AddOpenApi(); 

builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("VolunteerDb"));
    options.UseLoggerFactory(sp.GetRequiredService<ILoggerFactory>());
});

builder.Services.AddScoped<IVolunteerRepository, VolunteerRepository>(); // Web → Infrastructure только здесь
builder.Services.AddScoped<IVolunteerReadRepository, VolunteerReadRepository>();
builder.Services.AddScoped<VolunteerService>();
 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/swagger/v1/swagger.json");

    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "PetFamily API v1")
    );
}

app.UseExceptionHandler(err => err.Run(async ctx => {
    ctx.Response.StatusCode = 500; await ctx.Response.WriteAsJsonAsync(new
        ErrorResponse("internal.error", "Внутренняя ошибка сервера")); }));

app.MapControllers();

app.Run();