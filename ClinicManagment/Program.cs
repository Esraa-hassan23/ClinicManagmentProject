
using System.Reflection;
using ClinicManagment.Context;
using ClinicManagment.Exceptions;
using ClinicManagment.Profiles;
using ClinicManagment.Repositories.Classes;
using ClinicManagment.Repositories.Interfaces;
using ClinicManagment.Services.Classes;
using ClinicManagment.Services.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();


            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();

            builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            
            var app = builder.Build();


           await app.MigrateAndSeedAsync();

            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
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
