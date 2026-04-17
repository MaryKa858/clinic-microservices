using System;
using System.Windows.Forms;
using ClinicDesktop.Forms;
using ClinicDesktop.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClinicDesktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();

            var configuration = new AppConfiguration();
            services.AddSingleton<IConfiguration>(configuration);

            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.AddDebug();
            });

            services.AddHttpClient<ApiService>();
            services.AddScoped<ApiService>();

            var serviceProvider = services.BuildServiceProvider();
            var apiService = serviceProvider.GetRequiredService<ApiService>();

            // Бесконечный цикл для повторного входа
            while (true)
            {
                using (var loginForm = new LoginForm(apiService))
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        // Пользователь закрыл форму авторизации - выходим из приложения
                        break;
                    }

                    if (loginForm.CurrentUser == null || string.IsNullOrEmpty(loginForm.JwtToken))
                    {
                        continue;
                    }

                    var mainForm = new MainForm(apiService, loginForm.CurrentUser, loginForm.JwtToken);

                    // Подписываемся на событие выхода
                    mainForm.LogoutRequested += (s, e) =>
                    {
                        // При выходе просто закрываем MainForm
                        mainForm.Close();
                    };

                    Application.Run(mainForm);

                    // Если MainForm закрыт из-за выхода - продолжаем цикл (показываем авторизацию)
                    if (mainForm.IsLogoutRequested)
                    {
                        continue;
                    }

                    // Иначе выходим из приложения
                    break;
                }
            }
        }
    }
}