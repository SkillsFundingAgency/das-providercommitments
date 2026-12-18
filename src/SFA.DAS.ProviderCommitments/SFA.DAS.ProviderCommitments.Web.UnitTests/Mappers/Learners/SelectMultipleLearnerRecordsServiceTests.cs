using System.Linq;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Learners;

[TestFixture]
public class SelectMultipleLearnerRecordsServiceTests
{
    private Mock<IOuterApiService> _outerApiService;
    private SelectMultipleLearnerRecordsService _service;

    private SelectMultipleLearnerRecordsCacheItem _cacheItem;
    private GetLearnerDetailsForProviderResponse _apiResponse;
    private SelectLearnersRequest _capturedRequest;
    private long _capturedProviderId;

    [SetUp]
    public void Setup()
    {
        var fixture = new Fixture();

        _cacheItem = fixture.Build<SelectMultipleLearnerRecordsCacheItem>()
            .With(x => x.StartMonth, "1")
            .With(x => x.StartYear, "2025")
            .With(x => x.CourseCode, "12")
            .With(x => x.OnlyShowLearnersLinkedToEmployer, false)
            .Create();
        _cacheItem.SelectedLearners = [];

        _apiResponse = fixture.Create<GetLearnerDetailsForProviderResponse>();

        _capturedRequest = null;
        _capturedProviderId = 0;

        _outerApiService = new Mock<IOuterApiService>();
        _outerApiService
            .Setup(x => x.GetLearnerDetailsForProvider(It.IsAny<long>(), It.IsAny<SelectLearnersRequest>()))
            .Callback<long, SelectLearnersRequest>((providerId, request) =>
            {
                _capturedProviderId = providerId;
                _capturedRequest = request;
            })
            .ReturnsAsync(_apiResponse);

        _service = new SelectMultipleLearnerRecordsService(_outerApiService.Object);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_ReturnsResponseFromOuterApi()
    {
        var result = await _service.GetLearnerDetailsForPage(_cacheItem, 2);

        result.Should().BeSameAs(_apiResponse);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_CallsOuterApiWithCacheItemProviderId()
    {
        await _service.GetLearnerDetailsForPage(_cacheItem, 2);

        _capturedProviderId.Should().Be(_cacheItem.ProviderId);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_MapsCacheItemFieldsToRequest()
    {
        await _service.GetLearnerDetailsForPage(_cacheItem, 2);

        _capturedRequest.AccountLegalEntityId.Should().Be(_cacheItem.AccountLegalEntityId);
        _capturedRequest.CohortId.Should().Be(_cacheItem.CohortId);
        _capturedRequest.SearchTerm.Should().Be(_cacheItem.SearchTerm);
        _capturedRequest.SortColumn.Should().Be(_cacheItem.SortField);
        _capturedRequest.SortDescending.Should().Be(_cacheItem.SortDescending);
        _capturedRequest.StartYear.Should().Be(2025);
        _capturedRequest.CourseCode.Should().Be(_cacheItem.CourseCode);
        _capturedRequest.LearningType.Should().Be(_cacheItem.LearningType);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_UsesPageParameter()
    {
        await _service.GetLearnerDetailsForPage(_cacheItem, 3);

        _capturedRequest.Page.Should().Be(3);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_ParsesStartMonth()
    {
        _cacheItem.StartMonth = "7";

        await _service.GetLearnerDetailsForPage(_cacheItem, 1);

        _capturedRequest.StartMonth.Should().Be(7);
    }

    [Test]
    public async Task GetLearnerDetailsForPage_WhenStartMonthIsNotNumeric_SetsStartMonthToNull()
    {
        _cacheItem.StartMonth = "not-a-month";

        await _service.GetLearnerDetailsForPage(_cacheItem, 1);

        _capturedRequest.StartMonth.Should().BeNull();
    }

    [Test]
    public async Task GetLearnerDetailsForPage_ExcludesAlreadySelectedUlns()
    {
        _cacheItem.SelectedLearners =
        [
            new LearnerSummary { Id = 1, Uln = 1111111111 },
            new LearnerSummary { Id = 2, Uln = 2222222222 }
        ];

        await _service.GetLearnerDetailsForPage(_cacheItem, 1);

        _capturedRequest.ExcludeUlns.Should().BeEquivalentTo(_cacheItem.SelectedLearners.Select(x => x.Uln));
    }

    [Test]
    public async Task GetLearnerDetailsForPage_WhenNotLinkedToEmployer_SetsAgreementIdToEmptyString()
    {
        _cacheItem.OnlyShowLearnersLinkedToEmployer = false;
        _cacheItem.EmployerAccountLegalEntityPublicHashedId = "ABC123";

        await _service.GetLearnerDetailsForPage(_cacheItem, 1);

        _capturedRequest.AgreementId.Should().Be("");
    }

    [Test]
    public async Task GetLearnerDetailsForPage_WhenLinkedToEmployer_SetsAgreementIdToHashedId()
    {
        _cacheItem.OnlyShowLearnersLinkedToEmployer = true;
        _cacheItem.EmployerAccountLegalEntityPublicHashedId = "ABC123";

        await _service.GetLearnerDetailsForPage(_cacheItem, 1);

        _capturedRequest.AgreementId.Should().Be("ABC123");
    }
}