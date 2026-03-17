using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Cadastro.Domain.Entities;

namespace Cadastro.Data.Mappings
{
    public class UserMapConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("t_user");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
            builder.Property(x => x.Email).HasColumnName("email").IsRequired().HasMaxLength(100);
            builder.Property(x => x.Password).HasColumnName("password").IsRequired().HasMaxLength(255);
            builder.Property(x => x.CompanyId).HasColumnName("company_id").IsRequired();
            builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(c => c.Company)
                .WithMany(cm => cm.Users)
                .HasForeignKey(c => c.CompanyId);
        }
    }
}
