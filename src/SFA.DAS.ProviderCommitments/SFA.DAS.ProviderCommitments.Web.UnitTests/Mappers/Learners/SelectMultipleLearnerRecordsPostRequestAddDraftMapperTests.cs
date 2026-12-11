using System;
using System.Collections.Generic;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Responses;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Mappers.Learners;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Learners;

[TestFixture]
public class SelectMultipleLearnerRecordsPostRequestAddDraftMapperTests
{
    private Mock<IOuterApiService> _outerApiService;
    private Mock<ICacheStorageService> _cacheStorage;
    private SelectMultipleLearnerRecordsPostRequest _request;
    private SelectMultipleLearnerRecordsCacheItem _cacheItem;
    private SelectMultipleAddDraftApprenticeshipsResult _result;
    private SelectMultipleAddDraftApprenticeshipsApimRequest _sentRequest;
    private SelectMultipleLearnerRecordsPostRequestAddDraftMapper _mapper;

    [SetUp]
    public void Setup()
    {
        _request = new SelectMultipleLearnerRecordsPostRequest { CacheKey = Guid.NewGuid(), ProviderId = 10005760 };

        _cacheItem = new SelectMultipleLearnerRecordsCacheItem(_request.CacheKey.Value)
        {
            ProviderId = 10005760,
            AccountId = 333,
            AccountLegalEntityId = 222,
            EmployerAccountLegalEntityPublicHashedId = "ALE123",
            TransferSenderAccountId = 444,
            CohortId = 111,
            CohortReference = "COHORT",
            SelectedLearners = new List<LearnerSummary> { new() { Id = 1 }, new() { Id = 2 } }
        };

        _result = new SelectMultipleAddDraftApprenticeshipsResult();

        _cacheStorage = new Mock<ICacheStorageService>();
        _cacheStorage.Setup(x => x.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(_request.CacheKey.Value))
            .ReturnsAsync(() => _cacheItem);

        _outerApiService = new Mock<IOuterApiService>();
        _outerApiService.Setup(x => x.SelectMultipleAddDraftApprenticeshipsRequest(It.IsAny<SelectMultipleAddDraftApprenticeshipsApimRequest>()))
            .Callback<SelectMultipleAddDraftApprenticeshipsApimRequest>(r => _sentRequest = r)
            .ReturnsAsync(_result);

        _mapper = new SelectMultipleLearnerRecordsPostRequestAddDraftMapper(_outerApiService.Object, _cacheStorage.Object);
    }

    [Test]
    public async Task Then_The_Cohort_And_Transfer_Details_Are_Sent_To_The_Api()
    {
        var result = await _mapper.Map(_request);

        result.Should().BeSameAs(_result);
        _sentRequest.ProviderId.Should().Be(_cacheItem.ProviderId);
        _sentRequest.AccountId.Should().Be(_cacheItem.AccountId);
        _sentRequest.AccountLegalEntityId.Should().Be(_cacheItem.AccountLegalEntityId);
        _sentRequest.AgreementId.Should().Be(_cacheItem.EmployerAccountLegalEntityPublicHashedId);
        _sentRequest.LearnerIds.Should().BeEquivalentTo(new long[] { 1, 2 });
        _sentRequest.TransferSenderAccountId.Should().Be(_cacheItem.TransferSenderAccountId);
        _sentRequest.CohortId.Should().Be(_cacheItem.CohortId);
        _sentRequest.CohortReference.Should().Be(_cacheItem.CohortReference);
    }

    [Test]
    public async Task Then_A_Missing_Cache_Key_Throws()
    {
        _request.CacheKey = null;

        var act = () => _mapper.Map(_request);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Test]
    public async Task Then_A_Missing_Cache_Entry_Throws()
    {
        _cacheItem = null;

        var act = () => _mapper.Map(_request);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Test]
    public async Task Then_No_Selected_Learners_Throws()
    {
        _cacheItem.SelectedLearners = new List<LearnerSummary>();

        var act = () => _mapper.Map(_request);

        await act.Should().ThrowAsync<ArgumentException>();
    }
}
