var builder = WebApplication.CreateBuilder(args);   // ①

// Add services to the container.

builder.Services.AddControllers();                  // ②
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();                      // ③

var app = builder.Build();                          // ④

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())                // ⑤
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();                          // ⑥

app.UseAuthorization();                             // ⑦

app.MapControllers();                               // ⑧

app.Run();                                          // ⑨