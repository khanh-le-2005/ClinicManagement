using ClinicManagement.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ClinicManagement.Core.Interfaces;
using ClinicManagement.Data.Repositories;
using ClinicManagement.Core.Services;

namespace ClinicManagement.UI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Đọc cấu hình từ appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // 2. Đăng ký DI Container
            var services = new ServiceCollection();
            string connStr = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình DefaultConnection!");

            services.AddSingleton<IDbConnectionFactory>(_ => new MySqlConnectionFactory(connStr));
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddSingleton<AppointmentScheduler>();
            services.AddTransient<AppointmentForm>();
            services.AddScoped<IBillingRepository, BillingRepository>();
            services.AddTransient<BillingForm>();
            // Đăng ký Form1 vào DI
            services.AddTransient<Form1>();

            ServiceProvider = services.BuildServiceProvider();

            // 3. Khởi chạy Form1 thông qua DI
            var mainForm = ServiceProvider.GetRequiredService<Form1>();
            Application.Run(mainForm);
        }
    }
}