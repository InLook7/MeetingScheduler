using Scalar.AspNetCore;
using MeetingScheduler.Api.Endpoints;
using MeetingScheduler.Application;
using MeetingScheduler.Infrastructure;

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

app.MapUserEndpoints();
app.MapMeetingEndpoints();

app.Run();
