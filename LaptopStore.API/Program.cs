using LaptopStore.API.MLModels;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// --- 1. CONFIGURARE SWAGGER ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// --------------------------------------------

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();
// -------------------------------------------


try
{
    ModelBuilder.CreateModel();
    Console.WriteLine("Model antrenat cu succes!");
}
catch (Exception ex)
{
    Console.WriteLine($"Eroare la antrenare: {ex.Message}");
}

app.UseAuthorization();

app.MapControllers();

app.Run();