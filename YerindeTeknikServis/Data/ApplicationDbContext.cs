using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Data
{

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Servis> Servisler { get; set; }
        public DbSet<Musteri>Musteriler { get; set; }
        public DbSet<Departman> Departmanlar { get; set; }
        public DbSet<Urun>Urunler { get; set; }
        public DbSet<UrunTip> UrunTipler { get; set; }
        public DbSet<KdvTip> KdvTipleri { get; set; }

        public DbSet<KayitTipi>KayitTipleri { get; set; }
        public DbSet<ParaTip>ParaTipleri { get; set; }
        public DbSet<Ucretlendirme>Ucretlendirmeler { get; set; }
        public DbSet<KategoriServisType>KategoriServisTypelar { get; set; }
        public DbSet<ServisDurum>ServisDurumlar { get; set; }
        public DbSet<MusteriIletisim> MusteriIletisimler { get; set; }
        public DbSet<Asama> Asamalar { get; set; }
        //public DbSet<islemYapanPersonel> islemYapanPersoneller { get; set; }
        public DbSet<ServisIslemPersonel> ServisIslemPersoneller { get; set; }
        public DbSet<TahsilatDurumuTip> TahsilatDurumuTipler { get; set; }
        public DbSet<Tahsilatlar> Tahsilatlar { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.Entity<Ucretlendirme2>()
            //    .HasOne(u => u.AlisKdvTip)
            //    .WithMany()
            //    .HasForeignKey(u => u.AlisKdvTipID)
            //    .OnDelete(DeleteBehavior.SetNull);

            //modelBuilder.Entity<Ucretlendirme2>()
            //    .HasOne(u => u.SatisKdvTip)
            //    .WithMany()
            //    .HasForeignKey(u => u.SatisKdvTipID)
            //    .OnDelete(DeleteBehavior.SetNull);

            //modelBuilder.Entity<Ucretlendirme2>()
            //    .HasOne(u => u.AlisParaTip)
            //    .WithMany()
            //    .HasForeignKey(u => u.AlisParaTipID)
            //    .OnDelete(DeleteBehavior.SetNull);

            //modelBuilder.Entity<Ucretlendirme2>()
            //    .HasOne(u => u.SatisParaTip)
            //    .WithMany()
            //    .HasForeignKey(u => u.SatisParaTipID)
            //    .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<Ucretlendirme>()
       .HasOne(u => u.AlisKdvTip)
       .WithMany(k => k.AlisUcretlendirmeler)
       .HasForeignKey(u => u.AlisKdvTipID)
       .OnDelete(DeleteBehavior.Restrict);

            // Satış KDV
            modelBuilder.Entity<Ucretlendirme>()
                .HasOne(u => u.SatisKdvTip)
                .WithMany(k => k.SatisUcretlendirmeler)
                .HasForeignKey(u => u.SatisKdvTipID)
                .OnDelete(DeleteBehavior.Restrict);
            // Cascade Delete engelleniyor
            modelBuilder.Entity<Servis>()
                .HasOne(s => s.Urun)
                .WithMany()
                .HasForeignKey(s => s.UrunID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Urun>()
                .HasOne(u => u.Musteri)
                .WithMany()
                .HasForeignKey(u => u.MusteriID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Servis>()
                .HasOne(s => s.Musteri)
                .WithMany()
                .HasForeignKey(s => s.MusteriID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Urun>()
                .HasOne(u => u.Musteri)
                .WithMany(m => m.Urunler)
                .HasForeignKey(u => u.MusteriID)
                .OnDelete(DeleteBehavior.Cascade);

            // Departman ile Servisler arasındaki ilişkiyi SetNull yapıyoruz
            modelBuilder.Entity<Servis>()
                .HasOne(s => s.Departman)
                .WithMany()
                .HasForeignKey(s => s.DepartmanID)
                .OnDelete(DeleteBehavior.SetNull);  // Departman silindiğinde, ilgili Servisler'in DepartmanID'si NULL yapılır





            // Servisi oluşturan kullanıcı silinirse, ApplicationUserId null olur, servis kalır
            modelBuilder.Entity<Servis>()
                .HasOne(s => s.ApplicationUser)
                .WithMany(u => u.Servisler)
                .HasForeignKey(s => s.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);

           // Servis işlem personeli kullanıcı silinirse, sadece işlem kaydı silinir
            modelBuilder.Entity<ServisIslemPersonel>()
                .HasOne(sip => sip.ApplicationUser)
                .WithMany(u => u.ServisIslemPersoneller)
                .HasForeignKey(sip => sip.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Servis silinirse, işlem personel kayıtları da silinir
            modelBuilder.Entity<ServisIslemPersonel>()
                .HasOne(sip => sip.Servis)
                .WithMany(s => s.ServisIslemPersoneller)
                .HasForeignKey(sip => sip.ServisID)
                .OnDelete(DeleteBehavior.Cascade);

            // Tahsilatlar ile Servis arasında ilişki
            modelBuilder.Entity<Tahsilatlar>()
                .HasOne(t => t.Servis)
                .WithMany()
                .HasForeignKey(t => t.ServisID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tahsilatlar>()
                .Property(u => u.TahsilatID)
                .ValueGeneratedOnAdd();


        }

    }


}
