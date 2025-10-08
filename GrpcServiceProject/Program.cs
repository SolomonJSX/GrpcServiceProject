using GrpcServiceProject.Services;
using GrpcServiceProject.Shared.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite("Data Source=students.db");
});

// Добавляем CORS с политикой, разрешающей все gRPC-заголовки
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowGrpcWebClient", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            // gRPC-Web использует нестандартные заголовки
            .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding");
    });
});

var app = builder.Build();

app.UseRouting();

// Обязательно до MapGrpcService
app.UseCors("AllowGrpcWebClient");
app.UseGrpcWeb();

// Подключаем gRPC сервис и включаем gRPC-Web
app.MapGrpcService<StudentService>()
   .EnableGrpcWeb()
   .RequireCors("AllowGrpcWebClient");

app.MapGet("/", () => "✅ gRPC server with gRPC-Web and CORS enabled!");

app.Run();
