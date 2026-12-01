using System.Collections.Generic;
using System.Linq;
using FluentValidation;
using FluentValidation.Results;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Responses;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Mappers.Learners;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;
using CommonEmployerType = SFA.DAS.Common.Domain.Types.ApprenticeshipEmployerType;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Learners;

[TestFixture]
public class SelectMultipleLearnerRecordsViewModelMapperTests
{
    private SelectMultipleLearnerRecordsViewModelMapper _mapper;
    private Mock<IOuterApiService> _outerApiService;
    private Mock<ICacheStorageService> _cacheStorage;

    private SelectMultipleLearnerRecordsRequest _request;
    private SelectMultipleLearnerRecordsCacheItem _cacheItem;
    private GetLearnerDetailsForProviderResponse _apiResponse;
    private Mock<IValidator<SelectMultipleLearnerRecordsViewModel>> _validator;
    private ValidationResult _validationResult;

    [SetUp]
    public void Setup()
    {
        var fixture = new Fixture();

        _request = fixture.Create<SelectMultipleLearnerRecordsRequest>();

        _cacheItem = fixture.Build<SelectMultipleLearnerRecordsCacheItem>()
            .With(x => x.StartMonth, "1")
            .With(x => x.StartYear, "2025")
            .With(x => x.CourseCode, "12")
            .Create();

        _apiResponse = fixture.Create<GetLearnerDetailsForProviderResponse>();
        foreach (var learner in _apiResponse.Learners)
        {
            learner.LearningType = "Apprenticeship";
        }

        _outerApiService = new Mock<IOuterApiService>();
        _cacheStorage = new Mock<ICacheStorageService>();

        _cacheStorage
            .Setup(x => x.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(_request.CacheKey.Value))
            .ReturnsAsync(_cacheItem);

        _outerApiService.Setup(x => x.GetLearnerDetailsForProvider(_cacheItem.ProviderId,
            It.Is<SelectLearnersRequest>(t => t.AccountLegalEntityId == _cacheItem.AccountLegalEntityId &&
            t.CohortId == _cacheItem.CohortId &&
            t.SearchTerm == _cacheItem.SearchTerm &&
            t.SortColumn == _cacheItem.SortField &&
            t.SortDescending == _cacheItem.SortDescending &&
            t.Page == _request.Page &&
            t.StartMonth == 1 &&
            t.StartYear == 2025 &&
            t.CourseCode == _cacheItem.CourseCode)))
            .ReturnsAsync(_apiResponse);

        _outerApiService.Setup(x => x.GetAccountFundingOptions(It.IsAny<long>()))
            .ReturnsAsync(new GetAccountFundingOptionsQueryResult { RemainingReservationsCount = 5 });

        _validationResult = new ValidationResult();
        _validator = new Mock<IValidator<SelectMultipleLearnerRecordsViewModel>>();
        _validator.Setup(x => x.ValidateAsync(It.IsAny<SelectMultipleLearnerRecordsViewModel>(), default))
            .ReturnsAsync(_validationResult);

        _mapper = new SelectMultipleLearnerRecordsViewModelMapper(_outerApiService.Object, _cacheStorage.Object, _validator.Object);
    }

    [Test]
    public async Task MapToFilterModelCorrectly()
    {
        var result = await _mapper.Map(_request);

        result.FilterModel.ProviderId.Should().Be(_cacheItem.ProviderId);
        result.FilterModel.EmployerAccountLegalEntityPublicHashedId.Should().Be(_cacheItem.EmployerAccountLegalEntityPublicHashedId);
        result.FilterModel.CohortReference.Should().Be(_cacheItem.CohortReference);

        result.FilterModel.CacheKey.Should().Be(_cacheItem.CacheKey);

        result.FilterModel.TotalNumberOfLearnersFound.Should().Be(_apiResponse.Total);
        result.FilterModel.PageNumber.Should().Be(_request.Page);

        result.FilterModel.SortField.Should().Be(_cacheItem.SortField);
        result.FilterModel.ReverseSort.Should().Be(_cacheItem.SortDescending);
        result.FilterModel.SearchTerm.Should().Be(_cacheItem.SearchTerm);

        result.FilterModel.StartMonth.Should().Be(_cacheItem.StartMonth);
        result.FilterModel.StartYear.Should().Be(_cacheItem.StartYear);
        result.FilterModel.CourseCode.Should().Be(_cacheItem.CourseCode);
    }

    [Test]
    public async Task MapToViewModelCorrectly()
    {
        var result = await _mapper.Map(_request);

        result.ProviderId.Should().Be(_cacheItem.ProviderId);
        result.CohortReference.Should().Be(_cacheItem.CohortReference);
        result.EmployerAccountLegalEntityPublicHashedId.Should().Be(_cacheItem.EmployerAccountLegalEntityPublicHashedId);
        result.CacheKey.Should().Be(_request.CacheKey);
        result.EmployerAccountName.Should().Be(_cacheItem.EmployerAccountName);
        result.LastIlrSubmittedOn.Should().Be(_apiResponse.LastSubmissionDate);
        result.FutureMonths.Should().Be(_apiResponse.FutureMonths);
        result.FilterModel.Courses.Where(c => c.Text != "All").Select(x => x.Text).
           Should().BeEquivalentTo(_apiResponse.TrainingCourses.Select(y => y.TrainingName));
    }

    [Test]
    public async Task MapLearnersCorrectly()
    {
        var result = await _mapper.Map(_request);

        var expected = _apiResponse.Learners.Select(x => (LearnerSummary)x).ToList();
        result.Learners.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task Then_Ulns_Already_In_The_Cohort_Are_Excluded_Along_With_Selected_Learners()
    {
        _cacheItem.UlnsInCohort = new List<long> { 1000000001, 1000000002 };
        _cacheItem.SelectedLearners = new List<LearnerSummary> { new() { Uln = 1000000003 } };

        await _mapper.Map(_request);

        _outerApiService.Verify(x => x.GetLearnerDetailsForProvider(_cacheItem.ProviderId,
            It.Is<SelectLearnersRequest>(r => r.ExcludeUlns.SequenceEqual(new long[] { 1000000001, 1000000002, 1000000003 }))), Times.Once);
    }

    [TestCase(444L, true)]
    [TestCase(null, false)]
    public async Task Then_IsFundsTransfer_Is_Set_From_The_Transfer_Sender(long? transferSenderAccountId, bool expected)
    {
        _cacheItem.TransferSenderAccountId = transferSenderAccountId;

        var result = await _mapper.Map(_request);

        result.IsFundsTransfer.Should().Be(expected);
        _outerApiService.Verify(x => x.GetLearnerDetailsForProvider(_cacheItem.ProviderId,
            It.Is<SelectLearnersRequest>(r => r.IsFundsTransfer == expected)), Times.Once);
    }

    [TestCase(0, 100)]
    [TestCase(30, 70)]
    [TestCase(100, 0)]
    [TestCase(120, 0)]
    public async Task Then_Levy_Employer_Can_Select_Up_To_100_Less_The_Learners_Already_In_The_Cohort(int cohortCount, int expectedMax)
    {
        _cacheItem.LevyStatus = CommonEmployerType.Levy;
        _cacheItem.UlnsInCohort = Enumerable.Range(1, cohortCount).Select(x => (long)x).ToList();

        var result = await _mapper.Map(_request);

        result.MaxSelectableLearners.Should().Be(expectedMax);
        _outerApiService.Verify(x => x.GetAccountFundingOptions(It.IsAny<long>()), Times.Never);
    }

    [Test]
    public async Task Then_NonLevy_Employer_Without_Transfer_Is_Limited_By_Remaining_Reservations()
    {
        _cacheItem.LevyStatus = CommonEmployerType.NonLevy;
        _cacheItem.TransferSenderAccountId = null;
        _cacheItem.UlnsInCohort = new List<long> { 1, 2 };

        var result = await _mapper.Map(_request);

        result.MaxSelectableLearners.Should().Be(5);
        _outerApiService.Verify(x => x.GetAccountFundingOptions(_cacheItem.AccountId), Times.Once);
    }

    [TestCase(0, 100)]
    [TestCase(40, 60)]
    public async Task Then_NonLevy_Employer_With_Transfer_Is_Not_Limited_By_Reservations(int cohortCount, int expectedMax)
    {
        _cacheItem.LevyStatus = CommonEmployerType.NonLevy;
        _cacheItem.TransferSenderAccountId = 444;
        _cacheItem.UlnsInCohort = Enumerable.Range(1, cohortCount).Select(x => (long)x).ToList();

        var result = await _mapper.Map(_request);

        result.MaxSelectableLearners.Should().Be(expectedMax);
        _outerApiService.Verify(x => x.GetAccountFundingOptions(It.IsAny<long>()), Times.Never);
    }
}