using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constract
{
    public class RoleRequest
    {
        public string Name { get; set; }
        /*public string Description { get; set; }*/
    }
    public class RoleResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /*public string Description { get; set; }*/
    }
    public class AssignRoleRequest
    {
        public string RoleName { get; set; }
    }
}
