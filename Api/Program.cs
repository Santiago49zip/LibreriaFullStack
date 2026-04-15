using Core.Domains.Authors;
using Core.Domains.Loans;
using Infrastructure;
using Microsoft.OpenApi;
using Core.Domains.Books;
using Application.Abstractions.Books;
using Application.Abstractions.Loans;
using Application.Abstractions.Reports;
using Infrastructure.Repositories.Books;
using Infrastructure.Repositories.Loans;
using Infrastructure.Repositories.Reports;
using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Biblioteca API",
        Version = "v1"
    });
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<CreateAuthorDomain>();
builder.Services.AddScoped<AuthorListDomain>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<BookDomain>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<LoanDomain>();

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<IReportsRepository, ReportsRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();