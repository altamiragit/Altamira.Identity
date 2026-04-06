using Altamira.Identity.Application.Exceptions;
using Altamira.Identity.Application.Services;
using Altamira.Identity.Core.Entities;
using Altamira.Identity.Core.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace Altamira.Identity.Tests;

public class RoleServiceTests
{
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly ICurrentUserContext _currentUser = Substitute.For<ICurrentUserContext>();
    private readonly IAuditLogger _audit = Substitute.For<IAuditLogger>();
    private readonly RoleService _sut;

    private readonly Guid _tenantId = Guid.NewGuid();

    public RoleServiceTests()
    {
        _sut = new RoleService(_userRepo, _currentUser, _audit);
    }

    private AppUser CreateTarget() => new()
    {
        Id = Guid.NewGuid(),
        EntraObjectId = "oid-target",
        Email = "target@test.com",
        DisplayName = "Target",
        TenantId = _tenantId,
        Roles = new List<UserRole>()
    };

    [Fact]
    public async Task AssignRoleAsync_TenantAdminAssignsUserRole_Succeeds()
    {
        _currentUser.IsSuperAdmin.Returns(false);
        _currentUser.HasRole(RoleType.TenantAdmin).Returns(true);
        _currentUser.TenantId.Returns(_tenantId);

        var target = CreateTarget();
        _userRepo.GetByIdAsync(target.Id, Arg.Any<CancellationToken>()).Returns(target);

        await _sut.AssignRoleAsync(target.Id, RoleType.User);

        target.Roles.Should().ContainSingle(r => r.Role == RoleType.User);
        await _userRepo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AssignRoleAsync_TenantAdminPromotesToSuperAdmin_ThrowsForbidden()
    {
        _currentUser.IsSuperAdmin.Returns(false);
        _currentUser.HasRole(RoleType.TenantAdmin).Returns(true);
        _currentUser.TenantId.Returns(_tenantId);

        var target = CreateTarget();
        _userRepo.GetByIdAsync(target.Id, Arg.Any<CancellationToken>()).Returns(target);

        var act = () => _sut.AssignRoleAsync(target.Id, RoleType.SuperAdmin);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task AssignRoleAsync_CrossTenantAssignment_ThrowsForbidden()
    {
        _currentUser.IsSuperAdmin.Returns(false);
        _currentUser.HasRole(RoleType.TenantAdmin).Returns(true);
        _currentUser.TenantId.Returns(Guid.NewGuid()); // different tenant

        var target = CreateTarget();
        _userRepo.GetByIdAsync(target.Id, Arg.Any<CancellationToken>()).Returns(target);

        var act = () => _sut.AssignRoleAsync(target.Id, RoleType.User);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task AssignRoleAsync_DuplicateRole_IsIdempotent()
    {
        _currentUser.IsSuperAdmin.Returns(true);

        var target = CreateTarget();
        target.Roles.Add(new UserRole { UserId = target.Id, Role = RoleType.User });
        _userRepo.GetByIdAsync(target.Id, Arg.Any<CancellationToken>()).Returns(target);

        await _sut.AssignRoleAsync(target.Id, RoleType.User);

        target.Roles.Count(r => r.Role == RoleType.User).Should().Be(1);
        await _userRepo.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
