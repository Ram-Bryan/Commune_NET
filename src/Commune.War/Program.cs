using ApjCore.Utilitaire;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

string oracleConnection = Environment.GetEnvironmentVariable("APJ_ORACLE_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("Oracle")
    ?? string.Empty;
if (string.IsNullOrWhiteSpace(oracleConnection))
{
    throw new InvalidOperationException(
        "Oracle is not configured. Set APJ_ORACLE_CONNECTION_STRING or ConnectionStrings:Oracle.");
}

UtilDB.ConnectionFactory = () => new OracleConnection(oracleConnection);

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
