using CritterWatch.Services.Hosting;
using Wolverine.Http.Transport;

// The CritterWatch console, which shows how Fleet and Dispatch are doing
var builder = WebApplication.CreateBuilder(args);
builder.AddCritterWatch(builder.Configuration.GetConnectionString("CritterWatch")
                        ?? throw new InvalidOperationException("The console needs a PostgreSQL connection string named CritterWatch"));

var app = builder.Build();
app.UseCritterWatch();
app.MapWolverineHttpTransportEndpoints(); // The services report here
app.Run();
