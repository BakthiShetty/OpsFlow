using OpsFlow.Infrastructure.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<SqlConnectionFactory>();
var app = builder.Build();
app.MapGet("/api/database-test", async (SqlConnectionFactory factory) =>
{
    await using var connection = factory.CreateConnection();

    await connection.OpenAsync();

    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT DB_NAME()";

    var databaseName = await command.ExecuteScalarAsync();

    return Results.Ok(new
    {
        message = "Connected successfully!",
        database = databaseName
    });
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
