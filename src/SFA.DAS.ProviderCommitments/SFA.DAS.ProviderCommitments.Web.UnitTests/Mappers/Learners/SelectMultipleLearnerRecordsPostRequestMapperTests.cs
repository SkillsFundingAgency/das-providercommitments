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
public class SelectMultipleLearnerRecordsPostRequestMapperTests
{
    private Mock<IOuterApiService> _outerApiService;
    private Mock<ICacheStorageService> _cacheStorage;
    private SelectMultipleLearnerRecordsPostRequest _request;
    private SelectMultipleLearnerRecordsCacheItem _cacheItem;
    private ValidateSelectMultipleLearnerRecordsResult _result;
    private ValidateSelectMultipleLearnerRecordsApimRequest _sentRequest;
    private SelectMultipleLearnerRecordsPostRequestMapper _mapper;

    [SetUp]
    public void Setup()
    {
        _request = new SelectMultipleLearnerRecordsPostRequest { CacheKey = Guid.NewGuid(), ProviderId = 10005760 };

        _cacheItem = new SelectMultipleLearnerRecordsCacheItem(_request.CacheKey.Value)
        {
            ProviderId = 10005760,
            AccountLegalEntityId = 222,
            EmployerAccountLegalEntityPublicHashedId = "ALE123",
            TransferSenderAccountId = 444,
            CohortId = 111,
            CohortReference = "COHORT",
            SelectedLearners = new List<LearnerSummary> { new() { Id = 1 }, new() { Id = 2 } }
        };

        _result = new ValidateSelectMultipleLearnerRecordsResult();

        _cacheStorage = new Mock<ICacheStorageService>();
        _cacheStorage.Setup(x => x.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(_request.CacheKey.Value))
            .ReturnsAsync(() => _cacheItem);

        _outerApiService = new Mock<IOuterApiService>();
        _outerApiService.Setup(x => x.ValidateSelectMultipleLearnerRecordsRequest(It.IsAny<ValidateSelectMultipleLearnerRecordsApimRequest>()))
            .Callback<ValidateSelectMultipleLearnerRecordsApimRequest>(r => _sentRequest = r)
            .ReturnsAsync(() => _result);

        _mapper = new SelectMultipleLearnerRecordsPostRequestMapper(_outerApiService.Object, _cacheStorage.Object);
    }

    [Test]
    public async Task Then_The_Cohort_And_Transfer_Details_Are_Sent_To_The_Api()
    {
        var result = await _mapper.Map(_request);

        result.Should().BeSameAs(_result);
        _sentRequest.ProviderId.Should().Be(_cacheItem.ProviderId);
        _sentRequest.AccountLegalEntityId.Should().Be(_cacheItem.AccountLegalEntityId);
        _sentRequest.AgreementId.Should().Be(_cacheItem.EmployerAccountLegalEntityPublicHashedId);
        _sentRequest.LearnerIds.Should().BeEquivalentTo(new long[] { 1, 2 });
        _sentRequest.TransferSenderAccountId.Should().Be(_cacheItem.TransferSenderAccountId);
        _sentRequest.CohortId.Should().Be(_cacheItem.CohortId);
        _sentRequest.CohortReference.Should().Be(_cacheItem.CohortReference);
    }

    [Test]
    public async Task Then_Validation_Errors_Are_Saved_Back_To_The_Cache()
    {
        _result.ValidationErrors = new List<LearnerDataValidationError> { new() { Uln = "1000000001" } };

        await _mapper.Map(_request);

        _cacheStorage.Verify(x => x.SaveToCache(_cacheItem.Key.ToString(), _cacheItem, 1), Times.Once);
        _cacheItem.ValidationErrors.Should().BeSameAs(_result.ValidationErrors);
    }

    [Test]
    public async Task Then_The_Cache_Is_Not_Updated_When_There_Are_No_Validation_Errors()
    {
        await _mapper.Map(_request);

        _cacheStorage.Verify(x => x.SaveToCache(It.IsAny<string>(), It.IsAny<SelectMultipleLearnerRecordsCacheItem>(), It.IsAny<int>()), Times.Never);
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
