/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class CommentTestsMemoryCache : CommentTests
{
    public override Task InitializeAsync()
    {
        _cache = new Cache.MemoryCache((IMemoryCache)_services.GetService(typeof(IMemoryCache)));
        return base.InitializeAsync();
    }
}

[Collection("Integration tests")]
public class CommentTestsDistributedCache : CommentTests
{
    public override Task InitializeAsync()
    {
        _cache = new Cache.DistributedCache((IDistributedCache)_services.GetService(typeof(IDistributedCache)));
        return base.InitializeAsync();
    }
}

[Collection("Integration tests")]
public class CommentTests : BaseTestsAsync
{
    private Guid SITE_ID = Guid.NewGuid();
    private Guid BLOG_ID = Guid.NewGuid();
    private Guid NEWS_ID = Guid.NewGuid();
    private Guid BLOGPOST_ID = Guid.NewGuid();
    private Guid NEWSPOST_ID = Guid.NewGuid();

    [PageType(Title = "Blog Archive", IsArchive = true, UseBlocks = false)]
    public class BlogArchive : Page<BlogArchive> {}

    [PostType(Title = "Blog Post")]
    public class BlogPost : Post<BlogPost> {}

    public override async Task InitializeAsync()
    {
        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            // Import content types
            new ContentTypeBuilder(api)
                .AddType(typeof(BlogArchive))
                .Build();
            new ContentTypeBuilder(api)
                .AddType(typeof(BlogPost))
                .Build();

            // Add site
            var site = new Site
            {
                Id = SITE_ID,
                Title = "Comment Site",
                InternalId = $"CommentSite_{ SITE_ID }",
                IsDefault = true
            };
            await api.Sites.SaveAsync(site);

            // Add archive
            var blog = await BlogArchive.CreateAsync(api);
            blog.Id = BLOG_ID;
            blog.SiteId = SITE_ID;
            blog.Title = "Blog";
            blog.EnableComments = true;
            blog.Published = DateTime.Now;
            await api.Pages.SaveAsync(blog);

            var news = await BlogArchive.CreateAsync(api);
            news.Id = NEWS_ID;
            news.SiteId = SITE_ID;
            news.Title = "News";
            blog.EnableComments = true;
            news.Published = DateTime.Now;
            await api.Pages.SaveAsync(news);

            // Add posts
            var blogPost = await BlogPost.CreateAsync(api);
            blogPost.Id = BLOGPOST_ID;
            blogPost.BlogId = BLOG_ID;
            blogPost.Category = "The Category";
            blogPost.Title = "Welcome To The Blog";
            blogPost.Published = DateTime.Now;
            await api.Posts.SaveAsync(blogPost);

            var newsPost = await BlogPost.CreateAsync(api);
            newsPost.Id = NEWSPOST_ID;
            newsPost.BlogId = NEWS_ID;
            newsPost.Category = "The Category";
            newsPost.Title = "Welcome To The News";
            newsPost.Published = DateTime.Now;
            await api.Posts.SaveAsync(newsPost);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            var posts = await api.Posts.GetAllAsync(BLOG_ID);
            foreach (var p in posts)
            {
                await api.Posts.DeleteAsync(p);
            }

            posts = await api.Posts.GetAllAsync(NEWS_ID);
            foreach (var p in posts)
            {
                await api.Posts.DeleteAsync(p);
            }

            var pages = await api.Pages.GetAllAsync(SITE_ID);
            foreach (var p in pages)
            {
                await api.Pages.DeleteAsync(p);
            }

            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    [Fact]
    public void IsCached()
    {
        using (var api = CreateApi())
        {
            Assert.Equal(((Api)api).IsCached,
                this.GetType() == typeof(CommentTestsMemoryCache) ||
                this.GetType() == typeof(CommentTestsDistributedCache));
        }
    }

    [Fact]
    public async Task AddPostComment()
    {
        using (var api = CreateApi())
        {
            var count = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;

            await api.Posts.SaveCommentAsync(BLOGPOST_ID, new PostComment
            {
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var newCount = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;

            Assert.Equal(count + 1, newCount);
        }
    }

    [Fact]
    public async Task CheckPostCommentType()
    {
        using (var api = CreateApi())
        {
            var comments = await api.Posts.GetAllCommentsAsync(BLOGPOST_ID);

            Assert.True(comments.All(c => c is PostComment));
        }
    }

    [Fact]
    public async Task AddPostCommentNoAuthor()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Posts.SaveCommentAsync(BLOGPOST_ID, new PostComment
                {
                    Email = "john@doe.com",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPostCommentNoEmail()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Posts.SaveCommentAsync(BLOGPOST_ID, new PostComment
                {
                    Author = "John Doe",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPostCommentBadEmail()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Posts.SaveCommentAsync(BLOGPOST_ID, new PostComment
                {
                    Author = "John Doe",
                    Email = "ThisIsNotAnEmail",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPostCommentAutoApprove()
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = true;
            }

            var id = Guid.NewGuid();

            await api.Posts.SaveCommentAndVerifyAsync(BLOGPOST_ID, new PostComment
            {
                Id = id,
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var comment = await api.Posts.GetCommentByIdAsync(id);

            Assert.NotNull(comment);
            Assert.True(comment.IsApproved);
        }
    }

    [Fact]
    public async Task AddPostCommentAutoUnApprove()
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = false;
            }

            var id = Guid.NewGuid();

            await api.Posts.SaveCommentAndVerifyAsync(BLOGPOST_ID, new PostComment
            {
                Id = id,
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var comment = await api.Posts.GetCommentByIdAsync(id);

            Assert.NotNull(comment);
            Assert.False(comment.IsApproved);
        }
    }

    [Fact]
    public async Task AddPageComment()
    {
        using (var api = CreateApi())
        {
            var count = (await api.Pages.GetByIdAsync(BLOG_ID)).CommentCount;

            await api.Pages.SaveCommentAsync(BLOG_ID, new PageComment
            {
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var newCount = (await api.Pages.GetByIdAsync(BLOG_ID)).CommentCount;

            Assert.Equal(count + 1, newCount);
        }
    }

    [Fact]
    public async Task CheckPageCommentType()
    {
        using (var api = CreateApi())
        {
            var comments = await api.Pages.GetAllCommentsAsync(BLOG_ID);

            Assert.True(comments.All(c => c is PageComment));
        }
    }

    [Fact]
    public async Task AddPageCommentNoAuthor()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Pages.SaveCommentAsync(BLOG_ID, new PageComment
                {
                    Email = "john@doe.com",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPageCommentNoEmail()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Pages.SaveCommentAsync(BLOG_ID, new PageComment
                {
                    Author = "John Doe",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPageCommentBadEmail()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ValidationException>(async () => {
                await api.Pages.SaveCommentAsync(BLOG_ID, new PageComment
                {
                    Author = "John Doe",
                    Email = "ThisIsNotAnEmail",
                    Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
                });
            });
        }
    }

    [Fact]
    public async Task AddPageCommentAutoApprove()
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = true;
            }

            var id = Guid.NewGuid();

            await api.Pages.SaveCommentAndVerifyAsync(BLOG_ID, new PageComment
            {
                Id = id,
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var comment = await api.Pages.GetCommentByIdAsync(id);

            Assert.NotNull(comment);
            Assert.True(comment.IsApproved);
        }
    }

    [Fact]
    public async Task AddPageCommentAutoUnApprove()
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = false;
            }

            var id = Guid.NewGuid();

            await api.Pages.SaveCommentAndVerifyAsync(BLOG_ID, new PageComment
            {
                Id = id,
                Author = "John Doe",
                Email = "john@doe.com",
                Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
            });

            var comment = await api.Pages.GetCommentByIdAsync(id);

            Assert.NotNull(comment);
            Assert.False(comment.IsApproved);
        }
    }

    [Theory]
    [InlineData(-1, true, 0, true)]      // published, enabled, never closes
    [InlineData(-1, false, 0, false)]    // published, disabled
    [InlineData(-10, true, 5, false)]    // published, closed after 5 days
    [InlineData(-2, true, 5, true)]      // published, still within 5 days
    [InlineData(null, true, 0, false)]   // draft
    [InlineData(1, true, 0, false)]      // future-dated
    [InlineData(1, false, 0, false)]     // future-dated, disabled
    public void PostCommentRuleDecidesByPublicationAndSettings(int? publishedDaysFromNow, bool enabled, int closeAfterDays, bool expected)
    {
        var post = new BlogPost
        {
            Published = publishedDaysFromNow.HasValue ? DateTime.Now.AddDays(publishedDaysFromNow.Value) : null,
            EnableComments = enabled,
            CloseCommentsAfterDays = closeAfterDays
        };

        Assert.Equal(expected, PostCommentRule.AcceptsComments(post));
    }

    [Fact]
    public void PostCommentRuleRejectsNull()
    {
        Assert.False(PostCommentRule.AcceptsComments(null));
    }

    [Fact]
    public void CommentsNotAcceptedExceptionKeepsPostId()
    {
        var id = Guid.NewGuid();
        var ex = new CommentsNotAcceptedException(id);

        Assert.IsAssignableFrom<InvalidOperationException>(ex);
        Assert.Equal(id, ex.PostId);
    }

    private Piranha.Repositories.IPostRepository CreateRepo()
    {
        return new Piranha.Repositories.PostRepository(GetDb(),
            new Piranha.Services.ContentServiceFactory(new Piranha.Services.ContentFactory(_services)));
    }

    private static Task AddComment(Piranha.Repositories.IPostRepository repo, Guid postId, Guid id,
        DateTime created, bool approved = true)
    {
        return repo.SaveComment(postId, new PostComment
        {
            Id = id,
            Author = "John Doe",
            Email = "john@doe.com",
            Body = "Comment " + id,
            IsApproved = approved,
            Created = created
        });
    }

    [Fact]
    public async Task ApprovedCommentsPageReturnsOnlyApprovedNewestFirst()
    {
        var repo = CreateRepo();
        var now = DateTime.Now;
        var oldest = Guid.NewGuid();
        var middle = Guid.NewGuid();
        var newest = Guid.NewGuid();

        await AddComment(repo, BLOGPOST_ID, oldest, now.AddMinutes(-30));
        await AddComment(repo, BLOGPOST_ID, newest, now.AddMinutes(-10));
        await AddComment(repo, BLOGPOST_ID, middle, now.AddMinutes(-20));
        await AddComment(repo, BLOGPOST_ID, Guid.NewGuid(), now.AddMinutes(-1), false);
        await AddComment(repo, NEWSPOST_ID, Guid.NewGuid(), now.AddMinutes(-5));

        var page = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);

        Assert.Equal(3, page.Total);
        Assert.Equal(new[] { newest, middle, oldest }, page.Comments.Select(c => c.Id).ToArray());
        Assert.All(page.Comments, c => Assert.Equal(BLOGPOST_ID, c.ContentId));
    }

    [Fact]
    public async Task ApprovedCommentsPageOrdersEqualCreatedByIdDescending()
    {
        var repo = CreateRepo();
        var created = DateTime.Now.AddMinutes(-5);
        var ids = Enumerable.Range(0, 4).Select(_ => Guid.NewGuid()).ToList();

        foreach (var id in ids)
        {
            await AddComment(repo, BLOGPOST_ID, id, created);
        }

        var page = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);

        // SQLite stores Guids as upper case text, so the database orders them as text
        var expected = ids.OrderByDescending(i => i.ToString().ToUpperInvariant(), StringComparer.Ordinal).ToList();
        Assert.Equal(expected, page.Comments.Select(c => c.Id).ToList());
    }

    [Fact]
    public async Task ApprovedCommentsPagesAreContiguousWithFullTotal()
    {
        var repo = CreateRepo();
        var now = DateTime.Now;
        var ids = new List<Guid>();
        for (var n = 0; n < 5; n++)
        {
            var id = Guid.NewGuid();
            ids.Add(id);
            await AddComment(repo, BLOGPOST_ID, id, now.AddMinutes(-n - 1));
        }

        var first = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 2);
        var second = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 1, 2);
        var last = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 2, 2);

        Assert.Equal(5, first.Total);
        Assert.Equal(5, second.Total);
        Assert.Equal(5, last.Total);
        Assert.Equal(ids.Take(2), first.Comments.Select(c => c.Id));
        Assert.Equal(ids.Skip(2).Take(2), second.Comments.Select(c => c.Id));
        Assert.Equal(ids.Skip(4), last.Comments.Select(c => c.Id));
    }

    [Fact]
    public async Task ApprovedCommentsPagePastTheEndIsEmptyWithTotal()
    {
        var repo = CreateRepo();
        await AddComment(repo, BLOGPOST_ID, Guid.NewGuid(), DateTime.Now.AddMinutes(-1));
        await AddComment(repo, BLOGPOST_ID, Guid.NewGuid(), DateTime.Now.AddMinutes(-2));

        var page = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 5, 10);
        var huge = await repo.GetApprovedCommentsPage(BLOGPOST_ID, int.MaxValue, 100);

        Assert.Equal(2, page.Total);
        Assert.Empty(page.Comments);
        Assert.Equal(2, huge.Total);
        Assert.Empty(huge.Comments);
    }

    [Fact]
    public async Task ApprovedCommentsPageReturnsExactlyPageSizeRows()
    {
        var repo = CreateRepo();
        var now = DateTime.Now;
        for (var n = 0; n < 7; n++)
        {
            await AddComment(repo, BLOGPOST_ID, Guid.NewGuid(), now.AddMinutes(-n - 1));
        }

        var page = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 3);

        Assert.Equal(7, page.Total);
        Assert.Equal(3, page.Comments.Count);
    }

    [Fact]
    public async Task ApprovedCommentsPageOfPostWithoutCommentsIsEmpty()
    {
        var page = await CreateRepo().GetApprovedCommentsPage(Guid.NewGuid(), 0, 10);

        Assert.Equal(0, page.Total);
        Assert.Empty(page.Comments);
    }

    private async Task<Guid> CreateServicePost(DateTime? published, bool enabled, int closeAfterDays)
    {
        using (var api = CreateApi())
        {
            var post = await BlogPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Category = "The Category";
            post.Title = "Comment rule post " + post.Id;
            post.Published = published;
            post.EnableComments = enabled;
            post.CloseCommentsAfterDays = closeAfterDays;
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    private static PostComment NewComment(Guid? id = null)
    {
        return new PostComment
        {
            Id = id ?? Guid.NewGuid(),
            Author = "John Doe",
            Email = "john@doe.com",
            Body = "Integer posuere erat a ante venenatis dapibus posuere velit aliquet."
        };
    }

    public static IEnumerable<object[]> RefusedPosts()
    {
        yield return new object[] { "draft" };
        yield return new object[] { "future" };
        yield return new object[] { "disabled" };
        yield return new object[] { "closed" };
    }

    private Task<Guid> CreateRefusedPost(string kind)
    {
        return kind switch
        {
            "draft" => CreateServicePost(null, true, 0),
            "future" => CreateServicePost(DateTime.Now.AddDays(1), true, 0),
            "disabled" => CreateServicePost(DateTime.Now.AddDays(-1), false, 0),
            _ => CreateServicePost(DateTime.Now.AddDays(-10), true, 1)
        };
    }

    [Theory]
    [MemberData(nameof(RefusedPosts))]
    public async Task SaveCommentAndVerifyThrowsAndSavesNothingWhenPostRefuses(string kind)
    {
        var postId = await CreateRefusedPost(kind);
        var hooked = 0;

        try
        {
            Piranha.App.Hooks.Comments.RegisterOnValidate(m => hooked++);
            Piranha.App.Hooks.Comments.RegisterOnBeforeSave(m => hooked++);
            Piranha.App.Hooks.Comments.RegisterOnAfterSave(m => hooked++);

            using (var api = CreateApi())
            {
                var id = Guid.NewGuid();

                var ex = await Assert.ThrowsAsync<CommentsNotAcceptedException>(() =>
                    api.Posts.SaveCommentAndVerifyAsync(postId, NewComment(id)));

                Assert.Equal(postId, ex.PostId);
                Assert.Equal(0, hooked);
                Assert.Null(await api.Posts.GetCommentByIdAsync(id));
            }
        }
        finally
        {
            Piranha.App.Hooks.Comments.Clear();
        }
    }

    [Theory]
    [MemberData(nameof(RefusedPosts))]
    public async Task SaveCommentWithoutVerifyStillSavesOnAnyPost(string kind)
    {
        var postId = await CreateRefusedPost(kind);

        using (var api = CreateApi())
        {
            var id = Guid.NewGuid();

            await api.Posts.SaveCommentAsync(postId, NewComment(id));

            Assert.NotNull(await api.Posts.GetCommentByIdAsync(id));
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageUsesConfiguredPageSizeAndRunsOnLoad()
    {
        var postId = await CreateServicePost(DateTime.Now.AddDays(-1), true, 0);
        var loaded = 0;

        try
        {
            using (var api = CreateApi())
            {
                using (var config = new Piranha.Config(api))
                {
                    config.CommentsPageSize = 2;
                }

                var now = DateTime.Now;
                for (var n = 0; n < 5; n++)
                {
                    var c = NewComment();
                    c.IsApproved = true;
                    c.Created = now.AddMinutes(-n - 1);
                    await api.Posts.SaveCommentAsync(postId, c);
                }
                var held = NewComment();
                held.IsApproved = false;
                await api.Posts.SaveCommentAsync(postId, held);

                Piranha.App.Hooks.Comments.RegisterOnLoad(m => loaded++);

                var page = await api.Posts.GetApprovedCommentsPageAsync(postId);

                Assert.Equal(5, page.Total);
                Assert.Equal(2, page.Comments.Count);
                Assert.Equal(2, loaded);

                loaded = 0;
                page = await api.Posts.GetApprovedCommentsPageAsync(postId, 1, 3);

                Assert.Equal(5, page.Total);
                Assert.Equal(2, page.Comments.Count);
                Assert.Equal(2, loaded);
            }
        }
        finally
        {
            Piranha.App.Hooks.Comments.Clear();
        }
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task VerifiedSaveUpdatesCommentCountOnlyWhenApproved(bool approve, int expectedIncrease)
    {
        using (var api = CreateApi())
        {
            using (var config = new Piranha.Config(api))
            {
                config.CommentsApprove = approve;
            }

            var count = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;

            await api.Posts.SaveCommentAndVerifyAsync(BLOGPOST_ID, NewComment());

            var newCount = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;

            Assert.Equal(count + expectedIncrease, newCount);
        }
    }
}
