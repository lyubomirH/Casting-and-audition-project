using CastingStars.Services.Common;

namespace CastingStars.Tests.Services;

public class UrlValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://youtube.com/watch?v=1")]
    [InlineData("http://example.com")]
    public void Accepts_EmptyOrHttpUrls(string? url) => Assert.True(UrlValidator.IsSafeOrEmpty(url));

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("ftp://example.com/file")]
    [InlineData("not a url")]
    public void Rejects_UnsafeUrls(string url) => Assert.False(UrlValidator.IsSafeOrEmpty(url));
}
