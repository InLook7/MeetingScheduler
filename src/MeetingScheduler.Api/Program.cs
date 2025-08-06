using Scalar.AspNetCore;
using MeetingScheduler.Api.Endpoints;
using MeetingScheduler.Application;
using MeetingScheduler.Infrastructure;
using MeetingScheduler.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapUserEndpoints();
app.MapMeetingEndpoints();

app.Run();
