using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoApi.Configuration;
using TodoApi.Data;
using TodoApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TodoDb>(opt => opt.UseInMemoryDatabase("TodoList"));
builder.Services.AddIdentityCore<IdentityUser>().AddEntityFrameworkStores<TodoDb>().AddApiEndpoints();

builder.Services.AddMySecurity(builder.Configuration);
builder.Services.AddMyOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints(builder.Configuration);
app.MapTodoEndpoints();

app.Run();