using System;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.5");

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.RefreshToken", b =>
        {
            b.Property<Guid>("Id")
                .HasColumnType("char(36)");

            b.Property<DateTime>("ExpiresAt")
                .HasColumnType("datetime(6)");

            b.Property<DateTime?>("RevokedAt")
                .HasColumnType("datetime(6)");

            b.Property<string>("Token")
                .IsRequired()
                .HasMaxLength(64)
                .HasColumnType("varchar(64)");

            b.Property<Guid>("UserId")
                .HasColumnType("char(36)");

            b.HasKey("Id");

            b.HasIndex("Token")
                .IsUnique();

            b.HasIndex("UserId", "ExpiresAt");

            b.ToTable("RefreshTokens");
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.TaskItem", b =>
        {
            b.Property<Guid>("Id")
                .HasColumnType("char(36)");

            b.Property<DateTime?>("CompletedAt")
                .HasColumnType("datetime(6)");

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("CreatedBy")
                .HasColumnType("char(36)");

            b.Property<string>("CustomTypeName")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            b.Property<string>("FailureReason")
                .HasMaxLength(1000)
                .HasColumnType("varchar(1000)");

            b.Property<string>("InputData")
                .IsRequired()
                .HasMaxLength(10000)
                .HasColumnType("varchar(10000)");

            b.Property<string>("OutputData")
                .HasMaxLength(50000)
                .HasColumnType("varchar(50000)");

            b.Property<DateTime?>("StartedAt")
                .HasColumnType("datetime(6)");

            b.Property<int>("Status")
                .HasColumnType("int");

            b.Property<int>("Type")
                .HasColumnType("int");

            b.Property<DateTime?>("UpdatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("UpdatedBy")
                .HasColumnType("char(36)");

            b.Property<Guid>("UserId")
                .HasColumnType("char(36)");

            b.HasKey("Id");

            b.HasIndex("UserId", "CreatedAt");

            b.HasIndex("UserId", "Status");

            b.ToTable("TaskItems");
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.TaskResult", b =>
        {
            b.Property<Guid>("Id")
                .HasColumnType("char(36)");

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("CreatedBy")
                .HasColumnType("char(36)");

            b.Property<string>("ModelName")
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            b.Property<string>("OutputData")
                .IsRequired()
                .HasMaxLength(50000)
                .HasColumnType("varchar(50000)");

            b.Property<long?>("ProcessingTimeMs")
                .HasColumnType("bigint");

            b.Property<Guid>("TaskItemId")
                .HasColumnType("char(36)");

            b.Property<int?>("TokensUsed")
                .HasColumnType("int");

            b.Property<DateTime?>("UpdatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("UpdatedBy")
                .HasColumnType("char(36)");

            b.HasKey("Id");

            b.HasIndex("TaskItemId")
                .IsUnique();

            b.ToTable("TaskResults");
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.User", b =>
        {
            b.Property<Guid>("Id")
                .HasColumnType("char(36)");

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("CreatedBy")
                .HasColumnType("char(36)");

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(320)
                .HasColumnType("varchar(320)");

            b.Property<bool>("IsActive")
                .HasColumnType("tinyint(1)");

            b.Property<DateTime?>("LastLoginAt")
                .HasColumnType("datetime(6)");

            b.Property<string>("PasswordHash")
                .IsRequired()
                .HasMaxLength(512)
                .HasColumnType("varchar(512)");

            b.Property<int>("Role")
                .HasColumnType("int");

            b.Property<DateTime?>("UpdatedAt")
                .HasColumnType("datetime(6)");

            b.Property<Guid?>("UpdatedBy")
                .HasColumnType("char(36)");

            b.Property<string>("Username")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            b.HasKey("Id");

            b.HasIndex("Email")
                .IsUnique();

            b.HasIndex("Username")
                .IsUnique();

            b.ToTable("Users");
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.RefreshToken", b =>
        {
            b.HasOne("AI.TaskProcessingPlatform.Domain.Entities.User", null)
                .WithMany("RefreshTokens")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.TaskResult", b =>
        {
            b.HasOne("AI.TaskProcessingPlatform.Domain.Entities.TaskItem", null)
                .WithOne("Result")
                .HasForeignKey("AI.TaskProcessingPlatform.Domain.Entities.TaskResult", "TaskItemId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.TaskItem", b =>
        {
            b.Navigation("Result");
        });

        modelBuilder.Entity("AI.TaskProcessingPlatform.Domain.Entities.User", b =>
        {
            b.Navigation("RefreshTokens");
        });
    }
}
