using System;
using SFA.DAS.CommitmentsV2.Api.Client;
using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Controllers;
using SFA.DAS.ProviderCommitments.Web.Models.Apprentice;
using SFA.DAS.ProviderCommitments.Web.RouteValues;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Controllers.ApprenticesControllerTests;

public class WhenPostingAllChangeHistory
{
    private WhenPostingAllChangeHistoryFixture _fixture;

    [SetUp]
    public void Arrange() => _fixture = new WhenPostingAllChangeHistoryFixture();

    [Test]
    public async Task ThenGeneratesCacheKeyWhenNotProvided()
    {
        _fixture.WithCacheKey(null);

        await _fixture.PostAllChangeHistory();

        _fixture.VerifyCacheKeyGenerated();
    }

    [Test]
    public async Task ThenKeepsExistingCacheKeyWhenCacheEntryExists()
    {
        var cacheKey = Guid.NewGuid();
        _fixture.WithCacheKey(cacheKey).WithCacheEntry(cacheKey);

        await _fixture.PostAllChangeHistory();

        _fixture.VerifyCacheKey(cacheKey);
    }

    [Test]
    public async Task ThenGeneratesNewCacheKeyWhenCacheEntryExpired()
    {
        var cacheKey = Guid.NewGuid();
        _fixture.WithCacheKey(cacheKey);

        await _fixture.PostAllChangeHistory();

        _fixture.VerifyCacheKeyGenerated();
        _fixture.VerifyCacheKeyNotEqualTo(cacheKey);
    }

    [Test]
    public async Task ThenSavesFiltersToCache()
    {
        await _fixture.PostAllChangeHistory();

        _fixture.VerifyFiltersSavedToCache();
    }

    [Test]
    public async Task ThenRedirectsToChangeHistoryFirstPage()
    {
        var result = await _fixture.PostAllChangeHistoryResult();

        _fixture.VerifyRedirect(result);
    }
}

public class WhenPostingAllChangeHistoryFixture
{
    private static readonly TimeSpan ExpectedCacheDuration = TimeSpan.FromMinutes(30);

    private readonly ApprenticeController _controller;
    private readonly Mock<ICacheStorageService> _cacheStorageMock;
    private readonly GetAllChangeHistoryListViewModel _model;

    public WhenPostingAllChangeHistoryFixture()
    {
        var fixture = new Fixture();

        _model = fixture.Create<GetAllChangeHistoryListViewModel>();

        _cacheStorageMock = new Mock<ICacheStorageService>();

        _controller = new ApprenticeController(Mock.Of<IModelMapper>(),
            Mock.Of<Interfaces.ICookieStorageService<IndexRequest>>(),
            Mock.Of<ICommitmentsApiClient>(),
            Mock.Of<IOuterApiService>(),
            _cacheStorageMock.Object);
    }

    public WhenPostingAllChangeHistoryFixture WithCacheKey(Guid? cacheKey)
    {
        _model.CacheKey = cacheKey;
        return this;
    }

    public WhenPostingAllChangeHistoryFixture WithCacheEntry(Guid cacheKey)
    {
        _cacheStorageMock
            .Setup(x => x.SafeRetrieveFromCache<GetAllChangeHistoryListCache>(cacheKey.ToString()))
            .ReturnsAsync(new GetAllChangeHistoryListCache { CacheKey = cacheKey });
        return this;
    }

    public Task<IActionResult> PostAllChangeHistoryResult() => _controller.PostAllChangeHistory(_model);

    public async Task PostAllChangeHistory() => await PostAllChangeHistoryResult();

    public void VerifyCacheKeyGenerated()
    {
        _model.CacheKey.Should().NotBeNull();
        _model.CacheKey.Should().NotBe(Guid.Empty);

        _cacheStorageMock.Verify(x => x.SaveToCache(_model.CacheKey.ToString(), It.IsAny<GetAllChangeHistoryListCache>(), ExpectedCacheDuration), Times.Once);
    }

    public void VerifyCacheKey(Guid cacheKey)
    {
        _model.CacheKey.Should().Be(cacheKey);

        _cacheStorageMock.Verify(x => x.SaveToCache(cacheKey.ToString(), It.Is<GetAllChangeHistoryListCache>(c => c.CacheKey == cacheKey), ExpectedCacheDuration), Times.Once);
    }

    public void VerifyCacheKeyNotEqualTo(Guid previousCacheKey)
    {
        _model.CacheKey.Should().NotBe(previousCacheKey);
    }

    public void VerifyFiltersSavedToCache()
    {
        _cacheStorageMock.Verify(x => x.SaveToCache(
            _model.CacheKey.ToString(),
            It.Is<GetAllChangeHistoryListCache>(c =>
                c.SearchTerm == _model.SearchTerm &&
                c.ByAccountId == _model.ByAccountId &&
                c.ByChangeType == _model.ByChangeType &&
                c.CacheKey == _model.CacheKey),
            ExpectedCacheDuration), Times.Once);
    }

    public void VerifyRedirect(IActionResult result)
    {
        var redirect = result.Should().BeOfType<RedirectToRouteResult>().Subject;

        redirect.RouteName.Should().Be(RouteNames.ApprenticesChangeHistory);
        redirect.RouteValues["ProviderId"].Should().Be(_model.ProviderId);
        redirect.RouteValues["CacheKey"].Should().Be(_model.CacheKey);
        redirect.RouteValues["PageNumber"].Should().Be(1);
    }
}