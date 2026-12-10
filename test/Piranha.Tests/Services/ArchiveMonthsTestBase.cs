/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.Extensions.DependencyInjection;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

/// <summary>
/// Shared fixture for the archive month tests.
///
/// Blog layout (published posts only counted):
///   2026-03: 3 posts (news/alpha, news/beta, tips/alpha), the last at 2026-03-31 23:59
///   2026-02: 2 posts (news/alpha, tips/beta), the first at 2026-02-01 00:00
///   2025-12: 1 post  (news/alpha) at 2025-12-31 23:59
///   2025-01: 1 post  (tips/alpha)
///   plus a draft in 2026-03, a post scheduled in the future,
///   and a post in another blog in 2026-03. 2026-01 and 2025-11 have no posts.
/// </summary>
public abstract class ArchiveMonthsTestBase : BaseTestsAsync
{
    protected readonly Guid SITE_ID = Guid.NewGuid();
    protected readonly Guid BLOG_ID = Guid.NewGuid();
    protected readonly Guid EMPTY_BLOG_ID = Guid.NewGuid();
    protected readonly Guid OTHER_BLOG_ID = Guid.NewGuid();
    protected Guid _news, _tips, _alpha, _beta;

    [PageType(Title = "Months blog page")]
    public class MonthsBlogPage : Models.Page<MonthsBlogPage> { }

    [PostType(Title = "Months PostType")]
    public class MonthsPost : Models.Post<MonthsPost> { }

    private static readonly (string cat, string tag, DateTime? date)[] Posts = new (string, string, DateTime?)[]
    {
        ("news", "alpha", new DateTime(2026, 3, 1, 8, 0, 0)),
        ("news", "beta", new DateTime(2026, 3, 15, 12, 0, 0)),
        ("tips", "alpha", new DateTime(2026, 3, 31, 23, 59, 0)),
        ("news", "alpha", new DateTime(2026, 2, 1, 0, 0, 0)),
        ("tips", "beta", new DateTime(2026, 2, 20, 9, 0, 0)),
        ("news", "alpha", new DateTime(2025, 12, 31, 23, 59, 0)),
        ("tips", "alpha", new DateTime(2025, 1, 10, 9, 0, 0)),
    };

    private async Task AddAsync(IApi api, Guid blogId, string cat, string tag, DateTime? published)
    {
        var post = await MonthsPost.CreateAsync(api);
        post.Id = Guid.NewGuid();
        post.BlogId = blogId;
        post.Title = "Post " + post.Id;
        post.Category = new Taxonomy { Title = cat };
        post.Tags.Add(new Taxonomy { Title = tag });
        post.Published = published;
        await api.Posts.SaveAsync(post);
    }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(MonthsBlogPage))
                .AddType(typeof(MonthsPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Months Site",
                InternalId = "MonthsSite",
                IsDefault = true
            });
            foreach (var id in new[] { BLOG_ID, EMPTY_BLOG_ID, OTHER_BLOG_ID })
            {
                var page = await MonthsBlogPage.CreateAsync(api);
                page.Id = id;
                page.SiteId = SITE_ID;
                page.Title = "Blog " + id;
                await api.Pages.SaveAsync(page);
            }

            foreach (var p in Posts)
            {
                await AddAsync(api, BLOG_ID, p.cat, p.tag, p.date);
            }
            // Not counted: draft, scheduled, and other blog
            await AddAsync(api, BLOG_ID, "news", "alpha", null);
            await AddAsync(api, BLOG_ID, "news", "alpha", DateTime.Now.AddDays(400));
            await AddAsync(api, OTHER_BLOG_ID, "news", "alpha", new DateTime(2026, 3, 5, 9, 0, 0));

            _news = (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).First(c => c.Title == "news").Id;
            _tips = (await api.Posts.GetAllCategoriesAsync(BLOG_ID)).First(c => c.Title == "tips").Id;
            _alpha = (await api.Posts.GetAllTagsAsync(BLOG_ID)).First(t => t.Title == "alpha").Id;
            _beta = (await api.Posts.GetAllTagsAsync(BLOG_ID)).First(t => t.Title == "beta").Id;
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var blog in new[] { BLOG_ID, EMPTY_BLOG_ID, OTHER_BLOG_ID })
            {
                foreach (var post in await api.Posts.GetAllAsync(blog))
                {
                    await api.Posts.DeleteAsync(post);
                }
                await api.Pages.DeleteAsync(blog);
            }
            foreach (var t in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(t);
            }
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    protected static (int, int, int)[] Tuples(IEnumerable<ArchiveMonth> months)
        => months.Select(m => (m.Year, m.Month, m.PostCount)).ToArray();
}
