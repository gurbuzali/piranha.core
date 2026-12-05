using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Addresses below an archive: a segment that is neither a post slug nor a valid archive parameter is a 404 (issue #7).
    /// </summary>
    public class ArchiveUnknownSegmentTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        [Theory]
        [InlineData("/no-such-post")]
        [InlineData("/2020/no-such-month")]
        [InlineData("/2020/1/extra")]
        [InlineData("/category")]
        [InlineData("/page/abc")]
        [InlineData("/page/2/extra")]
        [InlineData("/category/travel/no-such-post")]
        public void ArchiveRequest_SegmentIsNeitherPostNorArchiveParameter_Returns404(string suffix)
        {
            var answer = _dsl.ArchiveSubRequest(suffix);

            Assert.Equal(404, answer.Status);
            Assert.False(answer.RoutedAsArchive, "The request was routed to the archive: " + answer.Body);
        }

        [Theory]
        [InlineData("", "")]
        [InlineData("/2020", "&year=2020")]
        [InlineData("/2020/1", "&year=2020&month=1")]
        [InlineData("/category/travel", "&category=")]
        [InlineData("/page/2", "&page=2&pagenum=2")]
        [InlineData("/2020/1/page/2", "&year=2020&month=1&page=2&pagenum=2")]
        [InlineData("/category/travel/2020/page/3", "&category=")]
        public void ArchiveRequest_ValidArchiveParameters_StillRoutesToTheArchive(string suffix, string expectedQuery)
        {
            var answer = _dsl.ArchiveSubRequest(suffix);

            Assert.Equal(200, answer.Status);
            Assert.True(answer.RoutedAsArchive, "The request was not routed to the archive: " + answer.Body);
            Assert.Contains(expectedQuery, answer.Body);
        }
    }
}
