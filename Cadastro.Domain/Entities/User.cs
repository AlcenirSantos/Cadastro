using System;
using System.Collections.Generic;
using System.Text;

namespace Cadastro.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public int CompanyId { get; set; }
        public virtual Company Company { get; set; } = default!;
    }
}
