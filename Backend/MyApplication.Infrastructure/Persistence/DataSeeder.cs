using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApplication.Domain.Entities;
using MyApplication.Domain.Enums;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence;

public sealed class DataSeeder
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public DataSeeder(ApplicationDbContext dbContext, RoleManager<ApplicationRole> roleManager)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        await EnsureRoleAsync("Administrator", "Full system access");
        await EnsureRoleAsync("User", "Standard application access");

        foreach (var code in Enum.GetValues<PermissionActionCode>())
        {
            if (!await _dbContext.PermissionActions.AnyAsync(entity => entity.Code == code, cancellationToken))
            {
                _dbContext.PermissionActions.Add(new PermissionAction(code));
            }
        }

        var department = await EnsureDepartmentAsync("System", "SYSTEM");
        var module = await EnsureModuleAsync("Administration", "ADMINISTRATION");
        var rolePage = await EnsurePageAsync(module.Id, "Role Management", "ADMINISTRATION.ROLES", "/administration/roles");

        await _dbContext.SaveChangesAsync(cancellationToken);

        var administrator = await _roleManager.FindByNameAsync("Administrator")
            ?? throw new InvalidOperationException("Administrator role could not be found.");

        var actions = await _dbContext.PermissionActions.ToDictionaryAsync(
            entity => entity.Code,
            cancellationToken);

        foreach (var action in Enum.GetValues<PermissionActionCode>())
        {
            var exists = await _dbContext.RolePagePermissions.AnyAsync(entity =>
                entity.RoleId == administrator.Id &&
                entity.PageId == rolePage.Id &&
                entity.PermissionActionId == actions[action].Id,
                cancellationToken);

            if (!exists)
            {
                _dbContext.RolePagePermissions.Add(new RolePagePermission(
                    administrator.Id,
                    rolePage.Id,
                    actions[action].Id));
            }
        }

        if (!await _dbContext.RoleDataAccesses.AnyAsync(entity => entity.RoleId == administrator.Id, cancellationToken))
        {
            _dbContext.RoleDataAccesses.Add(new RoleDataAccess(administrator.Id, DataAccessMode.All));
        }

        var userRole = await _roleManager.FindByNameAsync("User")
            ?? throw new InvalidOperationException("User role could not be found.");

        if (!await _dbContext.RoleDataAccesses.AnyAsync(entity => entity.RoleId == userRole.Id, cancellationToken))
        {
            _dbContext.RoleDataAccesses.Add(new RoleDataAccess(userRole.Id, DataAccessMode.Selected));
        }

        if (!await _dbContext.RoleDepartmentAccesses.AnyAsync(entity =>
            entity.RoleId == userRole.Id && entity.DepartmentId == department.Id,
            cancellationToken))
        {
            _dbContext.RoleDepartmentAccesses.Add(new RoleDepartmentAccess(userRole.Id, department.Id));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureRoleAsync(string name, string description)
    {
        if (await _roleManager.FindByNameAsync(name) is not null)
        {
            return;
        }

        var result = await _roleManager.CreateAsync(new ApplicationRole(name) { Description = description });
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Unable to seed role '{name}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }
    }

    private async Task<Department> EnsureDepartmentAsync(string name, string code)
    {
        var department = await _dbContext.Departments.FirstOrDefaultAsync(entity => entity.Code == code);
        if (department is not null) return department;

        department = new Department(name, code);
        _dbContext.Departments.Add(department);
        await _dbContext.SaveChangesAsync();
        return department;
    }

    private async Task<Module> EnsureModuleAsync(string name, string code)
    {
        var module = await _dbContext.Modules.FirstOrDefaultAsync(entity => entity.Code == code);
        if (module is not null) return module;

        module = new Module(name, code);
        _dbContext.Modules.Add(module);
        await _dbContext.SaveChangesAsync();
        return module;
    }

    private async Task<Page> EnsurePageAsync(Guid moduleId, string name, string pageCode, string routePath)
    {
        var page = await _dbContext.Pages.FirstOrDefaultAsync(entity => entity.PageCode == pageCode);
        if (page is not null) return page;

        page = new Page(moduleId, name, pageCode, routePath);
        _dbContext.Pages.Add(page);
        await _dbContext.SaveChangesAsync();
        return page;
    }
}
