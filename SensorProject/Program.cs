using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using SensorProject.Data;
using SensorProject.Services;
using SensorProject.Repositories;


//namespace SensorApp
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            Mgr.SM.Init();
//            CreateHostBuilder(args).Build().Run();
//        }
//
//        public static IHostBuilder CreateHostBuilder(string[] args) =>
//            Host.CreateDefaultBuilder(args)
//                .ConfigureWebHostDefaults(webBuilder =>
//                {
//                    webBuilder.UseStartup<Startup>();
//                });
//    }
//}


try
{
    var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SensorDbContext>(
    options =>
        options.UseSqlite(
            builder.Configuration.GetConnectionString(
                "DefaultConnection")));

    builder.Services.AddScoped<ISensorRepository, SensorRepository>();

    builder.Services.AddScoped<ISensorService, SensorService>();
    builder.Services.AddScoped<ISensorRepository, SensorRepository>();
    builder.Services.AddScoped<IDeviceService, DeviceService>();

    // Build App
    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<SensorDbContext>();
        db.Database.EnsureCreated();
    }

    // Configure the HTTP request pipeline/Middleware.
    if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
    throw;
}