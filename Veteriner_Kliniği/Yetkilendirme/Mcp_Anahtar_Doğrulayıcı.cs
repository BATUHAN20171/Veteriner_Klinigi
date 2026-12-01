using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Veteriner_Kliniği.Models;
using Veteriner_Kliniği.Servisler;

namespace Veteriner_Kliniği.Yetkilendirme;

public class Mcp_Anahtar_Doğrulayıcı : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string şema = "McpAnahtar";

    private readonly Mcp_Anahtar_Servisi _anahtar_servisi;
    private readonly IUserClaimsPrincipalFactory<Kullanıcı> _kimlik_fabrikası;

    public Mcp_Anahtar_Doğrulayıcı(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder,
        Mcp_Anahtar_Servisi anahtar_servisi, IUserClaimsPrincipalFactory<Kullanıcı> kimlik_fabrikası)
        : base(options, logger, encoder)
    {
        _anahtar_servisi = anahtar_servisi;
        _kimlik_fabrikası = kimlik_fabrikası;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var başlık = Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(başlık) || !başlık.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var anahtar = başlık.Substring("Bearer ".Length).Trim();
        var kullanıcı = await _anahtar_servisi.kullanıcıyı_bul(anahtar);
        if (kullanıcı == null)
        {
            return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");
        }

        var kimlik = await _kimlik_fabrikası.CreateAsync(kullanıcı);
        var yeni_kimlik = new ClaimsPrincipal(new ClaimsIdentity(kimlik.Claims, şema));

        return AuthenticateResult.Success(new AuthenticationTicket(yeni_kimlik, şema));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = 401;
        Response.Headers.WWWAuthenticate = "Bearer";
        return Task.CompletedTask;
    }
}
