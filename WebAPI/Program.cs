using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;

var builder = WebApplication.CreateBuilder(args);

// 1. API Kontrolcülerini sisteme ekliyoruz
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. DEPENDENCY INJECTION (BAĞIMLILIK ENJEKSİYONU) KAYITLARI
// Sistem hangi arayüze karşılık hangi somut sınıfı çalıştıracağını buradan öğreniyor.
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();

builder.Services.AddScoped<IKnowledgeBaseService, KnowledgeBaseManager>();
builder.Services.AddScoped<IKnowledgeBaseDal, EfKnowledgeBaseDal>();

builder.Services.AddScoped<IServiceRequestService, ServiceRequestManager>();
builder.Services.AddScoped<IServiceRequestDal, EfServiceRequestDal>();

// 3. CORS POLİTİKASI (Angular arayüzümüzün API ile konuşabilmesi için şart)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        policy => policy.WithOrigins("http://localhost:4200") // Angular'ın varsayılan adresi
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// 4. Geliştirme modunda Swagger test arayüzünü açıyoruz
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS iznini aktif ediyoruz
app.UseCors("AllowOrigin");

app.UseAuthorization();

app.MapControllers();

app.Run();