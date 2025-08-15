using Dapper;
using KYCWebApi.DataAccess.Data.DistrictData;
using KYCWebApi.DataAccess.Data.KYCData;
using KYCWebApi.DataAccess.Data.MunicipalityData;
using KYCWebApi.DataAccess.Data.ProvinceData;
using KYCWebApi.DataAccess.Data.ToleData;
using KYCWebApi.DataAccess.Data.WardData;
using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.DateOnlyJson;

var builder = WebApplication.CreateBuilder(args);

SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
    });
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDataBaseAccess ,DataBaseAccess>();
builder.Services.AddScoped<IKYCData,KYCData>();
builder.Services.AddScoped<IProvinceData, ProvinceData>();
builder.Services.AddScoped<IDistrictData, DistrictData>();
builder.Services.AddScoped<IMunicipalityData, MunicipalityData>();
builder.Services.AddScoped<IWardData,WardData>();
builder.Services.AddScoped<IToleData, ToleData>();

var app = builder.Build();
// Enable Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Enable Swagger JSON
    app.UseSwaggerUI(); // Enable Swagger UI
}


// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


