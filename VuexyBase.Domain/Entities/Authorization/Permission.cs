using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Enums.Authorization;

namespace VuexyBase.Domain.Entities.Authorization
{
    public class Permission
    {
        public int Id { get; set; }

        public Module Module { get; set; }   // بدل string
        public ActionType Action { get; set; }   // بدل string

        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
