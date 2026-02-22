using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.IO;
using MoteurDeRapprochement.App.Models;


namespace MoteurDeRapprochement.App.Services
{
    public class SettingsLoader
    {
        public ReconciliationSettings Load()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var settings = new ReconciliationSettings();
            configuration
                .GetSection("ParametresDeRapprochement")
                .Bind(settings);

            return settings;
        }
    }
}
