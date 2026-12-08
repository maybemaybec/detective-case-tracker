using Cases.Web.Data;
using Cases.Web.Models;
using Cases.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddDbContext<AppDb>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Db")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped(typeof(IRepo<>), typeof(Repo<>));
builder.Services.AddScoped<ICaseService, CaseService>();
builder.Services.AddScoped<IDetectiveService, DetectiveService>();
builder.Services.AddScoped(typeof(ICaseItemService<>), typeof(CaseItemService<>));
builder.Services.AddScoped<ICaseItemService<Suspect>, SuspectService>();
builder.Services.AddScoped<ICaseItemService<Evidence>, EvidenceService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.EnsureCreated();
    Seed.Fill(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRequestLocalization("uk-UA");
app.UseStaticFiles();
app.UseRouting();
app.Map("/Error", () => Results.Text("Сталася помилка"));
app.MapControllerRoute("default", "{controller=Cases}/{action=Index}/{id?}");

app.Run();
