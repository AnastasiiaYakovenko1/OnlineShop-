using Reviews.Application;using Reviews.Infrastructure;using Reviews.Infrastructure.Seeding;using Reviews.WebApi.Errors;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();builder.Services.AddProblemDetails();builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddApplication(builder.Configuration);builder.Services.AddInfrastructure(builder.Configuration);
var app=builder.Build();app.UseExceptionHandler();if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection();app.MapControllers();
using(var scope=app.Services.CreateScope()){foreach(var seeder in scope.ServiceProvider.GetServices<IDataSeeder>()) await seeder.SeedAsync();}
app.Run();
