using Data.Initialization;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories;
using Services;

namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();

            var services = new ServiceCollection();
            var connectionString = "Server=localhost\\SQLEXPRESS01;Database=FootballTransferDb;Trusted_Connection=True;TrustServerCertificate=True;";

            services.AddDbContext<FootballTransferDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddRepositories();
            services.AddApplicationServices();
            services.AddTransient<Form1>();

            using var serviceProvider = services.BuildServiceProvider();
            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }
    }
}
