using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Bajaj.Corporate.Events.Domain
{
    public class User
    {
        public int UserId { get; set; }
        [Required(ErrorMessage = "User Name is required")]
        [MaxLength(100, ErrorMessage = "User Name cannot exceed 100 characters")]
        public string UserName { get; set; } = string.Empty;
        [MaxLength(500, ErrorMessage = "Password cannot exceed 500 characters")]
        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; }

        [ValidateNever]
        public Role? Role { get; set; }

        public Employee? Employee { get; set; }

    }
}