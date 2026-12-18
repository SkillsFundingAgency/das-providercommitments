using System.Linq;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Mappers.Learners;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Learners;

[TestFixture]
public class SelectMultipleLearnerRecordsAddAllRequestMapperTests
{
    private Mock<ICacheStorageService> _cacheStorage;
    private Mock<ISelectMultipleLearnerRecordsService> _learnerRecordsService;
    private SelectMultipleLearnerRecordsAddAllRequestMapper _mapper;

    private SelectMultipleLearnerRecordsAddAllRequest _source;
    private SelectMultipleLearnerRecordsCacheItem _cacheItem;
    private GetLearnerDetailsForProviderResponse _apiResponse;

    [SetUp]
    public void Setup()
    {
        var fixture = new Fixture();

        _source = fixture.Create<SelectMultipleLearnerRecordsAddAllRequest>();

        _cacheItem = fixture.Build<SelectMultipleLearnerRecordsCacheItem>()
            .With(x => x.StartMonth, "1")
            .With(x => x.StartYear, "2025")
            .With(x => x.CourseCode, "12")
            .Create();
        _cacheItem.SelectedLearners = [];

        _apiResponse = fixture.Create<GetLearnerDetailsForProviderResponse>();
        foreach (var learner in _apiResponse.Learners)
        {
            learner.LearningType = "Apprenticeship";
        }

        _cacheStorage = new Mock<ICacheStorageService>();
        _cacheStorage
            .Setup(x => x.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(_source.CacheKey.Value))
            .ReturnsAsync(_cacheItem);

        _cacheStorage
            .Setup(x => x.SaveToCache(_cacheItem.Key.ToString(), _cacheItem, 1))
            .Returns(Task.CompletedTask);

        _learnerRecordsService = new Mock<ISelectMultipleLearnerRecordsService>();
        _learnerRecordsService
            .Setup(x => x.GetLearnerDetailsForPage(_cacheItem, _source.Page))
            .ReturnsAsync(_apiResponse);

        _mapper = new SelectMultipleLearnerRecordsAddAllRequestMapper(_cacheStorage.Object, _learnerRecordsService.Object);
    }

    [Test]
    public async Task Map_WhenNoLearnersAreSelected_AddsAllPageLearners_SavesToCache_AndReturnsRequestForPage1()
    {
        var result = await _mapper.Map(_source);

        _cacheItem.SelectedLearners.Select(x => x.Id).Should().BeEquivalentTo(_apiResponse.Learners.Select(x => x.Id));

        _cacheStorage.Verify(x =>
            x.SaveToCache(_cacheItem.Key.ToString(), _cacheItem, 1),
            Times.Once);

        result.ProviderId.Should().Be(_cacheItem.ProviderId);
        result.CacheKey.Should().Be(_source.CacheKey);
        result.Page.Should().Be(1);
    }

    [Test]
    public async Task Map_WhenSomePageLearnersAreAlreadySelected_OnlyAddsMissingLearners()
    {
        var alreadySelected = _apiResponse.Learners.First();
        _cacheItem.SelectedLearners.Add(new LearnerSummary { Id = alreadySelected.Id });

        await _mapper.Map(_source);

        _cacheItem.SelectedLearners.Select(x => x.Id).Should().BeEquivalentTo(_apiResponse.Learners.Select(x => x.Id));
        _cacheItem.SelectedLearners.Count(x => x.Id == alreadySelected.Id).Should().Be(1);
    }

    [Test]
    public async Task Map_WhenAllPageLearnersAreAlreadySelected_DoesNotAddDuplicates()
    {
        _cacheItem.SelectedLearners.AddRange(_apiResponse.Learners.Select(x => new LearnerSummary { Id = x.Id }));

        await _mapper.Map(_source);

        _cacheItem.SelectedLearners.Should().HaveCount(_apiResponse.Learners.Count);
    }

    [Test]
    public async Task Map_RetrievesCacheItemUsingCacheKey()
    {
        await _mapper.Map(_source);

        _cacheStorage.Verify(x =>
            x.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(_source.CacheKey.Value),
            Times.Once);
    }

    [Test]
    public async Task Map_CallsGetLearnerDetailsForPageWithCacheItemAndSourcePage()
    {
        await _mapper.Map(_source);

        _learnerRecordsService.Verify(x =>
            x.GetLearnerDetailsForPage(_cacheItem, _source.Page),
            Times.Once);
    }
}