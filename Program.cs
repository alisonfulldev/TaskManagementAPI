using TaskManagerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔥 REGISTRAR SERVICES AQUI (ANTES DO BUILD)
builder.Services.AddSingleton<ITaskService, TaskService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();