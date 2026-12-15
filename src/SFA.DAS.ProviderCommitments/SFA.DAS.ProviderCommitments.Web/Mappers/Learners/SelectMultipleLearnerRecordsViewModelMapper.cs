using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Rendering;
using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.Common.Domain.Types;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Ilr;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Models.Learners;
using SFA.DAS.ProviderCommitments.Web.Services.Cache;

namespace SFA.DAS.ProviderCommitments.Web.Mappers.Learners;

public class SelectMultipleLearnerRecordsViewModelMapper(IOuterApiService client, ICacheStorageService cacheStorage, IValidator<SelectMultipleLearnerRecordsViewModel> validator)
    : IMapper<SelectMultipleLearnerRecordsRequest, SelectMultipleLearnerRecordsViewModel>
{
    public async Task<SelectMultipleLearnerRecordsViewModel> Map(SelectMultipleLearnerRecordsRequest source)
    {
        var cacheItem = await cacheStorage.RetrieveFromCache<SelectMultipleLearnerRecordsCacheItem>(source.CacheKey.Value);

        var learnerRequest = new SelectLearnersRequest()
        {
            AccountLegalEntityId = cacheItem.AccountLegalEntityId,
            CohortId = cacheItem.CohortId,
            SearchTerm = cacheItem.SearchTerm,
            SortColumn = cacheItem.SortField,
            SortDescending = cacheItem.SortDescending,
            Page = source.Page,
            StartMonth = int.TryParse(cacheItem.StartMonth, out var m) ? m : null,
            StartYear = int.Parse(cacheItem.StartYear),
            CourseCode = cacheItem.CourseCode,
            ExcludeUlns = cacheItem.SelectedLearners.Select(x => x.Uln).ToList(),
            LearningType = cacheItem.LearningType,
            AgreementId = cacheItem.OnlyShowLearnersLinkedToEmployer ? cacheItem.EmployerAccountLegalEntityPublicHashedId : "",
            IsFundsTransfer = cacheItem.TransferSenderAccountId.HasValue
        };

        var response = await client.GetLearnerDetailsForProvider(cacheItem.ProviderId, learnerRequest);

        var filterModel = new MultipleLearnerRecordsFilterModel()
        {
            ProviderId = cacheItem.ProviderId,
            EmployerAccountLegalEntityPublicHashedId = cacheItem.EmployerAccountLegalEntityPublicHashedId,
            CohortReference = cacheItem.CohortReference,
            CacheKey = cacheItem.CacheKey,
            TotalNumberOfLearnersFound = response.Total,
            PageNumber = source.Page,
            SortField = cacheItem.SortField,
            ReverseSort = cacheItem.SortDescending,
            SearchTerm = cacheItem.SearchTerm,
            StartMonth = cacheItem.StartMonth,
            StartYear = cacheItem.StartYear,
            CourseCode = cacheItem.CourseCode,
            Courses = [new SelectListItem("All", ""),
            .. response.TrainingCourses
                .Select(m => new SelectListItem
                {
                    Text = m.TrainingName,
                    Value = m.TrainingCode
                })],
            LearningType = cacheItem.LearningType,
            OnlyShowLearnersLinkedToEmployer = cacheItem.OnlyShowLearnersLinkedToEmployer
        };

        var isFundsTransfer = cacheItem.TransferSenderAccountId.HasValue;
        var limit = Math.Max(0, 100 - cacheItem.LearnersInCohortCount - cacheItem.SelectedLearners.Count);
        var maxSelectableLearners = cacheItem.LevyStatus switch
        {
            ApprenticeshipEmployerType.Levy => limit,
            ApprenticeshipEmployerType.NonLevy => isFundsTransfer ? limit : await GetRemainingReservationsCount(cacheItem.AccountId),
            _ => 0
        };

        var model = new SelectMultipleLearnerRecordsViewModel
        {
            ProviderId = cacheItem.ProviderId,
            CohortReference = cacheItem.CohortReference,
            EmployerAccountLegalEntityPublicHashedId = cacheItem.EmployerAccountLegalEntityPublicHashedId,
            CacheKey = source.CacheKey,
            EmployerAccountName = cacheItem.EmployerAccountName,
            Learners = response.Learners.ConvertAll(x => (LearnerSummary)x),
            SelectedLearners = cacheItem.SelectedLearners,
            LastIlrSubmittedOn = response.LastSubmissionDate,
            FilterModel = filterModel,
            FutureMonths = response.FutureMonths,
            LevyStatus = cacheItem.LevyStatus,
            MaxSelectableLearners = maxSelectableLearners,
            IsFundsTransfer = isFundsTransfer
        };

        ValidationResult validationResult = await validator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            model.ModelValidationErrors = validationResult.Errors;
        }

        model.SortedByHeader();
        return model;
    }
    public async Task<int> GetRemainingReservationsCount(long accountId)
    {
        var fundingOptions = await client.GetAccountFundingOptions(accountId);
        return fundingOptions.RemainingReservationsCount;
    }
}