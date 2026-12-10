/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Piranha.Data.EF.SQLite;
using Xunit;
using Piranha.AttributeBuilder;
using Piranha.Models;

namespace Piranha.Tests.Services;

[Collection("Integration tests")]
public class PostExpiryTests : BaseTestsAsync
{
    private readonly Guid SITE_ID = Guid.NewGuid();
    private readonly Guid BLOG_ID = Guid.NewGuid();

    [PageType(Title = "Expiry blog page")]
    public class ExpiryBlogPage : Models.Page<ExpiryBlogPage> { }

    [PostType(Title = "Expiry PostType")]
    public class ExpiryPost : Models.Post<ExpiryPost> { }

    public override async Task InitializeAsync()
    {
        _services = CreateServiceCollection().BuildServiceProvider();

        using (var api = CreateApi())
        {
            Piranha.App.Init(api);

            new ContentTypeBuilder(api)
                .AddType(typeof(ExpiryBlogPage))
                .AddType(typeof(ExpiryPost))
                .Build();

            await api.Sites.SaveAsync(new Site
            {
                Id = SITE_ID,
                Title = "Expiry Site",
                InternalId = "ExpirySite",
                IsDefault = true
            });

            var page = await ExpiryBlogPage.CreateAsync(api);
            page.Id = BLOG_ID;
            page.SiteId = SITE_ID;
            page.Title = "Expiry blog";
            await api.Pages.SaveAsync(page);
        }
    }

    public override async Task DisposeAsync()
    {
        using (var api = CreateApi())
        {
            foreach (var post in await api.Posts.GetAllAsync(BLOG_ID))
            {
                await api.Posts.DeleteAsync(post);
            }
            foreach (var t in await api.PostTypes.GetAllAsync())
            {
                await api.PostTypes.DeleteAsync(t);
            }
            await api.Pages.DeleteAsync(BLOG_ID);
            foreach (var t in await api.PageTypes.GetAllAsync())
            {
                await api.PageTypes.DeleteAsync(t);
            }
            await api.Sites.DeleteAsync(SITE_ID);
        }
    }

    private async Task<Guid> SaveAsync(DateTime? published, DateTime? expires)
    {
        using (var api = CreateApi())
        {
            var post = await ExpiryPost.CreateAsync(api);
            post.Id = Guid.NewGuid();
            post.BlogId = BLOG_ID;
            post.Title = "Expiry " + post.Id;
            post.Category = new Taxonomy { Title = "General" };
            post.Published = published;
            post.Expires = expires;
            await api.Posts.SaveAsync(post);
            return post.Id;
        }
    }

    // A new service provider means a new memory cache, so the post is read from the database.
    private async Task<PostBase> ReloadAsync(Guid id)
    {
        _services = CreateServiceCollection().BuildServiceProvider();
        using (var api = CreateApi())
        {
            return await api.Posts.GetByIdAsync<PostBase>(id);
        }
    }

    [Fact]
    public async Task PostWithoutExpiryIsNotExpiredAndStaysPublished()
    {
        var id = await SaveAsync(DateTime.Now.AddDays(-1), null);

        var post = await ReloadAsync(id);

        Assert.Null(post.Expires);
        Assert.False(post.IsExpired);
        Assert.True(post.IsPublished);
    }

    [Fact]
    public async Task ExpiryRoundTripsUnchangedWithMillisecondPrecision()
    {
        var expires = new DateTime(2031, 12, 24, 18, 30, 15, 123);
        var id = await SaveAsync(new DateTime(2031, 12, 1, 9, 0, 0), expires);

        var post = await ReloadAsync(id);

        Assert.Equal(expires, post.Expires);
        Assert.False(post.IsExpired);
    }

    [Fact]
    public void IsExpiredIsTrueAtAndAfterTheExpiryMoment()
    {
        var post = new ExpiryPost();

        post.Expires = DateTime.Now.AddMinutes(1);
        Assert.False(post.IsExpired);

        post.Expires = DateTime.Now.AddSeconds(-1);
        Assert.True(post.IsExpired);

        post.Expires = null;
        Assert.False(post.IsExpired);
    }

    [Fact]
    public async Task UpgradingAnExistingDatabaseKeepsPostsAndGivesThemNoExpiry()
    {
        var file = Path.Combine(Path.GetTempPath(), "piranha.expiry-upgrade." + Guid.NewGuid() + ".db");
        var options = new DbContextOptionsBuilder<SQLiteDb>().UseSqlite("Filename=" + file).Options;
        var id = Guid.NewGuid().ToString().ToUpperInvariant();

        try
        {
            using (var db = new SQLiteDb(options))
            {
                var migrator = db.GetService<IMigrator>();
                var migrations = db.Database.GetMigrations().ToList();
                var index = migrations.FindIndex(m => m.EndsWith("_AddPostExpires"));
                Assert.True(index > 0, "AddPostExpires migration not found");

                // The schema as an existing installation has it, before this feature
                await migrator.MigrateAsync(migrations[index - 1]);
                var conn = db.Database.GetDbConnection();
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info('Piranha_Posts')";
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        Assert.NotEqual("Expires", r.GetString(1));
                    }
                }

                // Insert a post as the old schema allows, parent rows are not needed
                var columns = new List<(string Name, string Type)>();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info('Piranha_Posts')";
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        if (r.GetInt32(3) == 1 && r.IsDBNull(4))
                        {
                            columns.Add((r.GetString(1), r.GetString(2)));
                        }
                    }
                }
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA foreign_keys = OFF";
                    await cmd.ExecuteNonQueryAsync();
                }
                using (var cmd = conn.CreateCommand())
                {
                    string Value(string name, string type) =>
                        name == "Id" ? "'" + id + "'" :
                        type.ToUpperInvariant() == "INTEGER" ? "0" :
                        name == "Created" || name == "LastModified" ? "'2020-01-01 00:00:00'" :
                        name.EndsWith("Id") ? "'" + Guid.NewGuid() + "'" :
                        "'upgrade-test'";
                    cmd.CommandText = "INSERT INTO Piranha_Posts (" + string.Join(",", columns.Select(c => c.Name)) +
                        ") VALUES (" + string.Join(",", columns.Select(c => Value(c.Name, c.Type))) + ")";
                    await cmd.ExecuteNonQueryAsync();
                }

                // Upgrade to the latest schema
                await migrator.MigrateAsync();
                Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            }

            using (var db = new SQLiteDb(options))
            {
                var post = await db.Posts.SingleAsync(p => p.Id == Guid.Parse(id));
                Assert.Null(post.Expires);

                var expires = new DateTime(2031, 12, 24, 18, 30, 15, 123);
                post.Expires = expires;
                await db.SaveChangesAsync();
            }

            using (var db = new SQLiteDb(options))
            {
                var post = await db.Posts.SingleAsync(p => p.Id == Guid.Parse(id));
                Assert.Equal(new DateTime(2031, 12, 24, 18, 30, 15, 123), post.Expires);
            }
        }
        finally
        {
            SqliteConnectionCleanup();
            File.Delete(file);
        }
    }

    private static void SqliteConnectionCleanup()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    }
}
