using FluentAssertions;
using Oms.Domain.Enums;

namespace Oms.Domain.Tests.Enums;

public class PermissionTests
{
    [Fact]
    public void BasicUser_HasOnlyReadPermission()
    {
        // Arrange
        var permissions = Permission.BasicUser;

        // Assert
        permissions.HasFlag(Permission.Read).Should().BeTrue();
        permissions.HasFlag(Permission.Write).Should().BeFalse();
        permissions.HasFlag(Permission.Delete).Should().BeFalse();
        permissions.HasFlag(Permission.ManageUsers).Should().BeFalse();
    }

    [Fact]
    public void OrderManager_HasReadWriteManageOrders()
    {
        // Arrange
        var permissions = Permission.OrderManager;

        // Assert
        permissions.HasFlag(Permission.Read).Should().BeTrue();
        permissions.HasFlag(Permission.Write).Should().BeTrue();
        permissions.HasFlag(Permission.ManageOrders).Should().BeTrue();
        permissions.HasFlag(Permission.Delete).Should().BeFalse();
        permissions.HasFlag(Permission.ManageUsers).Should().BeFalse();
    }

    [Fact]
    public void Admin_HasAllPermissions()
    {
        // Arrange
        var permissions = Permission.Admin;

        // Assert
        permissions.HasFlag(Permission.Read).Should().BeTrue();
        permissions.HasFlag(Permission.Write).Should().BeTrue();
        permissions.HasFlag(Permission.Delete).Should().BeTrue();
        permissions.HasFlag(Permission.ManageUsers).Should().BeTrue();
        permissions.HasFlag(Permission.ManageOrders).Should().BeTrue();
        permissions.HasFlag(Permission.ViewReports).Should().BeTrue();
    }

    [Fact]
    public void CombinePermissions_WithBitwiseOr()
    {
        // Arrange — grant Read and ViewReports
        var permissions = Permission.Read | Permission.ViewReports;

        // Assert
        permissions.HasFlag(Permission.Read).Should().BeTrue();
        permissions.HasFlag(Permission.ViewReports).Should().BeTrue();
        permissions.HasFlag(Permission.Write).Should().BeFalse();
    }

    [Fact]
    public void RevokePermission_WithBitwiseAndNot()
    {
        // Arrange — start with Admin, revoke Delete
        var permissions = Permission.Admin & ~Permission.Delete;

        // Assert
        permissions.HasFlag(Permission.Read).Should().BeTrue();
        permissions.HasFlag(Permission.Write).Should().BeTrue();
        permissions.HasFlag(Permission.Delete).Should().BeFalse();
        permissions.HasFlag(Permission.ManageUsers).Should().BeTrue();
    }

    [Fact]
    public void CheckSpecificPermission_WithBitwiseAnd()
    {
        // Arrange
        var permissions = Permission.OrderManager;

        // Act — check if ManageOrders is granted
        var canManageOrders = (permissions & Permission.ManageOrders) == Permission.ManageOrders;
        var canDelete = (permissions & Permission.Delete) == Permission.Delete;

        // Assert
        canManageOrders.Should().BeTrue();
        canDelete.Should().BeFalse();
    }
}
