using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using Veteriner_Kliniği.Dto;
using Veteriner_Kliniği.Mcp;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;
using Veteriner_Kliniği.Veri;
using Veteriner_Kliniği.Yetkilendirme;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Uygulama_Context>(seçenek =>
    seçenek.UseSqlite(builder.Configuration.GetConnectionString("Varsayilan")));

builder.Services.AddIdentity<Kullanıcı, IdentityRole>(seçenek =>
    {
        seçenek.Password.RequiredLength = 3;
        seçenek.Password.RequireDigit = false;
        seçenek.Password.RequireLowercase = false;
        seçenek.Password.RequireUppercase = false;
        seçenek.Password.RequireNonAlphanumeric = false;
        seçenek.Password.RequiredUniqueChars = 1;
        seçenek.User.RequireUniqueEmail = true;
        seçenek.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<Uygulama_Context>()
    .AddErrorDescriber<Türkçe_Kimlik_Hataları>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(seçenek =>
{
    seçenek.LoginPath = "/Hesap/Giriş";
    seçenek.LogoutPath = "/Hesap/Çıkış";
    seçenek.AccessDeniedPath = "/Hesap/Erişim_Engellendi";
    seçenek.ReturnUrlParameter = "dönüş_adresi";
    seçenek.ExpireTimeSpan = TimeSpan.FromDays(7);
    seçenek.SlidingExpiration = true;

    seçenek.Events.OnRedirectToLogin = bağlam =>
    {
        if (api_isteği_mi(bağlam.Request))
        {
            bağlam.Response.StatusCode = 401;
        }
        else
        {
            bağlam.Response.Redirect(bağlam.RedirectUri);
        }

        return Task.CompletedTask;
    };

    seçenek.Events.OnRedirectToAccessDenied = bağlam =>
    {
        if (api_isteği_mi(bağlam.Request))
        {
            bağlam.Response.StatusCode = 403;
        }
        else
        {
            bağlam.Response.Redirect(bağlam.RedirectUri);
        }

        return Task.CompletedTask;
    };
});

builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, Mcp_Anahtar_Doğrulayıcı>(Mcp_Anahtar_Doğrulayıcı.şema, null);

builder.Services.AddAuthorization(seçenek =>
{
    seçenek.AddPolicy("Api", politika => politika
        .AddAuthenticationSchemes(IdentityConstants.ApplicationScheme, Mcp_Anahtar_Doğrulayıcı.şema)
        .RequireAuthenticatedUser());

    seçenek.AddPolicy("Mcp", politika => politika
        .AddAuthenticationSchemes(Mcp_Anahtar_Doğrulayıcı.şema)
        .RequireAuthenticatedUser());
});

builder.Services.AddScoped<Erişim_Servisi>();
builder.Services.AddScoped<Randevu_Servisi>();
builder.Services.AddScoped<Hayvan_Servisi>();
builder.Services.AddScoped<Aşı_Servisi>();
builder.Services.AddScoped<Rapor_Servisi>();
builder.Services.AddScoped<Mcp_Anahtar_Servisi>();
builder.Services.AddScoped<Fotoğraf_Servisi>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews(seçenek =>
    {
        var mesajlar = seçenek.ModelBindingMessageProvider;
        mesajlar.SetValueMustNotBeNullAccessor(değer => "Bu alan boş bırakılamaz.");
        mesajlar.SetAttemptedValueIsInvalidAccessor((değer, alan) => "'" + değer + "' değeri " + alan + " için geçerli değil.");
        mesajlar.SetMissingBindRequiredValueAccessor(alan => alan + " için bir değer girilmelidir.");
        mesajlar.SetMissingKeyOrValueAccessor(() => "Değer girilmelidir.");
        mesajlar.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz.");
        mesajlar.SetNonPropertyAttemptedValueIsInvalidAccessor(değer => "'" + değer + "' değeri geçerli değil.");
        mesajlar.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Girilen değer geçerli değil.");
        mesajlar.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alan sayı olmalıdır.");
        mesajlar.SetUnknownValueIsInvalidAccessor(alan => alan + " için girilen değer geçerli değil.");
        mesajlar.SetValueIsInvalidAccessor(değer => "'" + değer + "' değeri geçerli değil.");
        mesajlar.SetValueMustBeANumberAccessor(alan => alan + " sayı olmalıdır.");

        seçenek.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(seçenek =>
    {
        seçenek.JsonSerializerOptions.PropertyNamingPolicy = null;
        seçenek.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        seçenek.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        seçenek.AllowInputFormatterExceptionMessages = false;
    })
    .ConfigureApiBehaviorOptions(seçenek =>
    {
        seçenek.InvalidModelStateResponseFactory = bağlam =>
        {
            var alanlar = bağlam.ModelState
                .Where(m => m.Value != null && m.Value.Errors.Count > 0)
                .ToDictionary(
                    m => m.Key,
                    m => m.Value!.Errors
                        .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Geçersiz değer." : e.ErrorMessage)
                        .ToList());

            return new BadRequestObjectResult(new Hata_Dto { hata = "Gönderilen bilgiler geçersiz.", alanlar = alanlar });
        };
    });

builder.Services.Configure<WebEncoderOptions>(seçenek =>
{
    seçenek.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

builder.Services.AddMcpServer(seçenek =>
    {
        seçenek.ServerInfo = new() { Name = "Veteriner Kliniği", Version = "1.0" };
    })
    .WithHttpTransport(seçenek => seçenek.Stateless = true)
    .WithTools<Klinik_Araçları>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Anasayfa/Hata");
    app.UseHsts();
}

app.UseWhen(bağlam => !api_isteği_mi(bağlam.Request), dal => dal.UseStatusCodePagesWithReExecute("/Anasayfa/Durum", "?kod={0}"));

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Anasayfa}/{action=Index}/{id?}");

app.MapMcp("/mcp").RequireAuthorization("Mcp");

await Veri_Tohumu.başlat(app.Services);

app.Run();

static bool api_isteği_mi(HttpRequest istek)
{
    return istek.Path.StartsWithSegments("/api") || istek.Path.StartsWithSegments("/mcp");
}
