/*
 * Copyright (c) .NET Foundation and Contributors
 *
 * This software may be modified and distributed under the terms
 * of the MIT license. See the LICENSE file for details.
 *
 * https://github.com/piranhacms/piranha.core
 *
 */

using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Piranha.AttributeBuilder;
using Piranha.Data.EF.SQLite;
using Piranha.Manager.Controllers;
using Piranha.Manager.Localization;
using Piranha.Manager.Models;
using Piranha.Manager.Services;
using Piranha.Models;
using Piranha.Services;
using Xunit;

namespace Piranha.Manager.Tests;

public class PostExpiryManagerTests : IAsyncLifetime
{
    private const string ExpiryMessage = "The expiry date must be after the published date";

    [PageType(Title = "Expiry blog page")]
    public class ExpiryBlogPage : Piranha.Models.Page<ExpiryBlogPage> { }

    [PostType(Title = "Expiry post")]
    public class ExpiryPost : Piranha.Models.Post<ExpiryPost> { }

    private class NoopClientProxy : IClientProxy
    {
        public Task SendCoreAsync(string method, object[] args, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private class NoopHubClients : IHubClients
    {
        private readonly IClientProxy _proxy = new NoopClientProxy();
        public IClientProxy All => _proxy;
        public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => _proxy;
        public IClientProxy Client(string connectionId) => _proxy;
        public IClientProxy Clients(IReadOnlyList<string> connectionIds) => _proxy;
        public IClientProxy Group(string groupName) => _proxy;
        public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => _proxy;
        public IClientProxy Groups(IReadOnlyList<string> groupNames) => _proxy;
        public IClientProxy User(string userId) => _proxy;
        public IClientProxy Users(IReadOnlyList<string> userIds) => _proxy;
    }

    private class NoopHubContext : IHubContext<Hubs.PreviewHub>
    {
        public IHubClients Clients { get; } = new NoopHubClients();
        public IGroupManager Groups => null;
    }

    private readonly Guid _siteId = Guid.NewGuid();
    private readonly Guid _blogId = Guid.NewGuid();
    private readonly string _dbFile = "./piranha.manager.expiry.db";
    private ServiceProvider _services;
    private IServiceScope _scope;
    private IApi _api;
    private PostService _service;
    private PostApiController _controller;

    public async Task InitializeAsync()
    {
        _services = new ServiceCollection()
            .AddPiranhaEF<SQLiteDb>(db => db.UseSqlite($"Filename={_dbFile}"))
            .AddPiranha()
            .AddMemoryCache()
            .AddDistributedMemoryCache()
            .AddPiranhaFileStorage()
            .AddLogging()
            .AddLocalization()
            .AddScoped<ManagerLocalizer>()
            .BuildServiceProvider();
        _scope = _services.CreateScope();
        _api = _scope.ServiceProvider.GetRequiredService<IApi>();

        Piranha.App.Init(_api);

        new ContentTypeBuilder(_api)
            .AddType(typeof(ExpiryBlogPage))
            .AddType(typeof(ExpiryPost))
            .Build();

        await _api.Sites.SaveAsync(new Piranha.Models.Site
        {
            Id = _siteId,
            Title = "Expiry site",
            InternalId = "ExpirySite" + _siteId.ToString("N"),
            IsDefault = false
        });

        var blog = await ExpiryBlogPage.CreateAsync(_api);
        blog.Id = _blogId;
        blog.SiteId = _siteId;
        blog.Title = "Expiry blog";
        await _api.Pages.SaveAsync(blog);

        _service = new PostService(_api, _scope.ServiceProvider.GetRequiredService<IContentFactory>());
        _controller = new PostApiController(_service, _api,
            _scope.ServiceProvider.GetRequiredService<ManagerLocalizer>(), new NoopHubContext());
    }

    public async Task DisposeAsync()
    {
        // The EF context migrates once per process, so the database file is shared: clean up our own rows
        foreach (var post in await _api.Posts.GetAllAsync(_blogId))
        {
            await _api.Posts.DeleteAsync(post);
        }
        await _api.Pages.DeleteAsync(_blogId);
        await _api.Sites.DeleteAsync(_siteId);

        _scope.Dispose();
        _services.Dispose();
    }

    private async Task<PostEditModel> NewModel(string title, string published, string expires)
    {
        var model = await _service.Create(_blogId, "ExpiryPost");
        model.Title = title;
        model.SelectedCategory = "News";
        model.Published = published;
        model.Expires = expires;
        return model;
    }

    private async Task<PostEditModel> SaveNew(string title, string published, string expires)
    {
        var model = await NewModel(title, published, expires);
        await _service.Save(model, false);
        return model;
    }

    private async Task<PostListModel.PostItem> Row(Guid id)
    {
        var list = await _service.GetList(_blogId);
        return list.Posts.Single(p => p.Id == id.ToString());
    }

    [Fact]
    public async Task ExpiresRoundTripsThroughSaveAndGet()
    {
        var saved = await SaveNew("Round trip", "2026-12-01 09:00", "2026-12-24 18:00");

        var loaded = await _service.GetById(saved.Id);

        Assert.Equal("2026-12-01 09:00", loaded.Published);
        Assert.Equal("2026-12-24 18:00", loaded.Expires);
    }

    [Fact]
    public async Task EmptyExpiresIsStoredAsNull()
    {
        var saved = await SaveNew("No expiry", "2026-12-01 09:00", "");

        var post = await _api.Posts.GetByIdAsync(saved.Id);
        var loaded = await _service.GetById(saved.Id);

        Assert.Null(post.Expires);
        Assert.Null(loaded.Expires);
        Assert.False(loaded.IsExpired);
    }

    [Fact]
    public async Task ExpiryNotAfterPublishedReturnsErrorAndStoresNothing()
    {
        var model = await NewModel("Bad expiry", "2026-12-01 09:00", "2026-12-01 09:00");

        var result = await _controller.Save(model);

        Assert.Equal(StatusMessage.Error, result.Status.Type);
        Assert.Equal(ExpiryMessage, result.Status.Body);
        Assert.Null(await _api.Posts.GetByIdAsync(model.Id));
    }

    [Fact]
    public async Task ExpiryBeforePublishedOnExistingPostKeepsStoredExpiry()
    {
        var saved = await SaveNew("Existing", "2026-12-01 09:00", "2026-12-24 18:00");

        saved.Expires = "2026-12-01 08:59";
        var result = await _controller.Save(saved);

        Assert.Equal(StatusMessage.Error, result.Status.Type);
        Assert.Equal(ExpiryMessage, result.Status.Body);
        Assert.Equal("2026-12-24 18:00", (await _service.GetById(saved.Id)).Expires);
    }

    [Fact]
    public async Task ListMarksExpiredPostAndStillListsIt()
    {
        var now = DateTime.Now;
        var expired = await SaveNew("Expired post", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"));
        var live = await SaveNew("Live post", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), now.AddDays(30).ToString("yyyy-MM-dd HH:mm"));
        var none = await SaveNew("Plain post", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), null);

        var list = await _service.GetList(_blogId);

        Assert.Equal(3, list.Posts.Count);
        var expiredRow = list.Posts.Single(p => p.Id == expired.Id.ToString());
        Assert.True(expiredRow.isExpired);
        Assert.Equal("published", expiredRow.Status);
        Assert.False(list.Posts.Single(p => p.Id == live.Id.ToString()).isExpired);
        Assert.False(list.Posts.Single(p => p.Id == none.Id.ToString()).isExpired);
    }

    [Fact]
    public async Task UnpublishedPostWithExpiryIsNotMarkedExpired()
    {
        var now = DateTime.Now;
        var saved = await SaveNew("Unpublished", null, now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"));

        var row = await Row(saved.Id);
        var loaded = await _service.GetById(saved.Id);

        Assert.Equal("unpublished", row.Status);
        Assert.False(row.isExpired);
        Assert.False(loaded.IsExpired);
        Assert.Equal(now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"), loaded.Expires);
    }

    [Fact]
    public async Task ExpiredPostCanBeOpened()
    {
        var now = DateTime.Now;
        var expires = now.AddDays(-1).ToString("yyyy-MM-dd HH:mm");
        var saved = await SaveNew("Open me", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), expires);

        var loaded = await _service.GetById(saved.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Open me", loaded.Title);
        Assert.Equal(expires, loaded.Expires);
        Assert.True(loaded.IsExpired);
        Assert.Equal("published", loaded.State);
    }

    [Fact]
    public async Task MovingExpiryToFutureClearsExpiredMarker()
    {
        var now = DateTime.Now;
        var saved = await SaveNew("Revive", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"));
        Assert.True((await Row(saved.Id)).isExpired);

        var model = await _service.GetById(saved.Id);
        model.Expires = now.AddDays(5).ToString("yyyy-MM-dd HH:mm");
        var result = await _controller.Save(model);

        Assert.NotEqual(StatusMessage.Error, result.Status?.Type);
        var row = await Row(saved.Id);
        Assert.False(row.isExpired);
        Assert.False((await _service.GetById(saved.Id)).IsExpired);
        Assert.Equal(now.AddDays(5).ToString("yyyy-MM-dd HH:mm"), (await _service.GetById(saved.Id)).Expires);
    }

    [Fact]
    public async Task ClearingExpiryClearsExpiredMarker()
    {
        var now = DateTime.Now;
        var saved = await SaveNew("Clear", now.AddDays(-10).ToString("yyyy-MM-dd HH:mm"), now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"));
        Assert.True((await Row(saved.Id)).isExpired);

        var model = await _service.GetById(saved.Id);
        model.Expires = "";
        await _service.Save(model, false);

        Assert.False((await Row(saved.Id)).isExpired);
        Assert.Null((await _service.GetById(saved.Id)).Expires);
    }
}
