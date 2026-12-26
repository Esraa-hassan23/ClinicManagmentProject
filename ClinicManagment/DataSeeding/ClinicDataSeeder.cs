using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicManagment.Context;
using ClinicManagment.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedData(ClinicDbContext DbContext,string filePath ,ILogger logger ,CancellationToken ct = default!)
        {
            if(!await DbContext.Clinics.AnyAsync(ct))
            {
              var clinics =  LoadDataFromJsonFile<Clinic>(filePath, "clinics.json");
                DbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count()}Clinics Successfully");
            }

            if(!await DbContext.Patients.AnyAsync(ct))
            {
                var patients = LoadDataFromJsonFile<Patient>(filePath, "patients.json");
                DbContext.Patients.AddRange(patients);
                logger.LogInformation($"Seeded {patients.Count()}Patients Successfully");
            }

            if(!await DbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadDataFromJsonFile<Doctor>(filePath, "doctors.json");
                 DbContext.Doctors.AddRange(doctors); 
                logger.LogInformation($"Seeded {doctors.Count()}Doctors Successfully");


            }

            if (DbContext.ChangeTracker.HasChanges())
            {
               await DbContext.SaveChangesAsync();
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string folderName, string fileName)
        {
            var fullPath = Path.Combine(folderName, fileName);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Seed File is not found {fileName}");
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            var cSharpFile = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];

            return cSharpFile;
        }

    }
}
