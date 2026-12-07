using Microsoft.EntityFrameworkCore;
using MVCSession2.Contexts;
using MVCSession2.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVCSession2.DataSeeding
{
    public class GymDataSeeding
    {
        #region Note about Seeding Data
        /*
         Seeding Data :
        1]Has Data
        2]Using DbContext
        3]useSeeding or UseAsyncSeeding - EFCore 9+
        4]Json File Seeding

        C# => Json [Serialization]
        Json => C# [Deserialization] 
         */
        #endregion

        //ILogger is used to record information, warnings, and errors during the Data Seeding process.
        public static async Task SeedAsync(GymDbContext GymDbContext, string SeedFilePath, ILogger Logger, CancellationToken ct = default)
        {
            try 
            {
                //Check if there is any data in the database
                if (!await GymDbContext.Plans.AnyAsync(ct))
                {
                    //Load data from JSON file
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json", SeedFilePath);
                    GymDbContext.Plans.AddRange(plans);
                    Logger.LogInformation("Plans data seeded successfully.");
                }

                if(GymDbContext.ChangeTracker.HasChanges())
                    await GymDbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex)
            {
                Logger.LogError(ex,"An error occurred while seeding the database.");
                throw;
            
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string FileName, string FolderPath)
        {
            //Combine Path
            // var filePath = $"{FolderPath}/{FileName}";  <-- or --> var filePath = FolderPath + "\\" + FileName;
            // var filePath = Path.Join(FolderPath, FileName);
            var filePath = Path.Combine(FolderPath, FileName);


            //Check if file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }

            //Read the entire json file as a string
            var jsonData = File.ReadAllText(filePath);


            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Ignore case when matching property names

            };
            options.Converters.Add(new JsonStringEnumConverter());


            return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? new List<T>();
        }


    }
}
