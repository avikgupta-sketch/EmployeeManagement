using EM.Contracts;
using EM.ServiceLogic;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddTransient<IEmployeeService, EmployeeService>();
builder.Services.AddTransient<IDatabaseLogic, DatabaseLogic>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
