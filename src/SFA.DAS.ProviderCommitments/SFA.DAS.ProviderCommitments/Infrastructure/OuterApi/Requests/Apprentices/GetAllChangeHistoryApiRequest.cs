using SFA.DAS.ProviderCommitments.Enums;
using System.Collections.Generic;
using System.Net;

namespace SFA.DAS.ProviderCommitments.Infrastructure.OuterApi.Requests.Apprentices;

public class GetAllChangeHistoryApiRequest(
    long providerId,
    int pageNumber = 1,
    int pageSize = Constants.ChangeHistory.NumberOfChangesPerPage,
    long? byAccountId = null, 
    LearningChangeType? byChangeType = null, 
    string searchTerm = null)
    : IGetApiRequest
{
    public long ProviderId { get; } = providerId;
    public int PageNumber { get; } = pageNumber;
    public int PageSize { get; } = pageSize;
    public long? ByAccountId { get; } = byAccountId;
    public LearningChangeType? ByChangeType { get; } = byChangeType;
    public string SearchTerm { get; } = WebUtility.UrlEncode(searchTerm);

    public string GetUrl
    {
        get
        {
            var queryParams = new List<string>
            {
                $"pageNumber={PageNumber}",
                $"pageSize={PageSize}",
                $"ByAccountId={ByAccountId}",
                $"ByChangeType={(byte?)ByChangeType}",
                $"SearchTerm={SearchTerm}"
            };

            return $"provider/{ProviderId}/apprentices/change-history?{string.Join("&", queryParams)}";
        }
    }
}