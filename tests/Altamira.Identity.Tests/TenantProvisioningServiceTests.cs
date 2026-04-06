using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Application.Services;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace Altamira.Identity.Tests;

public class TenantProvisioningServiceTests
{
    private readonly ITenantRepository _tenantRepo = Substitute.For<ITenantRepository>();
    private readonly ICurrentUserContext _currentUser = Substitute.For<ICurrentUserContext>();
    private readonly IAuditLogger _audit = Substitute.For<IAuditLogger>();
    private readonly TenantProvisioningService _sut;

    public TenantProvisioningServiceTests()
    {
        _sut = new TenantProvisioningService(_tenantRepo, _currentUser, _audit);
    }

    [Fact]
    public async Task ProvisionAsync_DuplicateSlug_ThrowsConflictException()
    {
        _currentUser.IsSuperAdmin.Returns(true);
        _tenantRepo.GetBySlugAsync("existing", Arg.Any<CancellationToken>())
            .Returns(new Tenant { Id = Guid.NewGuid(), Slug = "existing", Name = "Existing" });

        var act = () => _sut.ProvisionAsync("New Tenant", "existing");

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task ProvisionAsync_ValidSlug_CreatesTenant()
    {
        _currentUser.IsSuperAdmin.Returns(true);
        _tenantRepo.GetBySlugAsync("new-tenant", Arg.Any<CancellationToken>()).Returns((Tenant?)null);

        var result = await _sut.ProvisionAsync("New Tenant", "new-tenant");

        result.Name.Should().Be("New Tenant");
        result.Slug.Should().Be("new-tenant");
        await _tenantRepo.Received(1).AddAsync(Arg.Any<Tenant>(), Arg.Any<CancellationToken>());
        await _tenantRepo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
