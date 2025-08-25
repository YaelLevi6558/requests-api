using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PublicRequestsApi.Interfaces;
using PublicRequestsApi.Models;
using PublicRequestsApi.Repository;
using PublicRequestsApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RequestsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"))
);


builder.Services.AddScoped<IRequestsRepository, RequestsRepository>();
builder.Services.AddScoped<IRequestsService, RequestsService>();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
      
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });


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



var app = builder.Build();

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
