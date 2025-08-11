using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Data.Config
{
    internal class ServiceProviderConfiguration : IEntityTypeConfiguration<ServiceProvider>
    {
        public void Configure(EntityTypeBuilder<ServiceProvider> builder)
        {
            builder.Property(sp => sp.Id)
                .UseIdentityColumn();

            builder.Property(sp => sp.Phone)
                .HasMaxLength(10)
                .IsFixedLength();

            builder.HasQueryFilter(sp => !sp.isDeleted);
        }
    }
}
