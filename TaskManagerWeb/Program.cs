using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Добавляем JSON настройки с игнорированием циклических ссылок
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = false;
    });

// Подключаем базу данных в памяти
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TaskDb"));

var app = builder.Build();

// Создаём базу и добавляем тестовые данные
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Categories.Any())
    {
        var cat1 = new Category { Id = 1, Name = "Study" };
        var cat2 = new Category { Id = 2, Name = "Home" };
        db.Categories.AddRange(cat1, cat2);
        db.SaveChanges();

        db.Tasks.Add(new TaskItem { Id = 1, Title = "Do PZ4", CategoryId = 1 });
        db.Tasks.Add(new TaskItem { Id = 2, Title = "Wash dishes", CategoryId = 2 });
        db.SaveChanges();
    }
}

// Endpoints
app.MapGet("/api/tasks", async (AppDbContext db) =>
{
    var tasks = await db.Tasks.Include(t => t.Category).ToListAsync();
    return Results.Ok(tasks);
});

app.MapGet("/api/tasks/{id}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
    if (task == null)
        return Results.NotFound();
    return Results.Ok(task);
});

app.MapGet("/api/config", () =>
{
    return Results.Ok(new { Message = "App is running in Docker!", Port = 80 });
});

app.Run();