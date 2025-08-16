
using System.Data;
using CRUDExample.Extensions;
using Microsoft.AspNetCore.Mvc;
using YourProject.Presentation.Middleware;


var builder = WebApplication.CreateBuilder(args);

the_wild_oasisDataAccess.DataAccessSetup.Initialize(builder.Configuration);

builder.Services.AddApplicationServices();

var app = builder.Build();



app.UseApplicationMiddleware(app.Environment);

app.MapControllers();

app.Run();