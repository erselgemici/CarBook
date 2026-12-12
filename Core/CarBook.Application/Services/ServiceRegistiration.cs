using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Services
{
    public static class ServiceRegistiration
    {
        // Extension method: Program.cs'te builder.Services.AddApplicationService(...) şeklinde çağrılıyor.
        // typeof(ServiceRegistiration).Assembly = Application projesi; MediatR buradaki bütün handler'ları bulur.
        // configuration parametresi şu an kullanılmıyor.
        public static void AddApplicationService(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceRegistiration).Assembly));
        }
    }
}
