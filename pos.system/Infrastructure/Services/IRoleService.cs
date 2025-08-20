using Domain.Constract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public interface IRoleService
    {
        Task<List<RoleResponse>> GetAllRolesAsync();
        Task<RoleResponse> GetRoleByIdAsync(string roleId);
        Task<RoleResponse> CreateRoleAsync(RoleRequest request);
        Task UpdateRoleAsync(string roleId, RoleRequest request);
        Task DeleteRoleAsync(string roleId);
    }
}
