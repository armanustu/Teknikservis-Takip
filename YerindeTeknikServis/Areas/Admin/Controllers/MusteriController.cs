using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MusteriController : Controller
    {

        private readonly ApplicationDbContext _context;

        public MusteriController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult YeniMusteri()
        {
            // Always load KayitTipleri before returning the view
            LoadKayitTipleri();

            var model = new Musteri
            {
                KayitTarihi = DateTime.Now
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult YeniMusteri(Musteri musteri)
        {
            try
            {
                // Manual validation - could be replaced with data annotations
                if (string.IsNullOrWhiteSpace(musteri.MusteriAdi))
                    ModelState.AddModelError("MusteriAdi", "Müşteri adı zorunludur.");

                if (string.IsNullOrWhiteSpace(musteri.Gsm))
                    ModelState.AddModelError("Gsm", "Gsm zorunludur.");

                if (ModelState.IsValid)
                {
                    // Set default value for kayit tarihi if null
                    musteri.KayitTarihi ??= DateTime.Now;
                    musteri.AktifMi = true;  // Ensure the new customer is active

                    _context.Musteriler.Add(musteri);
                    _context.SaveChanges();

                    TempData["Success"] = "Müşteri kaydı başarılı.";
                    return RedirectToAction("YeniMusteri");
                }
            }
            catch (Exception ex)
            {
                // Log the exception - you'd want to implement proper logging
                ModelState.AddModelError("", "Bir hata oluştu: " + ex.Message);
                // You could also add inner exception details for debugging
            }

            // Always reload KayitTipleri before returning the view in case of validation failure
            LoadKayitTipleri();
            return View(musteri);
        }

        // 3. Make sure the LoadKayitTipleri method properly handles the case when there are no KayitTipleri
        private void LoadKayitTipleri()
        {
            try
            {
                var kayitTipleri = _context.KayitTipleri.ToList();

                if (kayitTipleri == null || !kayitTipleri.Any())
                {
                    // Handle the case when there are no KayitTipleri
                    ViewBag.KayitTipleri = new SelectList(new List<KayitTipi>(), "KayitTipiID", "KayitTipAdi");
                    // Optionally add a model error to inform the user
                    ModelState.AddModelError("KayitTipiID", "Kayıt tipleri yüklenemedi.");
                }
                else
                {
                    ViewBag.KayitTipleri = new SelectList(kayitTipleri, "KayitTipiID", "KayitTipAdi");
                }
            }
            catch (Exception ex)
            {
                // Log exception and provide fallback
                ViewBag.KayitTipleri = new SelectList(new List<KayitTipi>(), "KayitTipiID", "KayitTipAdi");
                ModelState.AddModelError("", "Kayıt tipleri yüklenirken bir hata oluştu.");
            }


        }

            public IActionResult MusteriListesi()
            {
                var MusteriListesi = _context.Musteriler.ToList();
                return View(MusteriListesi);
            }


            [HttpPost]
            public JsonResult YeniDepartmanEkle(Departman model)
            {
                if (ModelState.IsValid)
                {
                    _context.Departmanlar.Add(model);
                    _context.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Eksik ya da hatalı bilgi." });
            }

            [HttpPost]
            public JsonResult MusteriYeniUrunEkle(Urun model)
            {
                if (ModelState.IsValid)
                {
                    _context.Urunler.Add(model);
                    _context.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Hatalı ürün bilgisi." });
            }


            // AJAX: Ürünler
            [HttpGet("GetUrunler/{musteriId}")]
            public IActionResult GetUrunler(int musteriId)
            {
                var urunler = _context.Urunler
                    .Where(u => u.MusteriID == musteriId)
                    .Select(u => new
                    {
                        u.UrunID,
                        u.UrunMarkasi,
                        u.UrunModeli,
                        u.UrunSeriNo
                    }).ToList();
                return Json(urunler);
            }

            public IActionResult MusteriAyrinti(int id)
            {
                var musteri = _context.Musteriler
                    .Include(m => m.KayitTipi)
                    .Include(m => m.MusteriIletisims)
                    .Include(m => m.Departmanlar)
                    .Include(m => m.Urunler)
                    .Include(m => m.Servisler)
                    .FirstOrDefault(m => m.MusteriID == id);

                if (musteri == null)
                {
                    return NotFound();
                }

                var kayitTipleri = _context.KayitTipleri.ToList();

                var viewModel = new MusteriAyrintiViewModel
                {
                    Musteri = musteri,
                    IletisimBilgileri = musteri.MusteriIletisims?.ToList(),
                    Departmanlar = musteri.Departmanlar?.ToList(),
                    Urunler = musteri.Urunler?.ToList(),
                    Servisler = musteri.Servisler?.ToList(),
                    KayitTipleri = new SelectList(kayitTipleri, "KayitTipiID", "KayitTipAdi", musteri.KayitTipiID),
                    SeciliKayitTipiID = musteri.KayitTipiID
                };

                return View(viewModel);
            }

            [HttpGet]
            public IActionResult GetMusteriDepartmanlari(int musteriId)
            {
                var data = _context.Departmanlar
                    .Where(x => x.MusteriID == musteriId)
                    .Select(x => new {
                        departmanID = x.DepartmanID,
                        departmanAdi = x.DepartmanAdi,
                        yetkiliKisi = x.YetkiliKisi,
                        gsm = x.Gsm,
                        dahiliNo = x.DahiliNo

                    }).ToList();

                return Json(data);
            }

            [HttpGet]
            public IActionResult GetMusteriServisleri(int musteriId)
            {

                var servisler = _context.Servisler
                    .Where(s => s.MusteriID == musteriId)
                    .Select(s => new
                    {
                        servisId = s.ServisID,
                        musteriAdi = s.Musteri.MusteriAdi,
                        servisKonusu = s.ServisKonusu,
                        servisDurum = s.ServisDurum.ServisDurumAdi,
                        
                        bildirimTarihi = s.DateTime.HasValue ? s.DateTime.Value.ToString("dd.MM.yyyy") : "",
                        test = ""  //İlgilenen personel gelecek
                    }).ToList();
                return Json(servisler);

            }

            [HttpPost]
            public IActionResult GuncelleUrun([FromBody] Urun model)
            {
                if (model == null)
                    return BadRequest("Geçersiz veri.");

                // Ürünü ID'si ile bul
                var urun = _context.Urunler.FirstOrDefault(u => u.UrunID == model.UrunID);

                if (urun == null)
                    return NotFound("Ürün bulunamadı.");

                // Ürün bilgilerini güncelle
                urun.UrunMarkasi = model.UrunMarkasi;
                urun.UrunModeli = model.UrunModeli;
                urun.UrunSeriNo = model.UrunSeriNo;

                // Veritabanındaki değişiklikleri kaydet
                _context.SaveChanges();

                return Ok("Ürün başarıyla güncellendi.");
            }

            [HttpGet]
            public IActionResult GetUrunById(int id)
            {
                var urun = _context.Urunler
                    .Where(u => u.UrunID == id)
                    .Select(u => new {
                        u.UrunMarkasi,
                        u.UrunModeli,
                        u.UrunSeriNo
                    })
                    .FirstOrDefault();

                if (urun == null)
                    return NotFound();

                return Json(urun);
            }
            // Controller'da:
            [HttpPost]
            public IActionResult UrunSil(int urunID)
            {
                var urun = _context.Urunler.FirstOrDefault(u => u.UrunID == urunID);
                if (urun == null)
                {
                    return Json(new { success = false, message = "Ürün bulunamadı." });
                }

                // Servisle bağlantısı varsa silme
                bool servisVar = _context.Servisler.Any(s => s.UrunID == urunID);
                if (servisVar)
                {
                    urun.AktifMi = false; // Yumuşak silme
                    _context.SaveChanges();
                    return Json(new { success = true, message = "Ürün servisle ilişkili olduğu için pasifleştirildi.Ürünle ilgili işlem yapmak için tekrar servis kayıdı açabilirsiniz" });
                }

                _context.Urunler.Remove(urun); // Servis bağlantısı yoksa fiziksel sil
                _context.SaveChanges();

                return Json(new { success = true, message = "Ürün başarıyla silindi." });
            }


            public IActionResult GetMusteriUrunleri(int musteriId)
            {
                var urunler = _context.Urunler
                    .Where(u => u.MusteriID == musteriId && u.AktifMi) // <-- SADECE AKTİF ÜRÜNLER
                    .Select(u => new {
                        urunID = u.UrunID,
                        urunMarkasi = u.UrunMarkasi,
                        urunModeli = u.UrunModeli,
                        urunSeriNo = u.UrunSeriNo
                    }).ToList();

                return Json(urunler);
            }


            [HttpPost]
            public IActionResult UpdateDepartman(Departman departman)
            {
                if (ModelState.IsValid)
                {
                    var existingDepartman = _context.Departmanlar.FirstOrDefault(d => d.DepartmanID == departman.DepartmanID);
                    if (existingDepartman != null)
                    {
                        existingDepartman.DepartmanAdi = departman.DepartmanAdi;
                        existingDepartman.YetkiliKisi = departman.YetkiliKisi;
                        existingDepartman.Gsm = departman.Gsm;
                        existingDepartman.DahiliNo = departman.DahiliNo;
                        existingDepartman.Telefon = departman.Telefon;
                        existingDepartman.Email = departman.Email;

                        _context.SaveChanges(); // Değişiklikleri kaydet
                        return Ok(); // Başarılı
                    }
                }
                return BadRequest(); // Hatalı işlem
            }
            [HttpPost]
            public IActionResult DeleteDepartman(int id)
            {
                var departman = _context.Departmanlar.FirstOrDefault(d => d.DepartmanID == id);
                if (departman != null)
                {
                    _context.Departmanlar.Remove(departman);
                    _context.SaveChanges();
                    return Ok();
                }
                return BadRequest();
            }



        
    }
}