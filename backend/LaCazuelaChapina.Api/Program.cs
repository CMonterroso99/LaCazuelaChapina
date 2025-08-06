using Microsoft.AspNetCore.HttpsPolicy; // ¡Añade este using!

var builder = WebApplication.CreateBuilder(args);

// Configura el puerto HTTPS para redirección
builder.Services.Configure<HttpsRedirectionOptions>(options =>
{
    options.HttpsPort = 5076; // Asegúrate que coincida con tu puerto HTTPS
});

// Resto de la configuración
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection(); // Ahora funcionará sin errores
app.UseAuthorization();
app.MapControllers();

app.Run();