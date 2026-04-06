using Altamira.Identity.Application.DTOs;
using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Application.Services;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace Altamira.Identity.Tests;

public class UserProvisioningServiceTests
{
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly ITenantRepository _tenantRepo = Substitute.For<ITenantRepository>();
    private readonly IAuditLogger _audit = Substitute.For<IAuditLogger>();
    private readonly UserProvisioningService _sut;

    public UserProvisioningServiceTests()
    {
        _sut = new UserProvisioningService(_userRepo, _tenantRepo, _audit);
    }

    [Fact]
    public async Task ProvisionAsync_NewUser_CreatesUserWithDefaultRole()
    {
        var tenant = new Tenant { Id = Guid.NewGuid(), Name = "Test", Slug = "test" };
        _tenantRepo.GetBySlugAsync("test", Arg.Any<CancellationToken>()).Returns(tenant);
        _userRepo.GetByEntraObjectIdAsync("oid-1", Arg.Any<CancellationToken>()).Returns((AppUser?)null);

        var request = new ProvisionUserRequest("oid-1", "user@test.com", "Test User", "test", null, null);
        var result = await _sut.ProvisionAsync(request);

        result.Email.Should().Be("user@test.com");
        result.Roles.Should().Contain(RoleType.User);
        await _userRepo.Received(1).AddAsync(Arg.Any<AppUser>(), Arg.Any<CancellationToken>());
        await _userRepo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProvisionAsync_ExistingUser_UpdatesLastLoginOnly()
    {
        var tenant = new Tenant { Id = Guid.NewGuid(), Name = "Test", Slug = "test" };
        var existing = new AppUser
        {
            Id = Guid.NewGuid(),
            EntraObjectId = "oid-1",
            Email = "user@test.com",
            DisplayName = "Test User",
            TenantId = tenant.Id,
            Tenant = tenant,
            Roles = new List<UserRole> { new() { Role = RoleType.User } }
        };
        _userRepo.GetByEntraObjectIdAsync("oid-1", Arg.Any<CancellationToken>()).Returns(existing);

        var request = new ProvisionUserRequest("oid-1", "user@test.com", "Test User", "test", null, null);
        var result = await _sut.ProvisionAsync(request);

        result.Id.Should().Be(existing.Id);
        existing.LastLoginAt.Should().NotBeNull();
        await _userRepo.DidNotReceive().AddAsync(Arg.Any<AppUser>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProvisionAsync_UnknownTenant_ThrowsTenantNotFoundException()
    {
        _userRepo.GetByEntraObjectIdAsync("oid-1", Arg.Any<CancellationToken>()).Returns((AppUser?)null);
        _tenantRepo.GetBySlugAsync("unknown", Arg.Any<CancellationToken>()).Returns((Tenant?)null);

        var request = new ProvisionUserRequest("oid-1", "user@test.com", "Test User", "unknown", null, null);
        var act = () => _sut.ProvisionAsync(request);

        await act.Should().ThrowAsync<TenantNotFoundException>();
    }
}
