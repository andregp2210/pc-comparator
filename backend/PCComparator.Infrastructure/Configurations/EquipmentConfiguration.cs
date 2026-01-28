using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;

namespace PCComparator.Infrastructure.Configurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipment", t =>
        {
            t.HasCheckConstraint("CK_Equipment_RAMValue", "[RAMValue] > 0");
            t.HasCheckConstraint("CK_Equipment_StorageValue", "[StorageValue] > 0");
            t.HasCheckConstraint("CK_Equipment_WeightValue", "[WeightValue] > 0");
            t.HasCheckConstraint("CK_Equipment_PSUWatts", "[PSUWatts] > 0");
            t.HasCheckConstraint("CK_Equipment_USB2Count", "[USB2Count] >= 0");
            t.HasCheckConstraint("CK_Equipment_USB3Count", "[USB3Count] >= 0");
            t.HasCheckConstraint("CK_Equipment_USBCCount", "[USBCCount] >= 0");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        // RAM
        builder.Property(e => e.RAMValue)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(e => e.RAMUnit)
            .HasConversion<int>()
            .IsRequired();

        // Storage
        builder.Property(e => e.StorageValue)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(e => e.StorageUnit)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(e => e.StorageType)
            .HasConversion<int>()
            .IsRequired();

        // USB Ports
        builder.Property(e => e.USB2Count)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(e => e.USB3Count)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(e => e.USBCCount)
            .IsRequired()
            .HasDefaultValue(0);

        // Weight
        builder.Property(e => e.WeightValue)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(e => e.WeightUnit)
            .HasConversion<int>()
            .IsRequired();

        // Power Supply
        builder.Property(e => e.PSUWatts)
            .IsRequired();

        // Components
        builder.Property(e => e.ProcessorName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.GraphicsCardName)
            .HasMaxLength(200)
            .IsRequired();

        // Performance Score
        builder.Property(e => e.PerformanceScore)
            .HasColumnType("decimal(5,2)")
            .IsRequired(false);

        // Metadata
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(e => e.RAMValue)
            .HasDatabaseName("IX_Equipment_RAMValue");

        builder.HasIndex(e => e.StorageType)
            .HasDatabaseName("IX_Equipment_StorageType");

        builder.HasIndex(e => e.WeightValue)
            .HasDatabaseName("IX_Equipment_WeightValue");

        builder.HasIndex(e => e.PerformanceScore)
            .HasDatabaseName("IX_Equipment_PerformanceScore");

        builder.HasIndex(e => e.IsDeleted)
            .HasDatabaseName("IX_Equipment_IsDeleted")
            .HasFilter("[IsDeleted] = 0");

        // Seed data
        builder.SeedData();
    }
}
