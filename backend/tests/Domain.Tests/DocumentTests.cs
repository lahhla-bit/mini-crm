using MiniCrm.Domain.Common;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Domain.Tests;

public sealed class DocumentTests
{
    private static readonly byte[] Pdf = "%PDF-1.7"u8.ToArray();

    private static Document Create(string name, byte[] header, long size = 100, Guid? userId = null) =>
        Document.Create(Guid.NewGuid(), name, size, header, userId ?? Guid.NewGuid(), DateTime.UtcNow);

    [Theory]
    [InlineData("../../etc/contract.pdf")]
    [InlineData(@"C:\temp\contract.pdf")]
    public void Strips_directories_from_the_file_name(string name) =>
        Assert.Equal("contract.pdf", Create(name, Pdf).FileName);

    [Theory]
    [InlineData("script.exe")]
    [InlineData("image.png")]
    public void Rejects_content_that_does_not_match_the_extension(string name) =>
        Assert.Throws<DomainException>(() => Create(name, Pdf));

    [Theory]
    [InlineData(0)]
    [InlineData(Document.MaxSizeBytes + 1)]
    public void Rejects_invalid_sizes(long size) =>
        Assert.Throws<DomainException>(() => Create("contract.pdf", Pdf, size));

    [Fact]
    public void Only_the_uploader_or_an_admin_can_delete()
    {
        var uploader = Guid.NewGuid();
        var document = Create("contract.pdf", Pdf, userId: uploader);

        Assert.True(document.CanBeDeletedBy(uploader, isAdmin: false));
        Assert.True(document.CanBeDeletedBy(Guid.NewGuid(), isAdmin: true));
        Assert.False(document.CanBeDeletedBy(Guid.NewGuid(), isAdmin: false));
    }
}
