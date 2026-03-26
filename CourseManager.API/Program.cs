using CouseManager.Application.Repositories;
using CouseManager.Application.UseCases.Courses;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddSingleton<ICourseRepository, FakeCourseRepository>();
builder.Services.AddScoped<IRegisterCourseUseCase, RegisterCourseUseCase>();
builder.Services.AddScoped<IUpdateCourseUseCase, UpdateCourseUseCase>();
builder.Services.AddScoped<IGetAllCoursesUseCase, GetAllCoursesUseCase>();
builder.Services.AddScoped<IGetCourseUseCase, GetCourseUseCase>();
builder.Services.AddScoped<IDeleteByCourseIdUseCase, DeleteByCourseIdUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();
