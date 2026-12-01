using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Veteriner_Kliniği.Models;

namespace Veteriner_Kliniği.Veri;

public class Uygulama_Context : IdentityDbContext<Kullanıcı>
{
    public Uygulama_Context(DbContextOptions<Uygulama_Context> options) : base(options)
    {
    }

    public DbSet<Klinik> klinikler => Set<Klinik>();
    public DbSet<Çalışma_Saati> çalışma_saatleri => Set<Çalışma_Saati>();
    public DbSet<Hizmet> hizmetler => Set<Hizmet>();
    public DbSet<Uzmanlık> uzmanlıklar => Set<Uzmanlık>();
    public DbSet<Veteriner> veterinerler => Set<Veteriner>();
    public DbSet<Veteriner_Müsaitlik> müsaitlikler => Set<Veteriner_Müsaitlik>();
    public DbSet<Evcil_Hayvan> evcil_hayvanlar => Set<Evcil_Hayvan>();
    public DbSet<Aşı_Kaydı> aşı_kayıtları => Set<Aşı_Kaydı>();
    public DbSet<Randevu> randevular => Set<Randevu>();
    public DbSet<Muayene_Notu> muayene_notları => Set<Muayene_Notu>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Kullanıcı>(e =>
        {
            e.Property(x => x.ad).HasMaxLength(50);
            e.Property(x => x.soyad).HasMaxLength(50);
            e.HasIndex(x => x.mcp_anahtar_özeti);
        });

        builder.Entity<Klinik>().ToTable("klinikler");

        builder.Entity<Çalışma_Saati>(e =>
        {
            e.ToTable("çalışma_saatleri");
            e.HasOne(x => x.klinik).WithMany(x => x.çalışma_saatleri).HasForeignKey(x => x.klinik_id).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.klinik_id, x.gün }).IsUnique();
        });

        builder.Entity<Hizmet>(e =>
        {
            e.ToTable("hizmetler");
            e.Property(x => x.ücret).HasConversion<double>();
            e.HasIndex(x => x.ad).IsUnique();
        });

        builder.Entity<Uzmanlık>(e =>
        {
            e.ToTable("uzmanlıklar");
            e.HasIndex(x => x.ad).IsUnique();
        });

        builder.Entity<Veteriner>(e =>
        {
            e.ToTable("veterinerler");
            e.HasOne(x => x.kullanıcı).WithMany().HasForeignKey(x => x.kullanıcı_id).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => x.kullanıcı_id).IsUnique();
            e.HasMany(x => x.uzmanlıklar).WithMany(x => x.veterinerler).UsingEntity(j => j.ToTable("veteriner_uzmanlıkları"));
            e.HasMany(x => x.hizmetler).WithMany(x => x.veterinerler).UsingEntity(j => j.ToTable("veteriner_hizmetleri"));
        });

        builder.Entity<Veteriner_Müsaitlik>(e =>
        {
            e.ToTable("veteriner_müsaitlikleri");
            e.HasOne(x => x.veteriner).WithMany(x => x.müsaitlikler).HasForeignKey(x => x.veteriner_id).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Evcil_Hayvan>(e =>
        {
            e.ToTable("evcil_hayvanlar");
            e.Property(x => x.kilo).HasConversion<double>();
            e.HasOne(x => x.sahip).WithMany(x => x.evcil_hayvanlar).HasForeignKey(x => x.sahip_id).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Aşı_Kaydı>(e =>
        {
            e.ToTable("aşı_kayıtları");
            e.HasOne(x => x.evcil_hayvan).WithMany(x => x.aşı_kayıtları).HasForeignKey(x => x.evcil_hayvan_id).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Randevu>(e =>
        {
            e.ToTable("randevular");
            e.Property(x => x.ücret).HasConversion<double>();
            e.Property(x => x.durum).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.evcil_hayvan).WithMany(x => x.randevular).HasForeignKey(x => x.evcil_hayvan_id).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.hizmet).WithMany(x => x.randevular).HasForeignKey(x => x.hizmet_id).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.veteriner).WithMany(x => x.randevular).HasForeignKey(x => x.veteriner_id).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.veteriner_id, x.başlangıç });
        });

        builder.Entity<Muayene_Notu>(e =>
        {
            e.ToTable("muayene_notları");
            e.Property(x => x.ölçülen_kilo).HasConversion<double?>();
            e.HasOne(x => x.randevu).WithOne(x => x.muayene_notu).HasForeignKey<Muayene_Notu>(x => x.randevu_id).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
