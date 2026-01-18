//Detta är service containern. Det är här vi arbetar med DI.

using DemoASPWebApi_DI.Data;
using DemoASPWebApi_DI.Data.Interfaces;
using DemoASPWebApi_DI.Data.Repos;
using Microsoft.EntityFrameworkCore;


//Detta är service containern.Dey är här vi arvetar med DI
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
//Repot sätts upp som en service med DI.
builder.Services.AddScoped<IUserRepo, UserRepo>();

var connString = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=UserDB;Integrated Security=SSPI;TrustServerCertificate=True;";

//Här sätts EF upp med DI
builder.Services.AddDbContext<UserContext>(options =>
    options.UseSqlServer(connString)
);








//Detta är request pipeline. Det är här vi lägger på middleware som styr hur requesten skall hanteras.
var app = builder.Build();

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
