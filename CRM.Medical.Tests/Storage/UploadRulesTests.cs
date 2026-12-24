using CRM.Medical.Infrastructure.Storage;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Tests.Storage;

public sealed class UploadRulesTests
{
    [Theory]
    [InlineData("photo.png", "image/png")]
    [InlineData("photo.JPG", "application/octet-stream")]
    public void Images_are_accepted(string name, string contentType) =>
        UploadRules.Images.Validate(File(name, contentType, 10), maxBytes: 100);

    [Theory]
    [InlineData("photo.png", "image/png", 101)]
    [InlineData("photo.png", "image/png", 0)]
    [InlineData("page.html", "image/png", 10)]
    [InlineData("run.exe", "image/png", 10)]
    [InlineData("noextension", "image/png", 10)]
    [InlineData("photo.png", "text/html", 10)]
    public void Everything_else_is_refused(string name, string contentType, int size) =>
        Assert.Throws<ValidationException>(() =>
            UploadRules.Images.Validate(File(name, contentType, size), maxBytes: 100));

    [Theory]
    [InlineData("banners", true)]
    [InlineData("Ads", true)]
    [InlineData("chat/messages", false)]
    public void Only_marketing_folders_take_videos(string folder, bool allowed) =>
        Assert.Equal(allowed, UploadRules.ForFolder(folder).Extensions.Contains(".mp4"));

    private static FormFile File(string name, string contentType, int size) =>
        new(new MemoryStream(new byte[size]), 0, size, "file", name)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
}
