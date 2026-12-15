using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;
namespace AppUtn.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {

            //DESPUES DE INSTALAR PAQUETES
            //DB CONTEXT CLASE QUE CONTENIA A LAS DEMAS TABLAS CREADAS
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("PostgreSQL") ?? 
                throw new InvalidOperationException("Connection string 'PostgreSQL' not found.");

            builder.Services.AddDbContext<AppUtnApiContext>(
                //options => options.UseSqlServer(connectionString) SQLSERVER
                options => options.UseNpgsql(connectionString) //POSTGRESQL
                //options => options.UseMySql(connectionString, new MySqlServerVersion(new Version(13, 0, 2))) //MYSQL

                );

            // Add services to the container.

            builder.Services
                .AddControllers()
                //para manejar y solucionar el problema de generacion de texto json con ciclos infinitos
                .AddNewtonsoftJson(
                    options => options.SerializerSettings.ReferenceLoopHandling =
                                Newtonsoft.Json.ReferenceLoopHandling.Ignore
                                );
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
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
    }
}
