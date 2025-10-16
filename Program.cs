using System;
using System.Data;
using System.IO;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;
using HelloWorld.Models;
using HelloWorld.Data;

namespace HelloWorld
{
    Console.WriteLine("Current directory: " + Directory.GetCurrentDirectory());

    internal class Program
    {
       

        static void Main(string[] args)
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

           DataContextDapper dapper = new DataContextDapper(config);

           
            // Load configuration from appsettings.json
            
            string connectionString = config.GetConnectionString("DefaultConnection");

            Console.WriteLine("Database connection string loaded.");

            // Create a Computer object
           // Computer myComputer = new Computer()
            {
            //    Motherboard = "Z690",
              //  HasWifi = true,
           //     HasLTE = false,
            //    ReleaseDate = DateTime.Now,
               // Price = 943.87m,
              //  VideoCard = "RTX 2060"
            };

            // SQL command
           // string sql = @"INSERT INTO TutorialAppSchema.Computer
             //              (Motherboard, HasWifi, HasLTE, ReleaseDate, Price, VideoCard)
                //           VALUES (@Motherboard, @HasWifi, @HasLTE, @ReleaseDate, @Price, @VideoCard)";

           // try
            {
                // Connect to SQL Server and execute insert
              //  using (IDbConnection db = new SqlConnection(connectionString))
              //  {
                //    db.Execute(sql, myComputer);
             //       Console.WriteLine("Data inserted successfully into database!");
                }
            //}
            //catch (Exception ex)
          //  {
                //    Console.WriteLine($"Error: {ex.Message}");
          //  }

            // Write SQL to log file for reference
            // File.WriteAllText("log.txt","\n"+ sql "\n");
            // using StreamWriter openFile = new("log.txt", append: true);
            // openFile.WriteLine("\n"+ sql "\n");
            //openFile.Close();
            string computersJson = File.ReadAllText("Computers.json");
            Console.WriteLine("computersJson");
        }
    }
}
