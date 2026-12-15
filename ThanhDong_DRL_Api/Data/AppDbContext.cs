using Microsoft.EntityFrameworkCore;
using ThanhDong_DRL_MVC.Models;

namespace ThanhDong_DRL_MVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Khoa> Khoas => Set<Khoa>();
        public DbSet<ChuyenNganh> ChuyenNganhs => Set<ChuyenNganh>();
        public DbSet<VaiTro> VaiTros => Set<VaiTro>();
        public DbSet<CauLacBo> CauLacBos => Set<CauLacBo>();
        public DbSet<LopHanhChinh> LopHanhChinhs => Set<LopHanhChinh>();
        public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
        public DbSet<HocKy> HocKys => Set<HocKy>();
        public DbSet<NhomTieuChi> NhomTieuChis => Set<NhomTieuChi>();
        public DbSet<MucTieuChi> MucTieuChis => Set<MucTieuChi>();
        public DbSet<PhieuRenLuyen> PhieuRenLuyens => Set<PhieuRenLuyen>();
        public DbSet<ChiTietPhieuRl> ChiTietPhieuRls => Set<ChiTietPhieuRl>();
        public DbSet<DiemDieuChinh> DiemDieuChinhs => Set<DiemDieuChinh>();
        public DbSet<KhieuNai> KhieuNais => Set<KhieuNai>();
        public DbSet<HoatDong> HoatDongs => Set<HoatDong>();
        public DbSet<ThamGiaHoatDong> ThamGiaHoatDongs => Set<ThamGiaHoatDong>();
        public DbSet<TaiLieuQuyCheAi> TaiLieuQuyCheAis => Set<TaiLieuQuyCheAi>();
        public DbSet<LichSuChatAi> LichSuChatAis => Set<LichSuChatAi>();
        public DbSet<NhatKyHeThong> NhatKyHeThongs => Set<NhatKyHeThong>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Unique Constraints
            modelBuilder.Entity<NguoiDung>()
                .HasIndex(u => u.MaDinhDanh)
                .IsUnique();

            modelBuilder.Entity<NguoiDung>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<PhieuRenLuyen>()
                .HasIndex(p => new { p.MaSinhVien, p.MaHocKy })
                .IsUnique();

            modelBuilder.Entity<ThamGiaHoatDong>()
                .HasIndex(t => new { t.MaHoatDong, t.MaSinhVien })
                .IsUnique();

            // 2. Indexes cho mã băm SHA-256 chống trùng file minh chứng
            modelBuilder.Entity<ChiTietPhieuRl>()
                .HasIndex(c => c.MaBamTepMinhChung);

            modelBuilder.Entity<ThamGiaHoatDong>()
                .HasIndex(t => t.MaBamTepMinhChung);

            // 3. Quan hệ Cascade Delete cho phiếu đánh giá
            modelBuilder.Entity<PhieuRenLuyen>()
                .HasMany(p => p.ChiTietPhieus)
                .WithOne(c => c.PhieuRenLuyen)
                .HasForeignKey(c => c.MaPhieu)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HoatDong>()
                .HasMany(h => h.ThamGiaHoatDongs)
                .WithOne(t => t.HoatDong)
                .HasForeignKey(t => t.MaHoatDong)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. Ngăn chặn multiple cascade paths trong SQL Server
            modelBuilder.Entity<LopHanhChinh>()
                .HasOne(l => l.CoVanHocTap)
                .WithMany()
                .HasForeignKey(l => l.MaCoVanHocTap)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HocKy>()
                .HasOne(h => h.NguoiKhoaSo)
                .WithMany()
                .HasForeignKey(h => h.NguoiKhoaSoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DiemDieuChinh>()
                .HasOne(d => d.NguoiTao)
                .WithMany()
                .HasForeignKey(d => d.NguoiTaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KhieuNai>()
                .HasOne(k => k.NguoiXuLy)
                .WithMany()
                .HasForeignKey(k => k.NguoiXuLyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoatDong>()
                .HasOne(h => h.NguoiTao)
                .WithMany()
                .HasForeignKey(h => h.NguoiTaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ThamGiaHoatDong>()
                .HasOne(t => t.NguoiXacNhan)
                .WithMany()
                .HasForeignKey(t => t.NguoiXacNhanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
