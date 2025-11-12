using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MuniLink.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

// Part 3: Service Request Status Manager (singleton for in-memory storage)
builder.Services.AddSingleton<ServiceRequestManager>();


builder.Services.AddDistributedMemoryCache();

// Register EventService as a singleton so seeded events and in-memory state persist across requests
builder.Services.AddSingleton<EventService>();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; 
});

var app = builder.Build();

// Error handling / dev pages
if (app.Environment.IsDevelopment())
{
    // show detailed exception page while developing
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirect HTTP -> HTTPS
app.UseHttpsRedirection();

// Serve static files from wwwroot
app.UseStaticFiles();

app.UseRouting();

// Session middleware (after routing, before endpoints)
app.UseSession();

// Authorization (if you add auth later)
app.UseAuthorization();

// Default MVC route
app.MapDefaultControllerRoute();

app.Run();
