using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.Data.Configurations;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> b)
    {
        b.ToTable("ServiceRequests");
        b.HasKey(x => x.Id);
        b.Property(x => x.TrackingNumber).HasMaxLength(20).IsRequired();
        b.HasIndex(x => x.TrackingNumber).IsUnique();
        b.Property(x => x.ServicePrice).HasColumnType("decimal(10,2)");
        b.HasOne(x => x.Service)
            .WithMany(s => s.Requests)
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Client)
            .WithMany(c => c.Requests)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.AssignedEmployee)
            .WithMany(e => e.AssignedRequests)
            .HasForeignKey(x => x.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
        b.HasOne(x => x.Payment)
            .WithOne(p => p.Request)
            .HasForeignKey<Payment>(p => p.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Review)
            .WithOne(r => r.Request)
            .HasForeignKey<Review>(r => r.RequestId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
