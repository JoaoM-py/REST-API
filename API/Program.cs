using ServiceReference;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<ClientRepository>();

builder.Services.AddScoped<CalculatorService>();
builder.Services.AddScoped<CalculatorSoapClient>(sp =>
{
    return new CalculatorSoapClient(
        CalculatorSoapClient.EndpointConfiguration.CalculatorSoap);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
// app.UseAuthorization();
app.MapControllers();

app.Run();
