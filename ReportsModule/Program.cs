using ReportsModule.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpClient("ExpensesApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5024/api/");
});
builder.Services.AddScoped<ExpensesApiClient>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();