using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; }
    }
}
