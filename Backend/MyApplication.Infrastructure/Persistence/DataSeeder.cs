using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApplication.Domain.Entities;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence;

public sealed class DataSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public DataSeeder(
        ApplicationDbContext dbContext,
        RoleManager<ApplicationRole> roleManager)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        await EnsureRoleAsync("Administrator", "Full system access");
        await EnsureRoleAsync("User", "Standard application access");

        var adminRole = await _roleManager.FindByNameAsync("Administrator");
        if (adminRole is null)
        {
            throw new InvalidOperationException("The Administrator role could not be found.");
        }

        var module = await EnsureModuleAsync("Administration", "ADMINISTRATION", "Administrative features");
        var page = await EnsurePageAsync(module.Id, "Role Management", "/administration/roles", "Manage application roles");
        var permissions = new[]
        {
            await EnsurePermissionAsync(page.Id, "View Roles", "ADMINISTRATION.ROLES.VIEW"),
            await EnsurePermissionAsync(page.Id, "Create Roles", "ADMINISTRATION.ROLES.CREATE"),
            await EnsurePermissionAsync(page.Id, "Update Roles", "ADMINISTRATION.ROLES.UPDATE"),
            await EnsurePermissionAsync(page.Id, "Delete Roles", "ADMINISTRATION.ROLES.DELETE"),
            await EnsurePermissionAsync(page.Id, "Export Roles", "ADMINISTRATION.ROLES.EXPORT"),
            await EnsurePermissionAsync(page.Id, "Approve Roles", "ADMINISTRATION.ROLES.APPROVE")
        };

        foreach (var permission in permissions)
        {
            var exists = await _dbContext.RolePermissions
                .AnyAsync(entity =>
                    entity.RoleId == adminRole.Id &&
                    entity.PermissionId == permission.Id,
                    cancellationToken);

            if (!exists)
            {
                _dbContext.RolePermissions.Add(new RolePermission(adminRole.Id, permission.Id));
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoleAsync(string name, string description)
    {
        var role = await _roleManager.FindByNameAsync(name);
        if (role is not null)
        {
            return;
        }

        var result = await _roleManager.CreateAsync(new ApplicationRole(name)
        {
            Description = description
        });

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Unable to seed role '{name}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }
    }

    private async Task<ModuleDefinition> EnsureModuleAsync(string name, string code, string description)
    {
        var module = await _dbContext.Modules.FirstOrDefaultAsync(entity => entity.Code == code);
        if (module is not null)
        {
            return module;
        }

        module = new ModuleDefinition(name, code, description);
        _dbContext.Modules.Add(module);
        await _dbContext.SaveChangesAsync();
        return module;
    }

    private async Task<PageDefinition> EnsurePageAsync(Guid moduleId, string name, string route, string description)
    {
        var page = await _dbContext.Pages.FirstOrDefaultAsync(entity =>
            entity.ModuleId == moduleId && entity.Route == route);
        if (page is not null)
        {
            return page;
        }

        page = new PageDefinition(moduleId, name, route, description);
        _dbContext.Pages.Add(page);
        await _dbContext.SaveChangesAsync();
        return page;
    }

    private async Task<Permission> EnsurePermissionAsync(Guid pageId, string name, string code)
    {
        var permission = await _dbContext.Permissions.FirstOrDefaultAsync(entity => entity.Code == code);
        if (permission is not null)
        {
            return permission;
        }

        permission = new Permission(pageId, name, code);
        _dbContext.Permissions.Add(permission);
        await _dbContext.SaveChangesAsync();
        return permission;
    }
}
