using Belsoft.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Belsoft.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreferencesController : ControllerBase
{
    private const string CookieName = "belsoft_language";                       // ①
    private const string DefaultLanguage = "en";
    private static readonly string[] SupportedLanguages = ["en", "fr", "de"];

    [HttpGet]
    public ActionResult<Preferences> Get()
    {
        string? language = Request.Cookies[CookieName];                         // ②

        // A cookie is input from outside: anyone can edit it, so an unknown value is not trusted.
        if (language is null || !SupportedLanguages.Contains(language))         // ③
        {
            language = DefaultLanguage;
        }

        return Ok(new Preferences(language));
    }

    [HttpPut]
    public ActionResult Update(Preferences preferences)
    {
        if (!SupportedLanguages.Contains(preferences.Language))
        {
            return BadRequest();                                                // ④
        }

        CookieOptions options = new CookieOptions                               // ⑤
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromDays(30)
        };

        Response.Cookies.Append(CookieName, preferences.Language, options);     // ⑥

        return NoContent();
    }
}