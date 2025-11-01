using LoanServiceAPI.Data;
using LoanServiceAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().AddJsonOptions(o => {
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Use SQLite for sample. Swap to SQL Server by changing provider & connection string.
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=loanservice.db";
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(conn));


// Register services
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IBankDisbursementService, BankDisbursementService>();
builder.Services.AddScoped<IEncryptionService, EncryptionService>();


// Basic in-memory idempotency cache (for demo)
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


app.Run();