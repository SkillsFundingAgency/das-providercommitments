using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.Encoding;
using SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Responses.Apprentices;
using Alerts = SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Types.Alerts;
using SFA.DAS.ProviderCommitments.Web.Extensions;
using SFA.DAS.ProviderCommitments.Web.Models.Apprentice;

namespace SFA.DAS.ProviderCommitments.Web.Mappers;

public class ApprenticeshipDetailsToViewModelMapper(IEncodingService encodingService)
    : IMapper<GetApprenticeshipsResponse.ApprenticeshipDetailsResponse, ApprenticeshipDetailsViewModel>
{
    public Task<ApprenticeshipDetailsViewModel> Map(GetApprenticeshipsResponse.ApprenticeshipDetailsResponse source)
    {
        var result = new ApprenticeshipDetailsViewModel
        {
            EncodedApprenticeshipId = encodingService.Encode(source.Id, EncodingType.ApprenticeshipId),
            ApprenticeName = $"{source.FirstName} {source.LastName}",
            Uln = source.Uln,
            EmployerName = source.EmployerName,
            CourseName = source.CourseName,
            PlannedStartDate = source.StartDate,
            PlannedEndDate = source.EndDate,
            ConfirmationStatus = source.ConfirmationStatus,
            Status = source.ApprenticeshipStatus,
            Alerts = (source.Alerts ?? [])
                .Where(x => x != Alerts.IlrChangesPending)
                .Select(x => x.ToAlertDisplayText()),
            ActualStartDate = source.ActualStartDate,
            EmploymentStatus = MapEmploymentStatus(source.EmployerVerificationStatus, source.EmployerVerificationNotes)
        };

        return Task.FromResult(result);
    }

    private static string MapEmploymentStatus(int? status, string notes)
    {
        return status switch
        {
            null => string.Empty,
            0 => string.Empty,
            2 => "Employed",
            3 => "Not employed",
            _ => notes switch
            {
                "NinoAndPAYENotFound" => "Not verified - missing PAYE scheme and invalid NINO",
                "NinoFailure" => "Not Verified - missing or invalid NINO",
                "NinoInvalid" => "Not Verified - missing or invalid NINO",
                "NinoNotFound" => "Not verified - invalid NINO",
                "PAYENotFound" => "Not verified - missing PAYE scheme",
                _ => "Not Verified"
            }
        };
    }
}