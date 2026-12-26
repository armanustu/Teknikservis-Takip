using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.ViewComponents
{
    public class KategoriServisMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public KategoriServisMenuViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _context.KategoriServisTypelar
                .Include(k => k.Servisler!)
                    .ThenInclude(s => s.ServisDurum)
                .ToListAsync();

            var viewModel = data.Select(k => new KategoriServisMenuViewModel
            {
                ServisTypeID = k.ServisTypeID,
                KategoriServisTypeAdi = k.KategoriServisTypeAdi,
                Durumlar = k.Servisler!
                    .Where(s => s.ServisDurum != null)
                    .GroupBy(s => new { s.ServisDurum.ServisDurumID, s.ServisDurum.ServisDurumAdi })
                    .Select(g => new ServisDurumCountViewModel
                    {
                        ServisDurumID = g.Key.ServisDurumID,
                        ServisDurumAdi = g.Key.ServisDurumAdi,
                        Count = g.Count()
                    })
                    .ToList()
            }).ToList();

            return View(viewModel);
        }
    }

}
