using Microsoft.EntityFrameworkCore;
using QLGD.DAL.Models;

namespace QLGD.DAL;

public class QLTKContext : DbContext
{
    public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
    public DbSet<GiaoDich> GiaoDiches { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=TestQLTK;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<TaiKhoan>().ToTable("TaiKhoan");
        mb.Entity<TaiKhoan>().HasKey(x => x.STK);
        mb.Entity<TaiKhoan>().Property(x => x.STK).HasMaxLength(10);
        mb.Entity<TaiKhoan>().Property(x => x.TenNH).HasMaxLength(150);
        mb.Entity<TaiKhoan>().Property(x => x.SoDuDauKy).HasColumnType("decimal(18,0)");

        mb.Entity<GiaoDich>().ToTable("GiaoDich");
        mb.Entity<GiaoDich>().Property(x => x.NoiDung).HasMaxLength(255);
        mb.Entity<GiaoDich>().Property(x => x.STK).HasMaxLength(10);
        mb.Entity<GiaoDich>()
          .HasOne(x => x.TaiKhoan)
          .WithMany(x => x.GiaoDiches)
          .HasForeignKey(x => x.STK);

        mb.Entity<TaiKhoan>().HasData(
            new TaiKhoan { STK = "1111111746", TenNH = "VCB - Ngân hàng TMCP Ngoại thương Việt Nam", SoDuDauKy = 200 },
            new TaiKhoan { STK = "1111111812", TenNH = "VietinBank-Ngân hàng TMCP Công Thương Việt Nam", SoDuDauKy = 100 });

        mb.Entity<GiaoDich>().HasData(
            new GiaoDich { Id = 1, SoTien = 100, NoiDung = "Ủng hộ miền trung", STK = "1111111746" },
            new GiaoDich { Id = 2, SoTien = -50, NoiDung = "Rút chi tiền đợt 1", STK = "1111111746" },
            new GiaoDich { Id = 3, SoTien = 120, NoiDung = "ủng hộ miền trung", STK = "1111111746" },
            new GiaoDich { Id = 4, SoTien = 80, NoiDung = "ủng hộ miền trung 812", STK = "1111111812" },
            new GiaoDich { Id = 5, SoTien = 180, NoiDung = "ủng hộ miền trung tk812", STK = "1111111812" });
    }
}