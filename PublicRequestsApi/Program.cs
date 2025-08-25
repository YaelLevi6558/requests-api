using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PublicRequestsApi.Interfaces;
using PublicRequestsApi.Models;
using PublicRequestsApi.Repository;
using PublicRequestsApi.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------- DbContext --------------------
builder.Services.AddDbContext<RequestsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"))
);

// -------------------- Dependency Injection --------------------
// Repositories
//builder.Services.AddScoped<IRequestsRepository, RequestsRepository>();

// Services
//builder.Services.AddScoped<IRequestsService, RequestsService>();
builder.Services.AddScoped<IRequestsRepository, RequestsRepository>();
builder.Services.AddScoped<IRequestsService, RequestsService>();

// -------------------- Controllers & JSON --------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // אם יש reference cycles
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// -------------------- Swagger --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "PublicRequestsApi",
        Description = "API לניהול פניות הציבור",
        Contact = new OpenApiContact
        {
            Name = "Yael Levi",
            Email = "yael0583276558@gmail.com"
        }
    });
});

// -------------------- CORS --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// -------------------- Build App --------------------
var app = builder.Build();

// -------------------- Middleware --------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PublicRequestsApi V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowAngularApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
