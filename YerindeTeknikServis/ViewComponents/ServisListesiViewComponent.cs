using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.ViewComponents
{
    [ViewComponent(Name = "ServisListesi")]
    public class ServisListesiViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
       
        public ServisListesiViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var servisListesi = await _context.Servisler
            .Include(s => s.Musteri)
            .Include(s => s.Departman)
            .Include(s => s.KategoriServisType)
            .Include(s => s.ServisDurum)
            .Select(s => new ServisListeViewModel
            {
                ServisID = s.ServisID,
                ServisKonusu = s.ServisKonusu ?? "—",
                DateTime = s.DateTime,
                MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi ?? "—" : "—",
                DepartmanAdi = s.Departman != null ? s.Departman.DepartmanAdi ?? "—" : "—",
                KategoriServisTypeAdi = s.KategoriServisType != null ? s.KategoriServisType.KategoriServisTypeAdi ?? "—" : "—",
                ServisDurumAdi = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi ?? "—" : "—"
            })
            .ToListAsync();

            return View(servisListesi);


        }

    }

}
