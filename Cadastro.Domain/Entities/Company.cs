using System;
using System.Collections.Generic;
using System.Text;

namespace Cadastro.Domain.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CNPJ { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<User> Users { get; set; } = [];
    }
}
