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
            // Initialize the app so the class does not depend on another test class having done it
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
            blogPost.EnableComments = true;
            blogPost.Published = DateTime.Now;
            await api.Posts.SaveAsync(blogPost);

            var newsPost = await BlogPost.CreateAsync(api);
            newsPost.Id = NEWSPOST_ID;
            newsPost.BlogId = NEWS_ID;
            newsPost.Category = "The Category";
            newsPost.Title = "Welcome To The News";
            newsPost.EnableComments = true;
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
    [InlineData(-10, true, 0, true)]
    [InlineData(-10, true, 30, true)]
    [InlineData(-10, true, 5, false)]
    [InlineData(-10, false, 0, false)]
    [InlineData(null, true, 0, false)]
    [InlineData(10, true, 0, false)]
    [InlineData(10, false, 0, false)]
    public void PostCommentRuleAcceptsComments(int? publishedDaysFromNow, bool enabled, int closeAfterDays, bool expected)
    {
        var post = new BlogPost
        {
            EnableComments = enabled,
            CloseCommentsAfterDays = closeAfterDays,
            Published = publishedDaysFromNow.HasValue ? DateTime.Now.AddDays(publishedDaysFromNow.Value) : null
        };

        Assert.Equal(expected, PostCommentRule.AcceptsComments(post));
    }

    [Fact]
    public void PostCommentRuleRefusesMissingPost()
    {
        Assert.False(PostCommentRule.AcceptsComments(null));
    }

    [Fact]
    public void CommentsNotAcceptedExceptionNamesThePost()
    {
        var id = Guid.NewGuid();

        var ex = new CommentsNotAcceptedException(id);

        Assert.IsAssignableFrom<InvalidOperationException>(ex);
        Assert.Contains(id.ToString(), ex.Message);
    }

    [Fact]
    public async Task ApprovedCommentsPageReturnsApprovedOnlyNewestFirst()
    {
        using (var api = CreateApi())
        {
            await SaveTestComment(api, BLOGPOST_ID, "Alice", Day(1), true);
            await SaveTestComment(api, BLOGPOST_ID, "Cara", Day(3), true);
            await SaveTestComment(api, BLOGPOST_ID, "Bob", Day(2), true);
            await SaveTestComment(api, BLOGPOST_ID, "Held", Day(4), false);
            await SaveTestComment(api, NEWSPOST_ID, "Other post", Day(5), true);

            var page = await GetPostRepository().GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);

            Assert.Equal(3, page.Total);
            Assert.Equal(new[] { "Cara", "Bob", "Alice" }, page.Comments.Select(c => c.Author).ToArray());
            Assert.All(page.Comments, c => Assert.Equal(BLOGPOST_ID, c.ContentId));
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageMapsTheCommentFields()
    {
        using (var api = CreateApi())
        {
            var id = Guid.NewGuid();
            await api.Posts.SaveCommentAsync(BLOGPOST_ID, new PostComment
            {
                Id = id,
                UserId = "user-1",
                Author = "Dana",
                Email = "dana@example.org",
                Url = "https://dana.example.org",
                Body = "A fine post",
                Created = Day(7),
                IsApproved = true
            });

            var page = await GetPostRepository().GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);

            var comment = Assert.Single(page.Comments);
            Assert.IsType<PostComment>(comment);
            Assert.Equal(id, comment.Id);
            Assert.Equal("user-1", comment.UserId);
            Assert.Equal("Dana", comment.Author);
            Assert.Equal("dana@example.org", comment.Email);
            Assert.Equal("https://dana.example.org", comment.Url);
            Assert.Equal("A fine post", comment.Body);
            Assert.Equal(Day(7), comment.Created);
            Assert.True(comment.IsApproved);
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageOrdersEqualCreatedDatesStably()
    {
        using (var api = CreateApi())
        {
            for (var i = 0; i < 3; i++)
            {
                await SaveTestComment(api, BLOGPOST_ID, "Same " + i, Day(1), true);
            }
            var repo = GetPostRepository();

            var all = (await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 10)).Comments.Select(c => c.Id).ToList();
            var again = (await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 10)).Comments.Select(c => c.Id).ToList();
            var first = (await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 2)).Comments.Select(c => c.Id).ToList();
            var second = (await repo.GetApprovedCommentsPage(BLOGPOST_ID, 1, 2)).Comments.Select(c => c.Id).ToList();

            Assert.Equal(3, all.Count);
            Assert.Equal(all, again);
            Assert.Equal(all, first.Concat(second).ToList());
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageCountsAllButReturnsOnlyPageSizeRows()
    {
        using (var api = CreateApi())
        {
            for (var i = 0; i < 25; i++)
            {
                await SaveTestComment(api, BLOGPOST_ID, "Commenter " + i, Day(1).AddHours(i), true);
            }
            var repo = GetPostRepository();

            var first = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);
            var third = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 2, 10);
            var beyond = await repo.GetApprovedCommentsPage(BLOGPOST_ID, 3, 10);

            Assert.Equal(10, first.Comments.Count);
            Assert.Equal(25, first.Total);
            Assert.Equal(5, third.Comments.Count);
            Assert.Equal(25, third.Total);
            Assert.Empty(beyond.Comments);
            Assert.Equal(25, beyond.Total);
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageBeyondAnyOffsetIsEmptyWithTheTotal()
    {
        using (var api = CreateApi())
        {
            await SaveTestComment(api, BLOGPOST_ID, "Alice", Day(1), true);

            var page = await GetPostRepository().GetApprovedCommentsPage(BLOGPOST_ID, int.MaxValue, 100);

            Assert.Empty(page.Comments);
            Assert.Equal(1, page.Total);
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageOfAPostWithoutCommentsIsEmpty()
    {
        var page = await GetPostRepository().GetApprovedCommentsPage(BLOGPOST_ID, 0, 10);

        Assert.Equal(0, page.Total);
        Assert.Empty(page.Comments);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("future")]
    [InlineData("disabled")]
    [InlineData("closed")]
    public async Task VerifiedCommentIsRefusedWhenThePostDoesNotAcceptComments(string state)
    {
        using (var api = CreateApi())
        {
            var postId = await SavePostInState(api, state);
            var hookRuns = 0;
            Piranha.App.Hooks.Comments.RegisterOnValidate(c => hookRuns++);
            try
            {
                var ex = await Assert.ThrowsAsync<CommentsNotAcceptedException>(() =>
                    api.Posts.SaveCommentAndVerifyAsync(postId, NewComment("Visitor")));

                Assert.Equal(postId, ex.PostId);
                Assert.Equal(0, hookRuns);
                Assert.Empty(await api.Posts.GetAllCommentsAsync(postId, false, 0, 100));
            }
            finally
            {
                Piranha.App.Hooks.Comments.Clear();
            }
        }
    }

    [Fact]
    public async Task VerifiedCommentIsSavedWhenThePostAcceptsComments()
    {
        using (var api = CreateApi())
        {
            var postId = await SavePostInState(api, "open");

            await api.Posts.SaveCommentAndVerifyAsync(postId, NewComment("Visitor"));

            Assert.Single(await api.Posts.GetAllCommentsAsync(postId, false, 0, 100));
        }
    }

    [Fact]
    public async Task VerifiedCommentOnAnUnknownPostStillThrowsArgumentException()
    {
        using (var api = CreateApi())
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                api.Posts.SaveCommentAndVerifyAsync(Guid.NewGuid(), NewComment("Visitor")));
        }
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("future")]
    [InlineData("disabled")]
    [InlineData("closed")]
    public async Task ManagerCommentIsSavedWhateverTheStateOfThePost(string state)
    {
        using (var api = CreateApi())
        {
            var postId = await SavePostInState(api, state);

            await api.Posts.SaveCommentAsync(postId, NewComment("Manager"));

            Assert.Single(await api.Posts.GetAllCommentsAsync(postId, false, 0, 100));
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageDefaultsThePageSizeFromTheConfigAndRunsTheLoadHook()
    {
        using (var api = CreateApi())
        {
            int previous;
            using (var config = new Piranha.Config(api))
            {
                previous = config.CommentsPageSize;
                config.CommentsPageSize = 5;
            }
            var loaded = 0;
            Piranha.App.Hooks.Comments.RegisterOnLoad(c => loaded++);
            try
            {
                for (var i = 0; i < 8; i++)
                {
                    await SaveTestComment(api, BLOGPOST_ID, "Commenter " + i, Day(1).AddHours(i), true);
                }

                var page = await api.Posts.GetApprovedCommentsPageAsync(BLOGPOST_ID);

                Assert.Equal(8, page.Total);
                Assert.Equal(5, page.Comments.Count);
                Assert.Equal(5, loaded);
            }
            finally
            {
                Piranha.App.Hooks.Comments.Clear();
                using (var config = new Piranha.Config(api))
                {
                    config.CommentsPageSize = previous;
                }
            }
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageFallsBackToTenWhenNoPageSizeIsConfigured()
    {
        using (var api = CreateApi())
        {
            int previous;
            using (var config = new Piranha.Config(api))
            {
                previous = config.CommentsPageSize;
                config.CommentsPageSize = 0;
            }
            try
            {
                for (var i = 0; i < 12; i++)
                {
                    await SaveTestComment(api, BLOGPOST_ID, "Commenter " + i, Day(1).AddHours(i), true);
                }

                var page = await api.Posts.GetApprovedCommentsPageAsync(BLOGPOST_ID);

                Assert.Equal(12, page.Total);
                Assert.Equal(10, page.Comments.Count);
            }
            finally
            {
                using (var config = new Piranha.Config(api))
                {
                    config.CommentsPageSize = previous;
                }
            }
        }
    }

    [Fact]
    public async Task ApprovedCommentsPageHonoursAnExplicitIndexAndPageSize()
    {
        using (var api = CreateApi())
        {
            for (var i = 0; i < 5; i++)
            {
                await SaveTestComment(api, BLOGPOST_ID, "Commenter " + i, Day(1).AddHours(i), true);
            }

            var page = await api.Posts.GetApprovedCommentsPageAsync(BLOGPOST_ID, 1, 2);

            Assert.Equal(5, page.Total);
            Assert.Equal(new[] { "Commenter 2", "Commenter 1" }, page.Comments.Select(c => c.Author).ToArray());
        }
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task CommentCountMovesOnlyWhenTheVerifiedCommentIsApproved(bool approve, int expectedIncrease)
    {
        using (var api = CreateApi())
        {
            bool previous;
            using (var config = new Piranha.Config(api))
            {
                previous = config.CommentsApprove;
                config.CommentsApprove = approve;
            }
            try
            {
                var before = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;

                await api.Posts.SaveCommentAndVerifyAsync(BLOGPOST_ID, NewComment("Visitor"));

                var after = (await api.Posts.GetByIdAsync(BLOGPOST_ID)).CommentCount;
                var page = await api.Posts.GetApprovedCommentsPageAsync(BLOGPOST_ID, 0, 100);
                Assert.Equal(before + expectedIncrease, after);
                Assert.Equal(after, page.Total);
            }
            finally
            {
                using (var config = new Piranha.Config(api))
                {
                    config.CommentsApprove = previous;
                }
            }
        }
    }

    private static DateTime Day(int day) => new DateTime(2001, 1, day, 12, 0, 0);

    private static PostComment NewComment(string author)
    {
        return new PostComment
        {
            Author = author,
            Email = "commenter@example.org",
            Body = "Comment by " + author
        };
    }

    private async Task<Guid> SavePostInState(IApi api, string state)
    {
        var post = await BlogPost.CreateAsync(api);
        post.Id = Guid.NewGuid();
        post.BlogId = BLOG_ID;
        post.Category = "The Category";
        post.Title = "State post " + post.Id;
        post.EnableComments = state != "disabled";
        post.Published = DateTime.Now.AddDays(-10);
        switch (state)
        {
            case "draft":
                post.Published = null;
                break;
            case "future":
                post.Published = DateTime.Now.AddDays(10);
                break;
            case "closed":
                post.CloseCommentsAfterDays = 5;
                break;
        }
        await api.Posts.SaveAsync(post);
        return post.Id;
    }

    private Piranha.Repositories.IPostRepository GetPostRepository()
    {
        return new Piranha.Repositories.PostRepository(GetDb(),
            new Piranha.Services.ContentServiceFactory(new Piranha.Services.ContentFactory(_services)));
    }

    private static Task SaveTestComment(IApi api, Guid postId, string author, DateTime created, bool approved)
    {
        return api.Posts.SaveCommentAsync(postId, new PostComment
        {
            Author = author,
            Email = "commenter@example.org",
            Body = "Comment by " + author,
            Created = created,
            IsApproved = approved
        });
    }
}
