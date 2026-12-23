using System;
using System.Collections.Generic;
using System.Linq;
using SFA.DAS.CommitmentsV2.Api.Client;
using SFA.DAS.CommitmentsV2.Api.Types.Responses;
using SFA.DAS.CommitmentsV2.Types;
using SFA.DAS.Encoding;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Apprentices;
using SFA.DAS.ProviderCommitments.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Extensions;
using SFA.DAS.ProviderCommitments.Web.Mappers.Apprentice;
using SFA.DAS.ProviderCommitments.Web.Models.Apprentice;
using static SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Apprentices.GetManageApprenticeshipDetailsResponse;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Mappers.Apprentice;

[TestFixture]
public class DetailsViewModelMapperTests
{
    private DetailsViewModelMapperFixture _fixture;

    [SetUp]
    public void Arrange()
    {
        _fixture = new DetailsViewModelMapperFixture();
    }

    [Test]
    public async Task ApprenticeshipUnitVersionIsDisplayedWithoutStandardVersionOptions()
    {
        _fixture.ApiResponse.Apprenticeship.LearningType = SFA.DAS.Common.Domain.Types.LearningType.ApprenticeshipUnit;
        _fixture.ApiResponse.Apprenticeship.StandardUId = "AU0001_1.0";
        _fixture.ApiResponse.Apprenticeship.Version = "1.0";

        await _fixture.Map();

        _fixture.Result.Version.Should().Be("1.0");
        _fixture.Result.HasOptions.Should().BeFalse();
        _fixture.Result.ShowChangeVersionLink.Should().BeFalse();
    }

    [Test]
    public async Task ThenApprenticeshipHashedIdIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.ApprenticeshipHashedId.Should().Be(_fixture.Source.ApprenticeshipHashedId);
    }

    [Test]
    public async Task ThenFullNameIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.ApprenticeName.Should().Be(_fixture.ApiResponse.Apprenticeship.FirstName + " " + _fixture.ApiResponse.Apprenticeship.LastName);
    }

    [Test]
    public async Task ThenApprenticeshipTypeMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.LearningType.Should().Be(_fixture.ApiResponse.Apprenticeship.LearningType);
    }

    [Test]
    public async Task ThenEmployerIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Employer.Should().Be(_fixture.ApiResponse.Apprenticeship.EmployerName);
    }

    [Test]
    public async Task ThenReferenceIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Reference.Should().Be(_fixture.CohortReference);
    }

    [Test]
    public async Task ThenStatusIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Status.Should().Be(_fixture.ApiResponse.Apprenticeship.Status);
    }

    [Test]
    public async Task ThenStopDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.StopDate.Should().Be(_fixture.ApiResponse.Apprenticeship.StopDate);
    }

    [Test]
    public async Task ThenCanResendInvitationIsFalse()
    {
        _fixture.ApiResponse.Apprenticeship.Status = ApprenticeshipStatus.Stopped;
        await _fixture.Map();
        _fixture.Result.CanResendInvitation.Should().BeFalse();
    }

    [Test]
    public async Task ThenPauseDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.PauseDate.Should().Be(_fixture.ApiResponse.Apprenticeship.PauseDate);
    }

    [Test]
    public async Task ThenCompletionDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.CompletionDate.Should().Be(_fixture.ApiResponse.Apprenticeship.CompletionDate);
    }

    [Test]
    public async Task ThenAgreementIdIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.AgreementId.Should().Be(_fixture.AgreementId);
    }

    [Test]
    public async Task ThenDateOfBirthIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.DateOfBirth.Should().Be(_fixture.ApiResponse.Apprenticeship.DateOfBirth);
    }

    [Test]
    public async Task ThenUlnIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Uln.Should().Be(_fixture.ApiResponse.Apprenticeship.Uln);
    }

    [Test]
    public async Task ThenCourseNameIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.CourseName.Should().Be(_fixture.ApiResponse.Apprenticeship.CourseName);
    }

    [Test]
    public async Task ThenOptionIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Option.Should().Be(_fixture.ApiResponse.Apprenticeship.Option);
    }

    [Test]
    public async Task ThenVersionIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Version.Should().Be(_fixture.ApiResponse.Apprenticeship.Version);
    }

    [Test]
    public async Task ThenStartDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.StartDate.Should().Be(_fixture.ApiResponse.Apprenticeship.StartDate);
    }

    [Test]
    public async Task ThenActualStartDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.ActualStartDate.Should().Be(_fixture.ApiResponse.Apprenticeship.ActualStartDate);
    }

    [Test]
    public async Task ThenEmploymentEndDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.EmploymentEndDate.Should().Be(_fixture.ApiResponse.Apprenticeship.EmploymentEndDate);
    }

    [Test]
    public async Task ThenEndDateIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.EndDate.Should().Be(_fixture.ApiResponse.Apprenticeship.EndDate);
    }

    [Test]
    public async Task ThenProviderRefIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.ProviderRef.Should().Be(_fixture.ApiResponse.Apprenticeship.ProviderReference);
    }

    [Test]
    public async Task ThenRplDataIsMappedCorrectly()
    {
        await _fixture.Map();
        using (new AssertionScope())
        {
            _fixture.Result.RecognisePriorLearning.Should().Be(_fixture.ApiResponse.Apprenticeship.RecognisePriorLearning);
            _fixture.Result.TrainingTotalHours.Should().Be(_fixture.ApiResponse.Apprenticeship.TrainingTotalHours);
            _fixture.Result.DurationReducedByHours.Should().Be(_fixture.ApiResponse.Apprenticeship.DurationReducedByHours);
            _fixture.Result.DurationReducedBy.Should().Be(_fixture.ApiResponse.Apprenticeship.DurationReducedBy);
            _fixture.Result.PriceReducedBy.Should().Be(_fixture.ApiResponse.Apprenticeship.PriceReducedBy);
        }
    }

    [Test]
    public async Task ThenEmploymentPriceIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.EmploymentPrice.Should().Be(_fixture.ApiResponse.Apprenticeship.EmploymentPrice);
    }

    [Test]
    public async Task ThenPriceIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.Cost.Should().Be(_fixture.ApiResponse.PriceEpisodes.GetCost());
    }

    [Test]
    public async Task ThenTrainingPriceIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.TrainingPrice.Should().Be(_fixture.ApiResponse.PriceEpisodes.First().TrainingPrice);
    }

    [Test]
    public async Task ThenEndPointAssessmentPriceIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.EndPointAssessmentPrice.Should().Be(_fixture.ApiResponse.PriceEpisodes.First().EndPointAssessmentPrice);
    }

    [Test]
    public async Task ThenDeliveryModelIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.DeliveryModel.Should().Be(_fixture.ApiResponse.Apprenticeship.DeliveryModel);
    }

    [Test]
    public async Task ThenRecognisePriorLearningIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.RecognisePriorLearning.Should().Be(_fixture.ApiResponse.Apprenticeship.RecognisePriorLearning);
    }

    [Test]
    public async Task ThenDurationReducedByIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.DurationReducedBy.Should().Be(_fixture.ApiResponse.Apprenticeship.DurationReducedBy);
    }

    [Test]
    public async Task ThenPriceReducedByIsMappedCorrectly()
    {
        await _fixture.Map();
        _fixture.Result.PriceReducedBy.Should().Be(_fixture.ApiResponse.Apprenticeship.PriceReducedBy);
    }

    [TestCase(ApprenticeshipStatus.Live, true)]
    [TestCase(ApprenticeshipStatus.Paused, true)]
    [TestCase(ApprenticeshipStatus.WaitingToStart, true)]
    [TestCase(ApprenticeshipStatus.Stopped, false)]
    [TestCase(ApprenticeshipStatus.Completed, false)]
    public async Task ThenAllowEditApprenticeIsMappedCorrectly(ApprenticeshipStatus status, bool expectedAllowEditApprentice)
    {
        _fixture
            .WithApprenticeshipStatus(status);

        await _fixture.Map();

        _fixture.Result.AllowEditApprentice.Should().Be(expectedAllowEditApprentice);
    }

    [TestCase(null)]
    [TestCase(ConfirmationStatus.Unconfirmed)]
    [TestCase(ConfirmationStatus.Confirmed)]
    [TestCase(ConfirmationStatus.Overdue)]
    public async Task ThenConfirmationStatusIsMappedCorrectly(ConfirmationStatus? status)
    {
        _fixture.WithApprenticeshipConfirmationStatus(status);

        await _fixture.Map();

        _fixture.Result.ConfirmationStatus.Should().Be(status);
    }

    [TestCase]
    public async Task WhenPendingUpdates_ThenAllowEditApprenticeIsMappedCorrectly()
    {
        _fixture.WithPendingUpdatesForProvider();

        await _fixture.Map();

        _fixture.Result.AllowEditApprentice.Should().Be(false);
    }

    [Test]
    public async Task WhenThereAreNoDataLocks_ThenAllowEditApprenticeIsTrue()
    {
        await _fixture.Map();

        _fixture.Result.AllowEditApprentice.Should().BeTrue();
    }

    [TestCase(TriageStatus.Change)]
    [TestCase(TriageStatus.Restart)]
    [TestCase(TriageStatus.FixIlr)]
    public async Task WhenThereAreDataLocksInTriage_ThenAllowEditApprenticeIsFalse(TriageStatus triageStatus)
    {
        _fixture.WithUnResolvedDataLocksInTriage(triageStatus);

        await _fixture.Map();

        _fixture.Result.AllowEditApprentice.Should().BeFalse();
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task When_ApprenticeshipIsStandard_Then_HasOptionIsMappedCorrectly(bool hasOptions)
    {
        if (hasOptions)
            _fixture.WithOptions();

        await _fixture.Map();

        _fixture.Result.HasOptions.Should().Be(hasOptions);
    }

    [Test]
    public async Task When_ApprenticeshipIsFramework_Then_HasOptionsIsFalse()
    {
        _fixture.WithFramework();

        await _fixture.Map();

        _fixture.Result.HasOptions.Should().BeFalse();
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task ThenProviderPendingUpdateIsMappedCorrectly(bool pendingUpdate)
    {
        if (pendingUpdate)
        {
            _fixture.WithPendingUpdatesForProvider();
        }

        await _fixture.Map();

        _fixture.Result.HasProviderPendingUpdate.Should().Be(pendingUpdate);
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task ThenEmployerPendingUpdateIsMappedCorrectly(bool pendingUpdate)
    {
        if (pendingUpdate)
        {
            _fixture.WithPendingUpdatesForEmployer();
        }

        await _fixture.Map();

        _fixture.Result.HasEmployerPendingUpdate.Should().Be(pendingUpdate);
    }

    [Test]
    public async Task When_ProviderPendingUpdates_HasEmployerPendingUpdate_IsFalse()
    {
        _fixture.WithPendingUpdatesForProvider();
        await _fixture.Map();
        _fixture.Result.HasEmployerPendingUpdate.Should().Be(false);
    }

    [Test]
    public async Task When_EmployerPendingUpdates_HasProviderPendingUpdate_IsFalse()
    {
        _fixture.WithPendingUpdatesForProvider();
        await _fixture.Map();
        _fixture.Result.HasEmployerPendingUpdate.Should().Be(false);
    }

    [Test]
    public async Task When_DataLocks_AreUnresolvedAndFailed_Then_DataLockStatus_IsHasUnresolvedDataLocks()
    {
        _fixture.WithUnresolvedAndFailedDataLocks();
        await _fixture.Map();
        _fixture.Result.DataLockStatus.Should().Be(DetailsViewModel.DataLockSummaryStatus.HasUnresolvedDataLocks);
    }

    [Test]
    public async Task When_DataLocks_AreUnresolvedAndPassing_Then_DataLockStatus_IsNone()
    {
        _fixture.WithUnResolvedAndPassingDataLocks();
        await _fixture.Map();
        _fixture.Result.DataLockStatus.Should().Be(DetailsViewModel.DataLockSummaryStatus.None);
    }

    [Test]
    public async Task When_DataLocks_AreResolved_Then_DataLockStatus_IsNone()
    {
        _fixture.WithResolvedDataLocks();
        await _fixture.Map();
        _fixture.Result.DataLockStatus.Should().Be(DetailsViewModel.DataLockSummaryStatus.None);
    }

    [TestCase(TriageStatus.Change)]
    [TestCase(TriageStatus.Restart)]
    [TestCase(TriageStatus.FixIlr)]
    public async Task When_DataLocks_AreUnresolvedButInTriage_Then_DataLockStatus_IsAwaitingTriage(TriageStatus triageStatus)
    {
        _fixture.WithUnResolvedDataLocksInTriage(triageStatus);
        await _fixture.Map();
        _fixture.Result.DataLockStatus.Should().Be(DetailsViewModel.DataLockSummaryStatus.AwaitingTriage);
    }

    [Test]
    public async Task When_PendingEmployerUpdates_Then_SuppressDataLockStatusLink_IsTrue()
    {
        _fixture.WithPendingUpdatesForEmployer();
        await _fixture.Map();
        _fixture.Result.SuppressDataLockStatusReviewLink.Should().BeTrue();
    }

    [Test]
    public async Task When_PendingProviderUpdates_Then_SuppressDataLockStatusLink_IsTrue()
    {
        _fixture.WithPendingUpdatesForProvider();
        await _fixture.Map();
        _fixture.Result.SuppressDataLockStatusReviewLink.Should().BeTrue();
    }

    [TestCase(false, DataLockErrorCode.Dlock04, DetailsViewModel.TriageOption.Update)]
    [TestCase(false, DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Update)]
    [TestCase(false, DataLockErrorCode.Dlock07 | DataLockErrorCode.Dlock04, DetailsViewModel.TriageOption.Update)]
    [TestCase(true, DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Update)]
    [TestCase(true, DataLockErrorCode.Dlock04, DetailsViewModel.TriageOption.Restart)]
    [TestCase(true, DataLockErrorCode.Dlock04 | DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Restart)]
    public async Task With_Single_Datalock_Then_AvailableTriageOption_Is_Mapped_Correctly(bool hasHadDataLockSuccess, DataLockErrorCode dataLockErrorCode, DetailsViewModel.TriageOption expectedTriageOption)
    {
        _fixture
            .WithHasHadDataLockSuccess(hasHadDataLockSuccess)
            .WithUnresolvedAndFailedDataLocks(dataLockErrorCode);

        await _fixture.Map();

        _fixture.Result.AvailableTriageOption.Should().Be(expectedTriageOption);
    }

    [TestCase(false, DataLockErrorCode.Dlock04, DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Update)]
    [TestCase(true, DataLockErrorCode.Dlock04, DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Both)]
    [TestCase(true, DataLockErrorCode.Dlock03, DataLockErrorCode.Dlock03 | DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Restart)]
    [TestCase(true, DataLockErrorCode.Dlock07, DataLockErrorCode.Dlock03 | DataLockErrorCode.Dlock07, DetailsViewModel.TriageOption.Restart)]
    public async Task With_Multiple_Datalocks_Then_AvailableTriageOption_Is_Mapped_Correctly(bool hasHadDataLockSuccess, DataLockErrorCode dataLockErrorCode, DataLockErrorCode dataLock2ErrorCode, DetailsViewModel.TriageOption expectedTriageOption)
    {
        _fixture
            .WithHasHadDataLockSuccess(hasHadDataLockSuccess)
            .WithUnresolvedAndFailedDataLocks(dataLockErrorCode)
            .WithAnotherDataLock(dataLock2ErrorCode);

        await _fixture.Map();

        _fixture.Result.AvailableTriageOption.Should().Be(expectedTriageOption);
    }

    [TestCase(null, false)]
    [TestCase(ChangeOfPartyRequestStatus.Approved, false)]
    [TestCase(ChangeOfPartyRequestStatus.Rejected, false)]
    [TestCase(ChangeOfPartyRequestStatus.Withdrawn, false)]
    [TestCase(ChangeOfPartyRequestStatus.Pending, true)]
    public async Task ThenHasChangeOfPartyRequestPendingIsMappedCorrectly(ChangeOfPartyRequestStatus? status, bool expectHasPending)
    {
        if (status.HasValue)
        {
            _fixture.WithChangeOfPartyRequest(ChangeOfPartyRequestType.ChangeEmployer, status.Value);
        }

        await _fixture.Map();

        _fixture.Result.HasPendingChangeOfPartyRequest.Should().Be(expectHasPending);
    }

    [TestCase(Party.Employer)]
    [TestCase(Party.Provider)]
    public async Task ThenPendingChangeOfPartyRequestWithPartyIsMappedCorrectly(Party withParty)
    {
        _fixture.WithChangeOfPartyRequest(ChangeOfPartyRequestType.ChangeEmployer, ChangeOfPartyRequestStatus.Pending, withParty);
        await _fixture.Map();
        _fixture.Result.PendingChangeOfPartyRequestWithParty.Should().Be(withParty);
    }

    [Test]
    public async Task ThenIfNextApprenticeshipThenHasContinuationIsMappedCorrectly()
    {
        _fixture.WithNextApprenticeship();
        await _fixture.Map();
        _fixture.Result.HasContinuation.Should().BeTrue();
    }

    [Test]
    public async Task ThenIfNoNextApprenticeshipThenHasContinuationIsMappedCorrectly()
    {
        _fixture.WithoutNextApprenticeship();
        await _fixture.Map();
        _fixture.Result.HasContinuation.Should().BeFalse();
    }

    [Test]
    public async Task ThenAPendingChangeOfPartyOriginatingFromEmployerDoesNotSetHasPendingChangeOfPartyRequest()
    {
        _fixture.WithChangeOfPartyRequest(ChangeOfPartyRequestType.ChangeProvider, ChangeOfPartyRequestStatus.Pending);

        await _fixture.Map();

        _fixture.Result.HasPendingChangeOfPartyRequest.Should().BeFalse();
    }

    [TestCase(null, false)]
    [TestCase(OverlappingTrainingDateRequestStatus.Resolved, false)]
    [TestCase(OverlappingTrainingDateRequestStatus.Rejected, false)]
    [TestCase(OverlappingTrainingDateRequestStatus.Pending, true)]
    public async Task ThenHasPendingOverlappingTrainingDateRequestIsMappedCorrectly(OverlappingTrainingDateRequestStatus? status, bool expectHasPending)
    {
        if (status.HasValue)
        {
            _fixture.WithOverlappingTrainingDateRequests(status.Value);
        }

        await _fixture.Map();

        _fixture.Result.HasPendingOverlappingTrainingDateRequest.Should().Be(expectHasPending);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public async Task ThenShowChangeEmployerLinkIsMappedCorrectly(bool hasContination, bool expected)
    {
        //Arrange
        if (hasContination)
        {
            _fixture.WithNextApprenticeship();
        }
        else
        {
            _fixture.WithoutNextApprenticeship();
        }

        //Act
        await _fixture.Map();

        //Assert
        _fixture.Result.ShowChangeEmployerLink.Should().Be(expected);
    }

    [Test]
    public async Task ThenIfChangeOfEmployerChainThenEmployerHistoryIsMappedCorrectly()
    {
        _fixture.WithChangeOfEmployerChain();
        await _fixture.Map();
        _fixture.Result.EmployerHistory.Should().NotBeNull();
    }

    [Test]
    public async Task CheckEmailIsMappedCorrectly()
    {
        const string email = "a@a.com";
        _fixture.WithEmailPopulated(email);

        var result = await _fixture.Map();

        _fixture.Result.Email.Should().Be(email);
    }

    [TestCase(false, Party.None, false, false)]
    [TestCase(true, Party.None, false, true)]
    [TestCase(false, Party.Employer, false, false)]
    [TestCase(false, Party.Provider, false, true)]
    [TestCase(false, Party.None, true, true)]
    [TestCase(true, Party.Employer, false, true)]
    [TestCase(true, Party.Provider, false, true)]
    [TestCase(true, Party.None, true, true)]
    [TestCase(false, Party.Employer, true, true)]
    [TestCase(false, Party.Provider, true, true)]
    public async Task CheckActionRequiredBannerIsShownCorrectly(bool unresolvedDataLocks, Party? party, bool employerUpdate, bool expected)
    {
        if (unresolvedDataLocks) _fixture.WithUnresolvedAndFailedDataLocks();
        if (employerUpdate) _fixture.WithPendingUpdatesForEmployer();
        _fixture.WithChangeOfPartyRequest(ChangeOfPartyRequestType.ChangeEmployer, ChangeOfPartyRequestStatus.Pending, party);

        await _fixture.Map();

        _fixture.Result.ShowActionRequiredBanner.Should().Be(expected);
    }

    [TestCase(false, Party.None, false, false)]
    [TestCase(true, Party.None, false, true)]
    [TestCase(false, Party.Employer, false, true)]
    [TestCase(false, Party.Provider, false, false)]
    [TestCase(false, Party.None, true, true)]
    [TestCase(true, Party.Employer, false, true)]
    [TestCase(true, Party.Provider, false, true)]
    [TestCase(true, Party.None, true, true)]
    [TestCase(false, Party.Employer, true, true)]
    [TestCase(false, Party.Provider, true, true)]
    public async Task CheckChangesToThisApprenticeshipBannerIsShownCorrectly(bool unresolvedDataLocks, Party? party, bool providerUpdate, bool expected)
    {
        if (unresolvedDataLocks) _fixture.WithUnResolvedDataLocksInTriage(TriageStatus.Change);
        if (providerUpdate) _fixture.WithPendingUpdatesForProvider();
        _fixture.WithChangeOfPartyRequest(ChangeOfPartyRequestType.ChangeEmployer,
            ChangeOfPartyRequestStatus.Pending, party);

        await _fixture.Map();

        _fixture.Result.ShowChangesToThisApprenticeshipBanner.Should().Be(expected);
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task CheckEmailShouldBePresentIsMappedCorrectly(bool expected)
    {
        _fixture.WithEmailShouldBePresentPopulated(expected);

        var result = await _fixture.Map();

        _fixture.Result.EmailShouldBePresent.Should().Be(expected);
    }

    [TestCase(true, null)]
    [TestCase(false, "some pause reason")]
    public async Task CheckFreezeStatusIsMappedCorrectly(bool freezeStatus, string reason)
    {
        _fixture.WithFreezeStatus(new PaymentsStatusResponse
        {
            FreezeStatus = freezeStatus,
            ReasonFrozen = reason
        });

        var result = await _fixture.Map();

        _fixture.Result.PaymentsPaused.Should().Be(freezeStatus);
        _fixture.Result.PausedReason.Should().Be(reason);
    }

    [Test]
    public async Task CheckFreezeStatusIsMappedCorrectlyWhenNotPresent()
    {
        _fixture.WithFreezeStatus(null);
        var result = await _fixture.Map();

        _fixture.Result.PaymentsPaused.Should().BeFalse();
        _fixture.Result.PausedReason.Should().BeNull();
    }

    [Test]
    public async Task And_ApprenticeshipIsAFramework_Then_ShowChangeVersionLinkIsFalse()
    {
        _fixture.WithFramework();

        await _fixture.Map();

        _fixture.Result.ShowChangeVersionLink.Should().Be(false);
    }

    [Test]
    public async Task And_NewerVersionExists_Then_ShowChangeVersionLinkIsTrue()
    {
        _fixture.WithNewerVersions();

        await _fixture.Map();

        _fixture.Result.ShowChangeVersionLink.Should().Be(true);
    }

    [Test]
    public async Task And_NoNewerVersionExists_Then_ShowChangeVersionLinkIsFalse()
    {
        await _fixture.Map();

        _fixture.Result.ShowChangeVersionLink.Should().Be(false);
    }

    [Test]
    public async Task ThenEmploymentStatusIsBlank_WhenNoEmployerVerificationStatus()
    {
        _fixture.WithEmployerVerificationStatus(null, null);
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().BeNullOrEmpty();
    }

    [Test]
    public async Task ThenEmploymentStatusIsBlank_WhenStatusPending()
    {
        _fixture.WithEmployerVerificationStatus(0, null); // Pending
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().BeNullOrEmpty();
    }

    [Test]
    public async Task ThenEmploymentStatusIsEmployed_WhenStatusPassed()
    {
        _fixture.WithEmployerVerificationStatus(2, null); // Passed
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Employed");
    }

    [Test]
    public async Task ThenHasUnacknowledgedInvalidIlrChangesIsMappedCorrectly()
    {
        _fixture.ApiResponse.Apprenticeship.HasUnacknowledgedInvalidIlrChanges = true;
        await _fixture.Map();
        _fixture.Result.HasUnacknowledgedInvalidIlrChanges.Should().BeTrue();
    }

    [Test]
    public async Task ThenHasUnacknowledgedDeclinedChangesIsMappedCorrectly()
    {
        _fixture.ApiResponse.Apprenticeship.HasUnacknowledgedDeclinedChanges = true;
        await _fixture.Map();
        _fixture.Result.HasUnacknowledgedDeclinedChanges.Should().BeTrue();
    }

    [TestCase(1, HiringPaymentStatus.PreEmploymentVerificationInProgress)]
    [TestCase(2, HiringPaymentStatus.PassedPreEmploymentCheck)]
    [TestCase(3, HiringPaymentStatus.FailedPreEmploymentCheck)]
    [TestCase(4, HiringPaymentStatus.EligibleForFirstPayment)]
    [TestCase(5, HiringPaymentStatus.IneligibleForFirstPayment)]
    [TestCase(6, HiringPaymentStatus.EligibleForSecondPayment)]
    [TestCase(7, HiringPaymentStatus.IneligibleForSecondPayment)]
    [TestCase(8, HiringPaymentStatus.PreEmploymentVerificationFailed)]
    [TestCase(9, HiringPaymentStatus.FirstInstalmentEmploymentVerificationFailed)]
    [TestCase(10, HiringPaymentStatus.SecondInstalmentEmploymentVerificationFailed)]
    [TestCase(11, HiringPaymentStatus.CheckingEligibilityForSecondPayment)]
    public async Task ThenHiringPaymentStatusIsMappedCorrectly(int apiStatus, HiringPaymentStatus expected)
    {
        _fixture.ApiResponse.Apprenticeship.HiringPaymentStatus = apiStatus;
        await _fixture.Map();

        _fixture.Result.HiringPaymentStatus.Should().Be(expected);
    }

    [Test]
    public async Task ThenHiringPaymentStatusIsNull_WhenNotPresent()
    {
        _fixture.ApiResponse.Apprenticeship.HiringPaymentStatus = null;
        await _fixture.Map();

        _fixture.Result.HiringPaymentStatus.Should().BeNull();
    }

    [TestCase(1, "Checking apprentice is a new employee")]
    [TestCase(2, "Checking apprentice is a new employee")]
    [TestCase(3, "Not eligible: not a new employee")]
    [TestCase(4, "Eligible for first payment")]
    [TestCase(5, "Not eligible: not employed")]
    [TestCase(6, "Eligible for second payment")]
    [TestCase(7, "Not eligible for second payment: not employed")]
    [TestCase(8, "Could not complete pre-employment checks:")]
    [TestCase(9, "Could not complete employment checks:")]
    [TestCase(10, "Could not complete employment checks:")]
    [TestCase(11, "Checking eligibility for second payment")]
    public async Task ThenHiringPaymentStatusDescriptionIsMappedCorrectly(int apiStatus, string expected)
    {
        _fixture.ApiResponse.Apprenticeship.HiringPaymentStatus = apiStatus;
        await _fixture.Map();

        _fixture.Result.HiringPaymentStatusDescription.Should().Be(expected);
    }

    [Test]
    public async Task ThenEmploymentStatusIsNotEmployed_WhenStatusFailed()
    {
        _fixture.WithEmployerVerificationStatus(3, null); // Failed
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Not employed");
    }

    [Test]
    public async Task ThenEmploymentStatusIsNotVerifiedPayeAndNino_WhenErrorNinoAndPAYENotFound()
    {
        _fixture.WithEmployerVerificationStatus(4, "NinoAndPAYENotFound");
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Not verified - missing PAYE scheme and invalid NINO");
    }

    [Test]
    public async Task ThenEmploymentStatusIsNotVerifiedNoPaye_WhenErrorPayeNotFound()
    {
        _fixture.WithEmployerVerificationStatus(4, "PAYENotFound");
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Not verified - missing PAYE scheme");
    }

    [Test]
    public async Task ThenEmploymentStatusIsNotVerifiedNino_WhenErrorNinoNotes()
    {
        _fixture.WithEmployerVerificationStatus(4, "NinoFailure");
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Not Verified - missing or invalid NINO");
    }

    [Test]
    public async Task ThenEmploymentStatusIsNotVerified_WhenErrorHmrcFailure()
    {
        _fixture.WithEmployerVerificationStatus(4, "HmrcFailure");
        await _fixture.Map();

        _fixture.Result.EmploymentStatus.Should().Be("Not Verified");
    }

    public class DetailsViewModelMapperFixture
    {
        private DetailsViewModelMapper _sut;
        public DetailsRequest Source { get; }
        public DetailsViewModel Result { get; private set; }
        public GetManageApprenticeshipDetailsResponse ApiResponse { get; }
        public GetManageApprenticeshipDetailsResponse.ApprenticeshipDetails ApprenticeshipDetails { get; }
        public IEnumerable<GetManageApprenticeshipDetailsResponse.PriceEpisode> PriceEpisodes { get; }
        public IEnumerable<GetManageApprenticeshipDetailsResponse.ApprenticeshipUpdate> ApprenticeshipUpdates { get; private set; }
        public IEnumerable<GetManageApprenticeshipDetailsResponse.DataLock> DataLocks { get; private set; }
        public IEnumerable<GetManageApprenticeshipDetailsResponse.ChangeOfPartyRequest> ChangeOfPartyRequests { get; private set; }
        public IEnumerable<ApprenticeshipOverlappingTrainingDateRequest> OverlappingTrainingDateRequests { get; private set; }
        public IEnumerable<GetManageApprenticeshipDetailsResponse.ChangeOfEmployerLink> ChangeOfEmployerChain { get; private set; }
        public GetNewerTrainingProgrammeVersionsResponse GetNewerTrainingProgrammeVersionsResponse { get; private set; }
        public GetTrainingProgrammeResponse GetTrainingProgrammeByStandardUIdResponse { get; private set; }

        private readonly Mock<IEncodingService> _encodingService;
        private readonly Mock<IAuthorizationService> _authorizationService;
        public string CohortReference { get; }
        public string AgreementId { get; }
        public string URL { get; }
        public Fixture Fixture { get; }
        public string EncodedNewApprenticeshipId { get; }
        public string EncodedPreviousApprenticeshipId { get; }
        public string EncodedNextApprenticeshipId { get; }

        public DetailsViewModelMapperFixture()
        {
            Fixture = new Fixture();
            Source = Fixture.Create<DetailsRequest>();
            ApiResponse = Fixture.Create<GetManageApprenticeshipDetailsResponse>();
            ApiResponse.Apprenticeship.ProviderId = Source.ProviderId;
            CohortReference = Fixture.Create<string>();
            AgreementId = Fixture.Create<string>();
            URL = Fixture.Create<string>();
            ApiResponse.PriceEpisodes = new List<GetManageApprenticeshipDetailsResponse.PriceEpisode>
            {
                new() {Cost = 100, FromDate = DateTime.UtcNow}
            };

            ApprenticeshipUpdates = new List<GetManageApprenticeshipDetailsResponse.ApprenticeshipUpdate>();
            DataLocks = new List<GetManageApprenticeshipDetailsResponse.DataLock>();
            ChangeOfPartyRequests = new List<GetManageApprenticeshipDetailsResponse.ChangeOfPartyRequest>();
            ChangeOfEmployerChain = new List<GetManageApprenticeshipDetailsResponse.ChangeOfEmployerLink>();
            OverlappingTrainingDateRequests = new List<ApprenticeshipOverlappingTrainingDateRequest>();

            ApiResponse.ApprenticeshipUpdates = ApprenticeshipUpdates;
            ApiResponse.DataLocks = DataLocks;
            ApiResponse.ChangeOfPartyRequests = ChangeOfPartyRequests;
            ApiResponse.ChangeOfEmployerChain = ChangeOfEmployerChain;
            ApiResponse.OverlappingTrainingDateRequest = OverlappingTrainingDateRequests;

            GetNewerTrainingProgrammeVersionsResponse = new GetNewerTrainingProgrammeVersionsResponse()
            {
                NewerVersions = new List<TrainingProgramme>()
            };

            GetTrainingProgrammeByStandardUIdResponse = new GetTrainingProgrammeResponse();

            _encodingService = new Mock<IEncodingService>();
            _encodingService.Setup(x => x.Encode(It.IsAny<long>(), EncodingType.CohortReference)).Returns(CohortReference);
            _encodingService.Setup(x => x.Encode(It.IsAny<long>(), EncodingType.PublicAccountLegalEntityId)).Returns(AgreementId);

            _authorizationService = new Mock<IAuthorizationService>();

            EncodedNewApprenticeshipId = Fixture.Create<string>();
            EncodedPreviousApprenticeshipId = Fixture.Create<string>();
        }

        public async Task<DetailsViewModelMapperFixture> Map()
        {
            var apiClient = new Mock<ICommitmentsApiClient>();
            var commitmentsApiClient = new Mock<IOuterApiClient>();

            commitmentsApiClient.Setup(x =>
                    x.Get<GetManageApprenticeshipDetailsResponse>(It.Is<GetManageApprenticeshipDetailsRequest>(r =>
                        r.ProviderId == Source.ProviderId && r.ApprenticeshipId == Source.ApprenticeshipId)))
                .ReturnsAsync(ApiResponse);

            apiClient.Setup(x => x.GetNewerTrainingProgrammeVersions(ApiResponse.Apprenticeship.StandardUId, default))
                .ReturnsAsync(GetNewerTrainingProgrammeVersionsResponse);

            apiClient.Setup(x => x.GetTrainingProgrammeVersionByStandardUId(ApiResponse.Apprenticeship.StandardUId, default))
                .ReturnsAsync(GetTrainingProgrammeByStandardUIdResponse);

            _sut = new DetailsViewModelMapper(apiClient.Object, _encodingService.Object, commitmentsApiClient.Object, Mock.Of<ILogger<DetailsViewModelMapper>>());

            Result = await _sut.Map(Source);
            return this;
        }

        public DetailsViewModelMapperFixture WithFramework()
        {
            ApiResponse.Apprenticeship.CourseCode = "123-1-2";
            return this;
        }

        public DetailsViewModelMapperFixture WithNewerVersions()
        {
            ApiResponse.Apprenticeship.StandardUId = "ST0001_1.0";

            var newerTrainingProgramme = Fixture.Build<TrainingProgramme>()
                .With(x => x.CourseCode, "1")
                .With(x => x.StandardUId, "ST0001_1.1").Create();

            GetNewerTrainingProgrammeVersionsResponse.NewerVersions = new List<TrainingProgramme> { newerTrainingProgramme };

            return this;
        }

        public DetailsViewModelMapperFixture WithOptions()
        {
            ApiResponse.Apprenticeship.StandardUId = "ST0001_1.0";

            var trainingProgramme = Fixture.Build<TrainingProgramme>()
                .With(x => x.Options, Fixture.Create<List<string>>())
                .Create();

            GetTrainingProgrammeByStandardUIdResponse.TrainingProgramme = trainingProgramme;

            return this;
        }

        public DetailsViewModelMapperFixture WithApprenticeshipStatus(
            ApprenticeshipStatus status)
        {
            ApiResponse.Apprenticeship.Status = status;
            return this;
        }

        public DetailsViewModelMapperFixture WithApprenticeshipDeliveryModel(DeliveryModel dm)
        {
            ApiResponse.Apprenticeship.DeliveryModel = dm;
            return this;
        }

        public DetailsViewModelMapperFixture WithApprenticeshipConfirmationStatus(
            ConfirmationStatus? status)
        {
            ApiResponse.Apprenticeship.ConfirmationStatus = status;
            return this;
        }

        public DetailsViewModelMapperFixture WithPendingUpdatesForProvider()
        {
            ApiResponse.ApprenticeshipUpdates =
                new List<GetManageApprenticeshipDetailsResponse.ApprenticeshipUpdate>()
                {
                    new()
                    {
                        Id = 1,
                        OriginatingParty = Party.Provider
                    }
                };
            return this;
        }

        public DetailsViewModelMapperFixture WithPendingUpdatesForEmployer()
        {
            ApiResponse.ApprenticeshipUpdates =
                new List<GetManageApprenticeshipDetailsResponse.ApprenticeshipUpdate>()
                {
                    new()
                    {
                        Id = 1,
                        OriginatingParty = Party.Employer
                    }
                };
            return this;
        }

        public DetailsViewModelMapperFixture WithResolvedDataLocks()
        {
            ApiResponse.DataLocks = new List<GetManageApprenticeshipDetailsResponse.DataLock> {
                new()
                {
                    Id = 1,
                    TriageStatus = TriageStatus.Unknown,
                    DataLockStatus = Status.Fail,
                    IsResolved = true
                },
                new()
                {
                    Id = 2,
                    TriageStatus = TriageStatus.Unknown,
                    DataLockStatus = Status.Pass,
                    IsResolved = true
                }
            };
            return this;
        }

        public DetailsViewModelMapperFixture WithUnresolvedAndFailedDataLocks(DataLockErrorCode errorCode = DataLockErrorCode.Dlock07)
        {
            ApiResponse.DataLocks = new List<GetManageApprenticeshipDetailsResponse.DataLock> { new()
            {
                Id = 1,
                TriageStatus = TriageStatus.Unknown,
                DataLockStatus = Status.Fail,
                IsResolved = false,
                ErrorCode = errorCode
            }};
            return this;
        }

        public DetailsViewModelMapperFixture WithAnotherDataLock(DataLockErrorCode errorCode)
        {
            var dataLocks = ApiResponse.DataLocks.ToList();
            dataLocks.Add(new GetManageApprenticeshipDetailsResponse.DataLock
            {
                Id = 1,
                TriageStatus = TriageStatus.Unknown,
                DataLockStatus = Status.Fail,
                IsResolved = false,
                ErrorCode = errorCode
            });

            ApiResponse.DataLocks = dataLocks.AsReadOnly();
            return this;
        }

        public DetailsViewModelMapperFixture WithUnResolvedAndPassingDataLocks()
        {
            ApiResponse.DataLocks = new List<GetManageApprenticeshipDetailsResponse.DataLock> { new()
            {
                Id = 1,
                TriageStatus = TriageStatus.Unknown,
                DataLockStatus = Status.Pass,
                IsResolved = false
            }};
            return this;
        }

        public DetailsViewModelMapperFixture WithUnResolvedDataLocksInTriage(TriageStatus triageStatus)
        {
            ApiResponse.DataLocks = new List<GetManageApprenticeshipDetailsResponse.DataLock> { new()
            {
                Id = 1,
                TriageStatus = triageStatus,
                DataLockStatus = Status.Fail,
                IsResolved = false
            }};
            return this;
        }

        public DetailsViewModelMapperFixture WithHasHadDataLockSuccess(bool hasHadDataLockSuccess)
        {
            ApiResponse.Apprenticeship.HasHadDataLockSuccess = hasHadDataLockSuccess;
            return this;
        }

        public DetailsViewModelMapperFixture WithChangeOfPartyRequest(ChangeOfPartyRequestType requestType, ChangeOfPartyRequestStatus status, Party? withParty = null)
        {
            var newApprenticeshipId = Fixture.Create<long>();

            ApiResponse.ChangeOfPartyRequests = new List<GetManageApprenticeshipDetailsResponse.ChangeOfPartyRequest>
            {
                new()
                {
                    Id = 1,
                    ChangeOfPartyType = requestType,
                    OriginatingParty = requestType == ChangeOfPartyRequestType.ChangeEmployer ? Party.Provider : Party.Employer,
                    Status = status,
                    WithParty = withParty,
                    NewApprenticeshipId = newApprenticeshipId
                }
            };

            _encodingService.Setup(x => x.Encode(It.Is<long>(id => id == newApprenticeshipId), EncodingType.ApprenticeshipId))
                .Returns(EncodedNewApprenticeshipId);

            return this;
        }

        public DetailsViewModelMapperFixture WithOverlappingTrainingDateRequests(OverlappingTrainingDateRequestStatus status)
        {
            var draftApprenticeshipId = Fixture.Create<long>();
            var previousApprenticeshipId = Fixture.Create<long>();

            ApiResponse.OverlappingTrainingDateRequest = new List<ApprenticeshipOverlappingTrainingDateRequest>
            {
                new()
                {
                    Id = 1,
                    DraftApprenticeshipId = draftApprenticeshipId,
                    PreviousApprenticeshipId = previousApprenticeshipId,
                    Status = status,
                    ResolutionType = null,
                    ActionedOn = null
                }
            };

            return this;
        }

        public DetailsViewModelMapperFixture WithChangeOfEmployerChain()
        {
            var newApprenticeshipId = Fixture.Create<long>();

            ApiResponse.ChangeOfEmployerChain = new List<GetManageApprenticeshipDetailsResponse.ChangeOfEmployerLink>
            {
                new()
                {
                    ApprenticeshipId = newApprenticeshipId,
                    EmployerName = Fixture.Create<string>(),
                    StartDate = Fixture.Create<DateTime>(),
                    EndDate = Fixture.Create<DateTime>(),
                    StopDate = Fixture.Create<DateTime>(),
                    CreatedOn = Fixture.Create<DateTime>()
                }
            };

            _encodingService.Setup(x => x.Encode(It.Is<long>(id => id == newApprenticeshipId), EncodingType.ApprenticeshipId))
                .Returns(EncodedNewApprenticeshipId);

            return this;
        }

        public DetailsViewModelMapperFixture WithPreviousApprenticeship(bool sameProvider)
        {
            ApiResponse.Apprenticeship.ContinuationOfId = Fixture.Create<long>();
            ApiResponse.Apprenticeship.PreviousProviderId = sameProvider ? ApiResponse.Apprenticeship.ProviderId : ApiResponse.Apprenticeship.ProviderId + 1;

            _encodingService.Setup(x => x.Encode(It.Is<long>(id => id == ApiResponse.Apprenticeship.ContinuationOfId), EncodingType.ApprenticeshipId))
                .Returns(EncodedPreviousApprenticeshipId);

            return this;
        }

        public DetailsViewModelMapperFixture WithoutPreviousApprenticeship()
        {
            ApiResponse.Apprenticeship.ContinuationOfId = null;
            ApiResponse.Apprenticeship.PreviousProviderId = null;
            return this;
        }

        public DetailsViewModelMapperFixture WithNextApprenticeship()
        {
            ApiResponse.Apprenticeship.ContinuedById = Fixture.Create<long>();

            _encodingService.Setup(x => x.Encode(It.Is<long>(id => id == ApiResponse.Apprenticeship.ContinuedById), EncodingType.ApprenticeshipId))
                .Returns(EncodedNextApprenticeshipId);

            return this;
        }

        public DetailsViewModelMapperFixture WithoutNextApprenticeship()
        {
            ApiResponse.Apprenticeship.ContinuedById = null;
            return this;
        }

        public DetailsViewModelMapperFixture WithEmailPopulated(string email)
        {
            ApiResponse.Apprenticeship.Email = email;
            return this;
        }

        public DetailsViewModelMapperFixture WithEmailShouldBePresentPopulated(bool present)
        {
            ApiResponse.Apprenticeship.EmailShouldBePresent = present;
            return this;
        }

        public DetailsViewModelMapperFixture WithFreezeStatus(PaymentsStatusResponse paymentStatus)
        {
            ApiResponse.PaymentsStatus = paymentStatus;

            return this;
        }

        public DetailsViewModelMapperFixture WithEmployerVerificationStatus(int? status, string notes)
        {
            ApiResponse.Apprenticeship.EmployerVerificationStatus = status;
            ApiResponse.Apprenticeship.EmployerVerificationNotes = notes;
            return this;
        }
    }
}