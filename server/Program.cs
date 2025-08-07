using Microsoft.EntityFrameworkCore;
using server.Services;
var builder = WebApplication.CreateBuilder(args);

// הוספת שירותים ל-container.
// --- בלוק הגדרת ה-CORS המתוקן ---
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:3000")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// --------------------------------------------------



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<DrawingService>();
builder.Services.AddScoped<UserService>();



var app = builder.Build();

// הגדרת HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- בלוק השימוש ב-CORS המתוקן ---
app.UseCors(MyAllowSpecificOrigins);
// -------------------------------------

app.UseAuthorization();

app.MapControllers();

app.Run();