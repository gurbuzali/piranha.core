// red-first stub — AC-001 (d61e4db9-2d47-4203-afaf-aedcb45daa64)
// red-first stub — AC-002 (27ae065d-c62f-4cc9-9ffc-058d61815981)
// red-first stub — AC-003 (ee33987f-5b72-43be-b081-1fcb31c0a333)
// red-first stub — AC-004 (8c9ac0b5-dd4f-48bb-8fad-30063bc4cb9a)
// red-first stub — AC-005 (203131cf-d72d-4dee-a464-60d6a1865e68)
// red-first stub — AC-007 (90852898-2c2d-411e-87bb-b93b20d482b6)
// Scaffolded by `aura acceptance scaffold` (#1248).
// These acceptance-map rows have no real verification yet — each fails (RED) until one lands.
using Xunit;

namespace Piranha.Acceptance.Features
{
    public class PostAdjacentApiTests
    {
        // aura-scenario: Scenario: The previous and next post are the nearest published posts in the same archive
        [Fact]
        public void AC001RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Drafts, undated posts and future-dated posts are never a neighbour
        [Fact]
        public void AC002RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Posts of other archives never appear as a neighbour
        [Fact]
        public void AC003RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Posts with the same publish date are walked once each in both directions
        [Fact]
        public void AC004RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The oldest post has no previous and the newest has no next
        [Fact]
        public void AC005RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The endpoint returns previous and next as post info without blocks
        [Fact]
        public void AC007RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }
    }
}
