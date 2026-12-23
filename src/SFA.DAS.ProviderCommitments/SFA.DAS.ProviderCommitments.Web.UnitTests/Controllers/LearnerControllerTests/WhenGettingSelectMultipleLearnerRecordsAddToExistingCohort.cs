using Microsoft.AspNetCore.Routing;
using SFA.DAS.CommitmentsV2.Shared.Interfaces;
using SFA.DAS.ProviderCommitments.Web.Controllers;
using SFA.DAS.ProviderCommitments.Web.Models.Cohort;
using SFA.DAS.ProviderCommitments.Web.Models.Learners;

namespace SFA.DAS.ProviderCommitments.Web.UnitTests.Controllers.LearnerControllerTests;

[TestFixture]
public class WhenGettingSelectMultipleLearnerRecordsAddToExistingCohort
{
    private Mock<IModelMapper> _modelMapper;
    private SelectMultipleLearnerRecordsAddToExistingCohortRequest _request;
    private SelectMultipleLearnerRecordsRequest _redirectRequest;
    private LearnerController _sut;

    [SetUp]
    public void Arrange()
    {
        var fixture = new Fixture();
        _request = fixture.Create<SelectMultipleLearnerRecordsAddToExistingCohortRequest>();
        _redirectRequest = fixture.Create<SelectMultipleLearnerRecordsRequest>();

        _modelMapper = new Mock<IModelMapper>();
        _modelMapper
            .Setup(x => x.Map<SelectMultipleLearnerRecordsRequest>(_request))
            .ReturnsAsync(_redirectRequest);

        _sut = new LearnerController(_modelMapper.Object);
    }

    [TearDown]
    public void TearDown() => _sut?.Dispose();

    [Test]
    public async Task ThenCallsModelMapper()
    {
        await _sut.SelectMultipleLearnerRecordsAddToExistingCohort(_request);

        _modelMapper.Verify(x => x.Map<SelectMultipleLearnerRecordsRequest>(_request), Times.Once);
    }

    [Test]
    public async Task ThenRedirectsToSelectMultipleLearnerRecords_WithMappedRouteValues()
    {
        var result = await _sut.SelectMultipleLearnerRecordsAddToExistingCohort(_request);

        var redirect = result.Should().BeOfType<RedirectToActionResult>().Subject;
        redirect.ActionName.Should().Be("SelectMultipleLearnerRecords");
        redirect.ControllerName.Should().BeNull();
        redirect.RouteValues.Should().BeEquivalentTo(new RouteValueDictionary(_redirectRequest));
    }
}
