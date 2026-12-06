// red-first stub — AC-001 (bb1c6318-92c3-4e16-90b6-e7c1765754d7)
// red-first stub — AC-002 (11842df0-8c2b-4c10-bc47-30fc95ec1a3f)
// red-first stub — AC-003 (252ddb88-1f7d-4ff4-a178-676514bdb85a)
// red-first stub — AC-004 (3e099188-cbf2-4c8e-8fed-1bacc58811c1)
// red-first stub — AC-005 (8e384212-e69a-4b64-b55b-16e1c16031c9)
// red-first stub — AC-007 (07bfd8ef-0ff0-4e65-8ff3-f12d2d351628)
// red-first stub — AC-008 (4de96fda-fa96-4b7e-8bd7-d9990511b332)
// red-first stub — AC-009 (06c77c6e-307d-406d-b8c7-50f86b47d192)
// red-first stub — AC-010 (b3a47e90-b782-4978-8331-deb52cc99243)
// red-first stub — AC-018 (16f13d3b-0c20-47f6-ad29-aac17b1256d7)
// Scaffolded by `aura acceptance scaffold` (#1248).
// These acceptance-map rows have no real verification yet — each fails (RED) until one lands.
using Xunit;

namespace Piranha.Acceptance.Features
{
    public class PostSearchApiTests
    {
        // aura-scenario: Scenario: A post matches when every term occurs in its title, excerpt, category title or a tag title
        [Fact]
        public void AC001RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Matching ignores case
        [Fact]
        public void AC002RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Percent, underscore and bracket in the text match themselves
        [Fact]
        public void AC003RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Only published posts of the searched archive are returned
        [Fact]
        public void AC004RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: Results are ordered newest first
        [Fact]
        public void AC005RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The result is paged and the total counts all matches
        [Fact]
        public void AC007RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The search endpoint returns the total and post info of the page
        [Fact]
        public void AC008RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The search endpoint answers 400 and 404 for invalid requests
        [Fact]
        public void AC009RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: The search endpoint follows the access rules of the post list endpoint
        [Fact]
        public void AC010RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }

        // aura-scenario: Scenario: A post the visitor cannot see does not appear in search results
        [Fact]
        public void AC018RedFirstStub()
        {
            // Replace this red-first stub with a real boundary-crossing assertion.
            var scaffoldedStubImplemented = false;
            Assert.True(scaffoldedStubImplemented);
        }
    }
}
