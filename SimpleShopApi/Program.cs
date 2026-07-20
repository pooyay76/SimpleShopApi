using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Contracts;
using SimpleShopApi.Data;
using SimpleShopApi.Data.Repositories;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using System.Reflection;

namespace SimpleShopApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions()
            {
                Args = args,
                ContentRootPath = Directory.GetCurrentDirectory(),
                WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "medias")
            });

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddAuthentication(x=>x.DefaultScheme = )
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
            builder.Services.AddMediatR(x=>x.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            builder.Services.AddDbContext<ShopContext>(x => 
            x.UseNpgsql(builder.Configuration.GetConnectionString("Postgresql"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
