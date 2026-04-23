using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BackendASP.Data;
using BackendASP.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataBaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConStr"));
});
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyOrigin", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("Content-Range");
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

app.UseAuthorization();

app.UseRouting();

// Apply CORS policy
app.UseCors("AllowAnyOrigin");

// Middleware to add Content-Range header to responses
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {


        if (!context.Response.Headers.ContainsKey("Content-Range"))
        {
            var dbContext = context.RequestServices.GetRequiredService<DataBaseContext>();
            var totalCount = dbContext.Products.Count();

            var page = 1;
            var perPage = 10;
            var startIndex = (page - 1) * perPage;
            var endIndex = Math.Min(startIndex + perPage - 1, totalCount - 1);

            context.Response.Headers.Add("Content-Range", $"{startIndex}-{endIndex}/{totalCount}");
            //context.Response.Headers.Add("Content-Range", "0-9/10"); // Example Content-Range header value
        }
        return Task.CompletedTask;
    });

    await next();
});

app.MapControllers();

app.Run();