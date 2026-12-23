using AutoMapper;
using Gml.Web.Skin.Service.Core.Mapper;
using Gml.Web.Skin.Service.Core.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Gml.Web.Skin.Service.Tests;

/// <summary>
///     Names come from the launcher's auth service, which is looser than Mojang: "alone.bit" is a
///     real player. The name becomes a file name, so anything path-like still has to be rejected.
/// </summary>
public class UserNameTests
{
    [TestCase("alone.bit", "alone.bit")]
    [TestCase("s-alone.bit", "alone.bit")]
    [TestCase("c-alone.bit", "alone.bit")]
    [TestCase("a.b.c", "a.b.c")]
    [TestCase("Darling_Yoko", "Darling_Yoko")]
    [TestCase("s-Darling_Yoko", "Darling_Yoko")]
    public void SanitizeUserName_AcceptsPlayerNames(string userName, string expected)
    {
        Assert.That(SkinHelper.SanitizeUserName(userName), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase(".")]
    [TestCase("..")]
    [TestCase("s-..")]
    [TestCase(".hidden")]
    [TestCase("s-.hidden")]
    [TestCase("trailing.")]
    [TestCase("a..b")]
    [TestCase("../../etc/passwd")]
    [TestCase("a/b")]
    [TestCase("a\\b")]
    [TestCase("C:name")]
    [TestCase("name\n")]
    [TestCase("name with space")]
    [TestCase("abcdefghijklmnopqrstuvwxyz1234567")]
    public void SanitizeUserName_RejectsPathLikeNames(string userName)
    {
        Assert.Throws<ArgumentException>(() => SkinHelper.SanitizeUserName(userName));
    }

    [Test]
    public async Task DeleteSkin_NameWithDotAndNoSkin_IsNotFound()
    {
        // The API treats 404 as "already reset"; the 400 it used to get surfaced as
        // "Не удалось сбросить скин!".
        IMapper mapper = new MapperConfiguration(cfg => cfg.AddProfile<TextureMapper>(), NullLoggerFactory.Instance)
            .CreateMapper();

        IResult result = await TextureRequests.DeleteSkin(new DefaultHttpContext().Request, mapper, "no.skin");

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
