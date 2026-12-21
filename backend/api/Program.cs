using live_quiz.Data;
using live_quiz.Features.Kullanici;
using live_quiz.Features.Oturum;
using live_quiz.Features.OrnekTablo;
using live_quiz.Features.Quiz;
using live_quiz.Features.Soru;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Kisisel ayarlar (ornegin kendi DB sifreniz) icin: appsettings.Local.json (git'e eklenmez)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// React gelistirme sunucusunun (Vite) API'ye erisebilmesi icin
var izinliKaynaklar = builder.Configuration.GetSection("Cors:Kaynaklar").Get<string[]>()
                      ?? ["http://localhost:5173"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    if (builder.Environment.IsDevelopment())
        p.SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowAnyMethod();
    else
        p.WithOrigins(izinliKaynaklar).AllowAnyHeader().AllowAnyMethod();
}));

// ---- Feature kayitlari: her feature icin BIR satir ekleyin ----
builder.Services.AddKullaniciFeature();
builder.Services.AddOturumFeature();
builder.Services.AddOrnekTabloFeature();
builder.Services.AddQuizFeature();
builder.Services.AddSoruFeature();
builder.Services.AddOyunFeature();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();
app.MapControllers();

app.Run();

// Test projesinin WebApplicationFactory kullanabilmesi icin
public partial class Program;
