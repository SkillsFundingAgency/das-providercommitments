using System.ComponentModel;
using SFA.DAS.CommitmentsV2.Shared.Extensions;
using SFA.DAS.CommitmentsV2.Types;
using SFA.DAS.ProviderCommitments.Web.ModelBinding;

namespace SFA.DAS.ProviderCommitments.Web.Models.Apprentice
{
    public class DetailsViewModel : IAuthorizationContextModel
    {
        public long ProviderId { get; set; }
        public string ApprenticeshipHashedId { get; set; }
        public string ApprenticeName { get; set; }
        public string Employer { get; set; }
        public string Reference { get; set; }
        public ApprenticeshipStatus Status { get; set; }
        public DateTime? StopDate { get; set; }
        public DateTime? PauseDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string AgreementId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Uln { get; set; }
        public string CourseName { get; set; }
        public string Version { get; set; }
        public string Option { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProviderRef { get; set; }
        public decimal Cost { get; set; }
        public decimal? TrainingPrice { get; set; }
        public decimal? EndPointAssessmentPrice { get; set; }
        public bool AllowEditApprentice { get; set; }
        public bool HasProviderPendingUpdate { get; set; }
        public bool HasEmployerPendingUpdate { get; set; }
        public DataLockSummaryStatus DataLockStatus { get; set; }
        public bool HasPendingChangeOfPartyRequest { get; set; }
        public bool HasPendingOverlappingTrainingDateRequest { get; set; }
        public Party? PendingChangeOfPartyRequestWithParty { get; set; }
        public bool HasContinuation { get; set; }
        public bool ShowChangeEmployerLink => !HasContinuation && Status != ApprenticeshipStatus.Completed;

        public List<EmployerHistory> EmployerHistory { get; set; }

        public bool SuppressDataLockStatusReviewLink => HasEmployerPendingUpdate || HasProviderPendingUpdate;

        public bool ShowActionRequiredBanner =>
            HasPendingChangeOfPartyRequest && PendingChangeOfPartyRequestWithParty == Party.Provider ||
            HasEmployerPendingUpdate ||
            DataLockStatus == DetailsViewModel.DataLockSummaryStatus.HasUnresolvedDataLocks;

        public bool ShowChangesToThisApprenticeshipBanner =>
            HasPendingChangeOfPartyRequest && PendingChangeOfPartyRequestWithParty == Party.Employer ||
            HasProviderPendingUpdate ||
            DataLockStatus == DataLockSummaryStatus.AwaitingTriage;

        public TriageOption AvailableTriageOption { get; set; }
        public ConfirmationStatus? ConfirmationStatus { get; set; }
        public string Email { get; set; }
        public bool EmailShouldBePresent { get; set; }
        public bool ShowChangeVersionLink { get; set; }
        public bool HasOptions { get; set; }
        public bool SingleOption { get; set; }
        public bool EmailAddressConfirmedByApprentice { get; set; }

        public bool CanResendInvitation => !string.IsNullOrEmpty(Email) && !EmailAddressConfirmedByApprentice &&
                                           Status != ApprenticeshipStatus.Stopped;

        public DeliveryModel? DeliveryModel { get; set; }
        public int? EmploymentPrice { get; set; }
        public string EmploymentPriceDisplay => EmploymentPrice?.ToGdsCostFormat() ?? string.Empty;
        public DateTime? EmploymentEndDate { get; set; }
        public string EmploymentEndDateDisplay => EmploymentEndDate?.ToGdsFormatWithoutDay() ?? string.Empty;
        public bool? RecognisePriorLearning { get; set; }
        public int? TrainingTotalHours { get; set; }
        public string TrainingTotalHoursDisplay => $"{TrainingTotalHours} hours";
        public int? DurationReducedBy { get; set; }
        public string DurationReducedByDisplay => $"{DurationReducedBy} weeks";
        public int? DurationReducedByHours { get; set; }
        public string DurationReducedByHoursDisplay => $"{DurationReducedByHours} hours";
        public int? PriceReducedBy { get; set; }
        public bool HasMultipleDeliveryModelOptions { get; set; }
        public string EmploymentStatus { get; set; }
        public Common.Domain.Types.LearningType? LearningType { get; set; }
        public HiringPaymentStatus? HiringPaymentStatus { get; set; }

        public string HiringPaymentStatusDescription =>
            HiringPaymentStatus is { } status && Enum.IsDefined(typeof(HiringPaymentStatus), status)
                ? status.GetDescription()
                : string.Empty;

        public bool ShowHiringPaymentContactUsLink =>
            HiringPaymentStatus is Apprentice.HiringPaymentStatus.PreEmploymentVerificationFailed
                or Apprentice.HiringPaymentStatus.FirstInstalmentEmploymentVerificationFailed
                or Apprentice.HiringPaymentStatus.SecondInstalmentEmploymentVerificationFailed;
        
        public enum DataLockSummaryStatus
        {
            None,
            AwaitingTriage,
            HasUnresolvedDataLocks
        }

        public enum TriageOption
        {
            Restart,
            Update,
            Both
        }

        public bool HasChangeHistory { get; set; }
        public bool HasUnacknowledgedInvalidIlrChanges { get; set; }
        public bool HasUnacknowledgedDeclinedChanges { get; set; }
        public bool PaymentsPaused { get; set; }
        public string PausedReason { get; set; }
    }

    public class EmployerHistory
    {
        public string EmployerName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string HashedApprenticeshipId { get; set; }
        public bool ShowLink { get; set; }
    }

    public enum HiringPaymentStatus : short
    {
        [Description("Checking apprentice is a new employee")]
        PreEmploymentVerificationInProgress = 1,
        [Description("Checking apprentice is a new employee")]
        PassedPreEmploymentCheck = 2,
        [Description("Not eligible: not a new employee")]
        FailedPreEmploymentCheck = 3,
        [Description("Eligible for first payment")]
        EligibleForFirstPayment = 4,
        [Description("Not eligible: not employed")]
        IneligibleForFirstPayment = 5,
        [Description("Eligible for second payment")]
        EligibleForSecondPayment = 6,
        [Description("Not eligible for second payment: not employed")]
        IneligibleForSecondPayment = 7,
        [Description("Could not complete pre-employment checks:")]
        PreEmploymentVerificationFailed = 8,
        [Description("Could not complete employment checks:")]
        FirstInstalmentEmploymentVerificationFailed = 9,
        [Description("Could not complete employment checks:")]
        SecondInstalmentEmploymentVerificationFailed = 10,
        [Description("Checking eligibility for second payment")]
        CheckingEligibilityForSecondPayment = 11
    }
}