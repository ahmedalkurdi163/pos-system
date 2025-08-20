using AutoMapper;
using Domain.Constract;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager; // Role manager to handle role-related operations
        private readonly IMapper _mapper; // Mapper for converting entities to DTOs and vice versa
        private readonly ILogger<RoleService> _logger; // Logger for logging events and errors

        public RoleService(RoleManager<IdentityRole> roleManager, IMapper mapper, ILogger<RoleService> logger)
        {
            _roleManager = roleManager;
            _mapper = mapper;
            _logger = logger;
        }

        // Fetch all roles from the database
        public async Task<List<RoleResponse>> GetAllRolesAsync()
        {
            _logger.LogInformation("Fetching all roles");
            var roles = await _roleManager.Roles.ToListAsync();
            return _mapper.Map<List<RoleResponse>>(roles);
        }

        // Fetch a role by its ID
        public async Task<RoleResponse> GetRoleByIdAsync(string roleId)
        {
            _logger.LogInformation("Fetching role by ID: {RoleId}", roleId);
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                _logger.LogError("Role not found");
                throw new Exception("Role not found");
            }
            return _mapper.Map<RoleResponse>(role);
        }

        // Create a new role
        public async Task<RoleResponse> CreateRoleAsync(RoleRequest request)
        {
            _logger.LogInformation("Creating new role");
            var role = new IdentityRole { Name = request.Name }; // Create a new role object
            var result = await _roleManager.CreateAsync(role); // Save the role to the database

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to create role: {Errors}", errors);
                throw new Exception($"Failed to create role: {errors}");
            }

            _logger.LogInformation("Role created successfully");
            return _mapper.Map<RoleResponse>(role); // Map and return the created role
        }

        // Update an existing role
        public async Task UpdateRoleAsync(string roleId, RoleRequest request)
        {
            _logger.LogInformation("Updating role with ID: {RoleId}", roleId);
            var role = await _roleManager.FindByIdAsync(roleId); // Fetch the role by ID

            if (role == null)
            {
                _logger.LogError("Role not found");
                throw new Exception("Role not found");
            }

            role.Name = request.Name; // Update the role's name
            var result = await _roleManager.UpdateAsync(role); // Save the changes to the database

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to update role: {Errors}", errors);
                throw new Exception($"Failed to update role: {errors}");
            }

            _logger.LogInformation("Role updated successfully");
        }

        // Delete a role by its ID
        public async Task DeleteRoleAsync(string roleId)
        {
            _logger.LogInformation("Deleting role with ID: {RoleId}", roleId);
            var role = await _roleManager.FindByIdAsync(roleId); // Fetch the role by ID

            if (role == null)
            {
                _logger.LogError("Role not found");
                throw new Exception("Role not found");
            }

            var result = await _roleManager.DeleteAsync(role); // Delete the role from the database

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to delete role: {Errors}", errors);
                throw new Exception($"Failed to delete role: {errors}");
            }

            _logger.LogInformation("Role deleted successfully");
        }
    }

}
