using exam_system;
using exam_system.Domain.Entities.Identity;
using exam_system.Persistence.Context;
using exam_system.Common.Middleware;
using exam_system.Persistence.DataAccess.Abstraction;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Extensions;
using FluentValidation;
using MediatR;
using System.Reflection;


using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddAuth(builder.Configuration);
builder.Services.AddAutomaticSubmission(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;

    var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    await AppDbContextSeed.SeedRolesAsync(roleManager);

    var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
    var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
    var config = sp.GetRequiredService<IConfiguration>();
    await AppDbContextSeed.SeedAdminAsync(unitOfWork, userManager, config);
}

app.UseForwardedHeaders();   
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAutomaticSubmissionRecovery();
app.MapControllers();

app.Run();