using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Bajaj.Corporate.Events.Domain
{
    public class Role
    {
        public int RoleId { get; set; }
        [Required(ErrorMessage = "Role Name is required")]
        [MaxLength(50, ErrorMessage = "Role Name cannot exceed 50 characters")]
        public string RoleName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Role Name is required")]
        [MaxLength(50, ErrorMessage = "Role Name cannot exceed 50 characters")]
        public string Description { get; set; } = string.Empty;
        public ICollection<User>? Users { get; set; }
    }
}