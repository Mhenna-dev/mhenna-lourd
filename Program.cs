using Microsoft.Extensions.Configuration;
using CarFleetManager;
using CarFleetManager.Data;
using CarFleetManager.Views;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

AppState.Database = new Database(config);

ApplicationConfiguration.Initialize();
Application.Run(new LoginForm());
