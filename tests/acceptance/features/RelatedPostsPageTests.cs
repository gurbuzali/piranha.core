using Piranha.Acceptance.Drivers;
using Piranha.Acceptance.Dsl;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Related posts on the post page of the running RazorWeb site (AC-009, AC-010).
    /// Prerequisite: the SUT razorweb is running on a fresh piranha.db seeded through GET /seed
    /// (delete the db with the SUT stopped, then start it and seed). The 4 extra seed posts
    /// (tag Euismod, category Magna) exist only on a fresh seed.
    /// </summary>
    public class RelatedPostsPageTests
    {
        private readonly AcceptanceDsl _dsl = new AcceptanceDsl(new LibraryDriver());

        // AC-009
        // aura-scenario: Scenario: The post page ends with up to three related posts
        // aura-scenario: 74f6c8ff-6925-485d-b2d9-242fd99f4f6c
        [Fact]
        public void PostPage_WithFiveRelatedPosts_ListsExactlyThreeWithLinkAndPublishDate()
        {
            var outcome = _dsl.PostPageRelatedPosts("tortor-magna-ultricies");

            Assert.True(outcome.SectionPresent, "The post page has no related-posts section");
            Assert.True(outcome.HeadingPresent, "The related-posts section has no \"Related posts\" heading");
            Assert.Equal(3, outcome.Items.Count);
            foreach (var item in outcome.Items)
            {
                Assert.False(string.IsNullOrWhiteSpace(item.Title), "A related post shows no title");
                Assert.StartsWith("/blog/", item.Href);
                Assert.False(string.IsNullOrWhiteSpace(item.Date), "Related post \"" + item.Title + "\" shows no publish date");
            }
        }

        // AC-010
        // aura-scenario: Scenario: The post page shows no related-posts section when there are none
        // aura-scenario: 0dd1894f-6df2-48e1-800d-eb9760953e6e
        [Fact]
        public void PostPage_WithNoRelatedPosts_ShowsNoSectionAndNoHeading()
        {
            var outcome = _dsl.PostPageRelatedPosts("whats-new");

            Assert.False(outcome.SectionPresent, "The post page shows a related-posts section");
            Assert.False(outcome.HeadingPresent, "The post page shows a \"Related posts\" heading");
        }
    }
}
