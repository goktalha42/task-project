using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Repositories;
using ProductApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext selection: prefer InMemory in Development when UseInMemory=true
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemory");
var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
if (useInMemory)
{
    builder.Services.AddDbContext<ProductDbContext>(options =>
        options.UseInMemoryDatabase("ProductDbDev"));
}
else if (!string.IsNullOrWhiteSpace(connStr))
{
    builder.Services.AddDbContext<ProductDbContext>(options =>
        options.UseSqlServer(connStr));
}
else
{
    builder.Services.AddDbContext<ProductDbContext>(options =>
        options.UseInMemoryDatabase("ProductDbFallback"));
}

// DI for layered architecture
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// CORS for Next.js dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Fix backend URL for predictable base address
builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
