using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.ViewComponents
{
    [ViewComponent(Name = "TeknikServisDurumMenu")]
    public class TeknikServisDurumMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public TeknikServisDurumMenuViewComponent(ApplicationDbContext context)
        {
            _context=context;
         }       
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var servisDurumGruplari = await _context.Servisler
      .Include(s => s.ServisDurum)
      .Where(s => s.ServisTypeID == 1) // Teknik Servis gibi filtre
      .GroupBy(s => new { s.ServisDurumID, s.ServisDurum.ServisDurumAdi })
      .Select(g => new ServisDurumCountViewModel
      {
          ServisDurumID = g.Key.ServisDurumID.Value,
          ServisDurumAdi = g.Key.ServisDurumAdi,
          Count = g.Count()
      })
      .ToListAsync();

            return View(servisDurumGruplari);
        }
    
    }
}
