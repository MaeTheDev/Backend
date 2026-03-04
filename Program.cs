using Microsoft.EntityFrameworkCore;
using backend.data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext> (options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp",police => 
    police.WithOrigins("http://localHost:5173","http://localHost:5174") 
    .AllowAnyHeader()
    .AllowAnyMethod());
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("VueApp");
app.UseAuthorization();
app.MapControllers();


app.Run();
