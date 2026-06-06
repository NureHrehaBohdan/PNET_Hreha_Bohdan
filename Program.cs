using BookLibrary;
using BookLibrary.Components;
using BookLibrary.Model.BookCopies.Service;
using BookLibrary.Model.Books.Service;
using BookLibrary.Model.CopyStatuses.Service;
using BookLibrary.Model.Issuances.Service;
using BookLibrary.Model.Readers.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 

// Books
builder.Services.AddScoped<IBookService, BookService>();

// Book Copies
builder.Services.AddScoped<IBookCopyService, BookCopyService>();

// Issuances
builder.Services.AddScoped<IBookIssuanceService, IssuanceService>();

// Readers
builder.Services.AddScoped<IReaderService, ReaderService>();

// Copy Statuses
builder.Services.AddScoped<ICopyStatusService, CopyStatusService>();

// Database
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); 

app.Run();