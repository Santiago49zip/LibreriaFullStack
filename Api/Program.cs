using Core.Domains.Authors;
using Infrastructure;
using Microsoft.OpenApi;
using Core.Domains.Books;
using Application.Abstractions.Books;
using Infrastructure.Repositories.Books;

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

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();