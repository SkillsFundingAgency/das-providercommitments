using System;
using System.Collections.Generic;
using SFA.DAS.Encoding;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Cohorts;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Mappers.Learners;
using SFA.DAS.ProviderCommitments.Web.Models.Learners;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;
using ApiEmployerType = SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Responses.ApprenticeshipEmployerType;
using CommonEmployerType = SFA.DAS.Common.Domain.Types.ApprenticeshipEmployerType;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Learners;

[TestFixture]
public class SelectMultipleLearnerRecordsAddToExistingCohortMapperTests
{
    private const string CohortReference = "COHORT";
    private const string AccountLegalEntityHashedId = "ALE123";
    private const long CohortId = 111;
    private const long AccountLegalEntityId = 222;

    private Mock<ICacheStorageService> _cacheStorage;
    private Mock<IEncodingService> _encodingService;
    private Mock<IOuterApiClient> _outerApiClient;
    private SelectMultipleLearnerRecordsAddToExistingCohortRequest _request;
    private GetCohortDetailsResponse _cohortDetails;
    private SelectMultipleLearnerRecordsCacheItem _savedCacheItem;
    private SelectMultipleLearnerRecordsAddToExistingCohortMapper _mapper;

    [SetUp]
    public void Setup()
    {
        _request = new SelectMultipleLearnerRecordsAddToExistingCohortRequest
        {
            ProviderId = 10005760,
            CohortReference = CohortReference,
            AccountLegalEntityHashedId = AccountLegalEntityHashedId,
            UseLearnerData = true
        };

        _cohortDetails = new GetCohortDetailsResponse
        {
            AccountId = 333,
            LegalEntityName = "Employer Ltd",
            LevyStatus = ApiEmployerType.Levy,
            TransferSenderId = 444,
            DraftApprenticeships = new List<DraftApprenticeshipDto>()
        };

        _encodingService = new Mock<IEncodingService>();
        SetupTryDecode(CohortReference, EncodingType.CohortReference, CohortId, true);
        SetupTryDecode(AccountLegalEntityHashedId, EncodingType.PublicAccountLegalEntityId, AccountLegalEntityId, true);

        _outerApiClient = new Mock<IOuterApiClient>();
        _outerApiClient
            .Setup(x => x.Get<GetCohortDetailsResponse>(It.Is<GetCohortDetailsRequest>(r => r.ProviderId == _request.ProviderId && r.CohortId == CohortId)))
            .ReturnsAsync(() => _cohortDetails);

        _cacheStorage = new Mock<ICacheStorageService>();
        _cacheStorage
            .Setup(x => x.SaveToCache(It.IsAny<string>(), It.IsAny<SelectMultipleLearnerRecordsCacheItem>(), 1))
            .Callback<string, SelectMultipleLearnerRecordsCacheItem, int>((_, item, _) => _savedCacheItem = item)
            .Returns(Task.CompletedTask);

        _mapper = new SelectMultipleLearnerRecordsAddToExistingCohortMapper(_cacheStorage.Object, _encodingService.Object, _outerApiClient.Object);
    }

    [Test]
    public async Task Then_The_Cache_Item_Is_Populated_From_The_Request_And_Cohort()
    {
        await _mapper.Map(_request);

        _savedCacheItem.Should().NotBeNull();
        _savedCacheItem.ProviderId.Should().Be(_request.ProviderId);
        _savedCacheItem.CohortId.Should().Be(CohortId);
        _savedCacheItem.CohortReference.Should().Be(CohortReference);
        _savedCacheItem.EmployerAccountLegalEntityPublicHashedId.Should().Be(AccountLegalEntityHashedId);
        _savedCacheItem.AccountLegalEntityId.Should().Be(AccountLegalEntityId);
        _savedCacheItem.UseLearnerData.Should().BeTrue();
        _savedCacheItem.EmployerAccountName.Should().Be(_cohortDetails.LegalEntityName);
        _savedCacheItem.AccountId.Should().Be(_cohortDetails.AccountId);
        _savedCacheItem.TransferSenderAccountId.Should().Be(_cohortDetails.TransferSenderId);
        _savedCacheItem.LevyStatus.Should().Be(CommonEmployerType.Levy);
    }

    [Test]
    public async Task Then_The_Returned_Request_Contains_The_Provider_And_Cache_Key()
    {
        var result = await _mapper.Map(_request);

        result.ProviderId.Should().Be(_request.ProviderId);
        result.CacheKey.Should().Be(_savedCacheItem.CacheKey);
    }

    [Test]
    public async Task Then_The_Cache_Item_Is_Saved_With_Its_Key_For_One_Hour()
    {
        await _mapper.Map(_request);

        _cacheStorage.Verify(x => x.SaveToCache(_savedCacheItem.Key.ToString(), _savedCacheItem, 1), Times.Once);
    }

    [Test]
    public async Task Then_NonLevy_Status_Is_Mapped()
    {
        _cohortDetails.LevyStatus = ApiEmployerType.NonLevy;

        await _mapper.Map(_request);

        _savedCacheItem.LevyStatus.Should().Be(CommonEmployerType.NonLevy);
    }

    [Test]
    public async Task Then_TransferSenderAccountId_Is_Null_When_Cohort_Is_Not_Funded_By_Transfer()
    {
        _cohortDetails.TransferSenderId = null;

        await _mapper.Map(_request);

        _savedCacheItem.TransferSenderAccountId.Should().BeNull();
    }

    [Test]
    public async Task Then_LearnersInCohortCount_Is_Cached_And_Includes_Learners_Added_Manually_Without_ULN()
    {
        _cohortDetails.DraftApprenticeships = new List<DraftApprenticeshipDto>
        {
            new() { Uln = "1000000001" },
            new() { Uln = "1000000002" },
            new() { Uln = "" },
            new() { Uln = null },
        };

        await _mapper.Map(_request);

        _savedCacheItem.LearnersInCohortCount.Should().Be(4);
    }

    [Test]
    public async Task Then_LearnersInCohortCount_Is_Zero_When_Cohort_Has_No_Draft_Apprenticeships()
    {
        await _mapper.Map(_request);

        _savedCacheItem.LearnersInCohortCount.Should().Be(0);
    }

    [Test]
    public async Task Then_An_Undecodable_Cohort_Reference_Throws_And_Nothing_Is_Cached()
    {
        SetupTryDecode(CohortReference, EncodingType.CohortReference, 0, false);

        var act = () => _mapper.Map(_request);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _outerApiClient.Verify(x => x.Get<GetCohortDetailsResponse>(It.IsAny<GetCohortDetailsRequest>()), Times.Never);
        _cacheStorage.Verify(x => x.SaveToCache(It.IsAny<string>(), It.IsAny<SelectMultipleLearnerRecordsCacheItem>(), It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task Then_An_Undecodable_AccountLegalEntityHashedId_Throws_And_Nothing_Is_Cached()
    {
        SetupTryDecode(AccountLegalEntityHashedId, EncodingType.PublicAccountLegalEntityId, 0, false);

        var act = () => _mapper.Map(_request);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _outerApiClient.Verify(x => x.Get<GetCohortDetailsResponse>(It.IsAny<GetCohortDetailsRequest>()), Times.Never);
        _cacheStorage.Verify(x => x.SaveToCache(It.IsAny<string>(), It.IsAny<SelectMultipleLearnerRecordsCacheItem>(), It.IsAny<int>()), Times.Never);
    }

    private void SetupTryDecode(string value, EncodingType encodingType, long decoded, bool success)
    {
        _encodingService
            .Setup(x => x.TryDecode(value, encodingType, out decoded))
            .Returns(success);
    }
}
