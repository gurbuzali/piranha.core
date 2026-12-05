using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Piranha.Acceptance.Drivers;
using Xunit;

namespace Piranha.Acceptance.Features
{
    /// <summary>
    /// Related posts through the Web API: GET api/post/related/{id}?take=n.
    /// </summary>
    public class RelatedPostsApiTests
    {
        private static Guid Post(HttpDriver host, Guid archive, string title, DateTime? published, string category, params string[] tags) =>
            (Guid)host.Exec(HttpDriver.CreatePostAction, new Dictionary<string, object>
            {
                ["archiveId"] = archive,
                ["title"] = title,
                ["published"] = published,
                ["category"] = category,
                ["tags"] = tags
            }).Observation["postId"];

        private static Guid Archive(HttpDriver host) =>
            (Guid)host.Exec(HttpDriver.CreateArchiveAction, new Dictionary<string, object> { ["title"] = "Archive " + Guid.NewGuid().ToString("N") })
                .Observation["archiveId"];

        private static (int Status, string[] Titles) Related(HttpDriver host, Guid id, string query = "")
        {
            var result = host.Fetch("/api/post/related/" + id + query);
            var status = (int)result.Observation[HttpDriver.StatusKey];
            if (status != 200)
            {
                return (status, new string[0]);
            }
            using (var doc = JsonDocument.Parse((string)result.Observation[HttpDriver.BodyKey]))
            {
                return (status, doc.RootElement.EnumerateArray()
                    .Select(e => e.EnumerateObject().First(p => p.Name.ToLowerInvariant() == "title").Value.GetString()).ToArray());
            }
        }

        [Fact]
        public void Related_OrdersByMostSharedTagsThenSameCategoryThenNewest()
        {
            using (var host = HttpDriver.InProcess())
            {
                var a = Archive(host);
                var d = WebApiTestHost.FarPast;
                var source = Post(host, a, "Source", d, "Cat", "t1", "t2");
                Post(host, a, "OneTagOldCategory", d.AddDays(1), "Cat", "t1");
                Post(host, a, "TwoTags", d.AddDays(2), "Other", "t1", "t2");
                Post(host, a, "OneTagNewOther", d.AddDays(5), "Other", "t1");
                Post(host, a, "CategoryOnlyOld", d.AddDays(3), "Cat");
                Post(host, a, "CategoryOnlyNew", d.AddDays(4), "Cat");

                var (status, titles) = Related(host, source, "?take=10");

                Assert.Equal(200, status);
                Assert.Equal(
                    new[] { "TwoTags", "OneTagOldCategory", "OneTagNewOther", "CategoryOnlyNew", "CategoryOnlyOld" },
                    titles);
            }
        }

        [Fact]
        public void Related_LeavesOutSelfDraftsScheduledAndOtherArchives()
        {
            using (var host = HttpDriver.InProcess())
            {
                var a = Archive(host);
                var other = Archive(host);
                var d = WebApiTestHost.FarPast;
                var source = Post(host, a, "Source", d, "Cat", "t1");
                Post(host, a, "Match", d.AddDays(1), "Cat", "t1");
                Post(host, a, "Draft", null, "Cat", "t1");
                Post(host, a, "Scheduled", WebApiTestHost.FarFuture, "Cat", "t1");
                Post(host, other, "ElsewhereMatch", d.AddDays(1), "Cat", "t1");

                var (status, titles) = Related(host, source);

                Assert.Equal(200, status);
                Assert.Equal(new[] { "Match" }, titles);
            }
        }

        [Fact]
        public void Related_TakeLimitsTheResult()
        {
            using (var host = HttpDriver.InProcess())
            {
                var a = Archive(host);
                var d = WebApiTestHost.FarPast;
                var source = Post(host, a, "Source", d, "Cat", "t1");
                for (var i = 1; i <= 5; i++)
                {
                    Post(host, a, "Match " + i, d.AddDays(i), "Cat", "t1");
                }

                Assert.Equal(new[] { "Match 5", "Match 4" }, Related(host, source, "?take=2").Titles);
                Assert.Equal(3, Related(host, source).Titles.Length);
            }
        }

        [Fact]
        public void Related_PostSharingNothing_IsEmpty()
        {
            using (var host = HttpDriver.InProcess())
            {
                var a = Archive(host);
                var d = WebApiTestHost.FarPast;
                var source = Post(host, a, "Source", d, "Cat", "t1");
                Post(host, a, "Unrelated", d.AddDays(1), "Other", "t2");

                var (status, titles) = Related(host, source);

                Assert.Equal(200, status);
                Assert.Empty(titles);
            }
        }

        [Fact]
        public void Related_UnknownPost_RespondsNotFound()
        {
            using (var host = HttpDriver.InProcess())
            {
                Assert.Equal(404, Related(host, Guid.NewGuid()).Status);
            }
        }

        [Fact]
        public void Related_InvalidTake_RespondsBadRequest()
        {
            using (var host = HttpDriver.InProcess())
            {
                Assert.Equal(400, Related(host, Guid.NewGuid(), "?take=0").Status);
            }
        }
    }
}
