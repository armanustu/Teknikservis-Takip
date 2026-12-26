using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YerindeTeknikServis.Areas.Admin.Models;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;
using static System.Net.Mime.MediaTypeNames;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authorization;
using static System.Collections.Specialized.BitVector32;
using System;

//11
namespace YerindeTeknikServis.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ServisController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public ServisController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        //Not:_ValidationScriptsPartial.cshtml sadece Identity'ye registera özel değildir.
        //Kullanıcı email'i boş bırakırsa, validation scriptleri sayesinde formu göndermeden önce hata gösterilebilir.
        //@section Scripts
        //    {
        //<partial name="_ValidationScriptsPartial" />
        //}
       //<span asp-validation-for="Input.Email"></span> burdaki asp-validation-for değerleri kontrol etmek için kullanılır.boş geçilirse hata mesajı vermek için kullanılır
        public async Task<IActionResult> SDBilisimTeslimEtmeRaporu(int id)
        {
            try
            {
                // ServisID'ye göre ve ServisTypeID=2 olan servisi getir
                var servis = await _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.Departman)
                    .Include(s => s.ServisDurum)
                    .Include(s => s.KategoriServisType)
                    .Include(s => s.Urun)
                    .Include(s => s.Ucretlendirmeler)//Ucretlendirmler UrunTip içerir
                        .ThenInclude(u => u.UrunTip)//thenInclude kullanılır
                    .Include(s => s.Asamalar)//Servisler Asamalar içerir include kullanılır
                        .ThenInclude(a => a.ApplicationUser)//Aşamalar ApplicaionUser içerir thenInclude kullanılır
                    .Include(s => s.ServisIslemPersoneller)//Servis ServisIslemPersonel içerir include kullanılır
                        .ThenInclude(sip => sip.ApplicationUser)//ServisIslemPersonel ApplicationUser içerir thenInclude kullanılır
                    .Include(s => s.ApplicationUser) // Bu include eksikti
                    .Where(s => s.ServisID == id && s.ServisTypeID == 2)
                    .FirstOrDefaultAsync();

                if (servis == null)
                {
                    TempData["ErrorMessage"] = "Belirtilen ID'ye sahip SD Bilişim servisi bulunamadı.";
                    // Sonsuz döngüyü önlemek için Index'e yönlendir
                    return RedirectToAction("ServisDetay", new { id = id });
                    //return NotFound("SD Bilişim servisi bulunamadı");
                }

                // Rapor verilerini hazırla
                var raporData = new SDBilisimRaporViewModel
                {
                    ServisNo = servis.ServisID,
                    MusteriNo = servis.MusteriID,
                    MusteriAdi = servis.Musteri?.MusteriAdi,
                    DepartmanAdi = servis.Departman?.DepartmanAdi,
                    YetkiliKisi = servis.ApplicationUser?.Name + " " + servis.ApplicationUser?.Surname,
                    MusteriAdres = servis.Musteri?.MusteriAdres,
                    Telefon = servis.Musteri?.Telefon,
                    Gsm = servis.Musteri?.Gsm,
                    DahiliNo = servis.Musteri?.Telefon, // Dahili no için telefon kullanıldı
                    ServisKonusu = servis.ServisKonusu,
                    ServisAciklamasi = servis.ServisAciklamasi,
                    TeslimAlinanAksesuar = servis.TeslimAlinanAksesuar,
                    UrunMarkasi = servis.Urun?.UrunMarkasi,
                    UrunSeriNo = servis.Urun?.UrunSeriNo,
                    ServisDurumAdi = servis.ServisDurum?.ServisDurumAdi,

                    // Ücretlendirme bilgileri
                    UrunTanimlari = servis.Ucretlendirmeler?.Select(u => new UrunTanimViewModel
                    {
                        UrunTanimi = u.UrunTanimi,
                        UrunSeriNo = u.UrunSeriNo
                    }).ToList() ?? new List<UrunTanimViewModel>(),

                    // Aşama bilgileri - sadece gizli olmayanları getir
                    Asamalar = servis.Asamalar?
                        .Where(a => !a.Gizle) // Gizli olanları filtrele
                        .Select(a => new AsamaVievModel
                        {
                            AsamaDateTime = a.AsamaDateTime,
                            PersonelAdi = a.ApplicationUser?.Name + " " + a.ApplicationUser?.Surname,
                            AsamaAciklama = a.AsamaAciklama
                        })
                        .OrderBy(a => a.AsamaDateTime)
                        .ToList() ?? new List<AsamaVievModel>(),

                    // İşlem yapan personeller
                    IslemYapanPersoneller = servis.ServisIslemPersoneller?.Select(sip => new PersonelViewModel
                    {
                        PersonelAdi = sip.ApplicationUser?.Name + " " + sip.ApplicationUser?.Surname
                    }).ToList() ?? new List<PersonelViewModel>()
                };

                return View(raporData);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Rapor hazırlanırken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> TeknolojikBilgisayarTeslimEtmeRaporu(int id)
        {
            try
            {
                // ServisID'ye göre ve ServisTypeID=2 olan servisi getir
                var servis = await _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.Departman)
                    .Include(s => s.ServisDurum)
                    .Include(s => s.KategoriServisType)
                    .Include(s => s.Urun)
                    .Include(s => s.Ucretlendirmeler)
                        .ThenInclude(u => u.UrunTip)
                    .Include(s => s.Asamalar)
                        .ThenInclude(a => a.ApplicationUser)
                    .Include(s => s.ServisIslemPersoneller)
                        .ThenInclude(sip => sip.ApplicationUser)
                    .Include(s => s.ApplicationUser) // Bu include eksikti
                    .Where(s => s.ServisID == id && s.ServisTypeID == 1)
                    .FirstOrDefaultAsync();

                if (servis == null)
                {
                    TempData["ErrorMessage"] = "Belirtilen ID'ye sahip SD Bilişim servisi bulunamadı.";
                    // Sonsuz döngüyü önlemek için Index'e yönlendir
                    return RedirectToAction("ServisDetay", new { id = id });
                    //return NotFound("SD Bilişim servisi bulunamadı");
                }

                // Rapor verilerini hazırla
                var raporData = new SDBilisimRaporViewModel
                {
                    ServisNo = servis.ServisID,
                    MusteriNo = servis.MusteriID,
                    MusteriAdi = servis.Musteri?.MusteriAdi,
                    DepartmanAdi = servis.Departman?.DepartmanAdi,
                    YetkiliKisi = servis.ApplicationUser?.Name + " " + servis.ApplicationUser?.Surname,
                    MusteriAdres = servis.Musteri?.MusteriAdres,
                    Telefon = servis.Musteri?.Telefon,
                    Gsm = servis.Musteri?.Gsm,
                    DahiliNo = servis.Musteri?.Telefon, // Dahili no için telefon kullanıldı
                    ServisKonusu = servis.ServisKonusu,
                    ServisAciklamasi = servis.ServisAciklamasi,
                    TeslimAlinanAksesuar = servis.TeslimAlinanAksesuar,
                    UrunMarkasi = servis.Urun?.UrunMarkasi,
                    UrunSeriNo = servis.Urun?.UrunSeriNo,
                    ServisDurumAdi = servis.ServisDurum?.ServisDurumAdi,

                    // Ücretlendirme bilgileri
                    UrunTanimlari = servis.Ucretlendirmeler?.Select(u => new UrunTanimViewModel
                    {
                        UrunTanimi = u.UrunTanimi,
                        UrunSeriNo = u.UrunSeriNo
                    }).ToList() ?? new List<UrunTanimViewModel>(),

                    // Aşama bilgileri - sadece gizli olmayanları getir
                    Asamalar = servis.Asamalar?
                        .Where(a => !a.Gizle) // Gizli olanları filtrele
                        .Select(a => new AsamaVievModel
                        {
                            AsamaDateTime = a.AsamaDateTime,
                            PersonelAdi = a.ApplicationUser?.Name + " " + a.ApplicationUser?.Surname,
                            AsamaAciklama = a.AsamaAciklama
                        })
                        .OrderBy(a => a.AsamaDateTime)
                        .ToList() ?? new List<AsamaVievModel>(),

                    // İşlem yapan personeller
                    IslemYapanPersoneller = servis.ServisIslemPersoneller?.Select(sip => new PersonelViewModel
                    {
                        PersonelAdi = sip.ApplicationUser?.Name + " " + sip.ApplicationUser?.Surname
                    }).ToList() ?? new List<PersonelViewModel>()
                };

                return View(raporData);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Rapor hazırlanırken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Index");
            }
        }










        [HttpGet]
        public async Task<IActionResult> GetCurrentUserName()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                return Json(new { success = true, userName = user.Name });
            }
            return Json(new { success = false, message = "Kullanıcı bulunamadı" });
        }

        [HttpGet]
        public async Task<IActionResult> GetTumServislerList()
        {
            try
            {
                var servisler = await _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.Departman)
                    .Include(s => s.Urun)
                    .Include(s => s.KategoriServisType)
                    .Include(s => s.ServisDurum)
                    .Include(s => s.ApplicationUser)
                    .Select(s => new
                    {
                        servisID = s.ServisID,
                        servisKonusu = s.ServisKonusu,
                        dateTime = s.DateTime,
                        musteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : null,
                        departmanAdi = s.Departman != null ? s.Departman.DepartmanAdi : null,
                        urunMarkasi = s.Urun != null ? s.Urun.UrunMarkasi : null,
                        kategoriServisTypeAdi = s.KategoriServisType != null ? s.KategoriServisType.KategoriServisTypeAdi : null,
                        servisDurumAdi = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : null,
                        //name = s.ApplicationUser != null ? s.ApplicationUser.Name : null//teslim alan personel
                    })
                    .OrderByDescending(s => s.servisID)
                    .ToListAsync();

                return Json(new { data = servisler });
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AsamaKaydet(Asama model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (model.AsamaID == 0)
            {
                model.AsamaDateTime = DateTime.Now;
                model.ApplicationUserId = user.Id;
                _context.Asamalar.Add(model);
            }
            else
            {
                var existing = await _context.Asamalar.FindAsync(model.AsamaID);
                if (existing != null)
                {
                    existing.AsamaAciklama = model.AsamaAciklama;
                    existing.Gizle = model.Gizle;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }


        //Ucretlendirme
        [HttpGet]
        public async Task<IActionResult> GetUcretlendirmeList(int servisId)
        {
            try
            {
                var ucretlendirmeler = await _context.Ucretlendirmeler
                    .Where(u => u.ServisID == servisId)
                    .Include(u => u.UrunTip)
                    .Include(u => u.AlisParaTip)
                    .Include(u => u.SatisParaTip)
                    .Include(u => u.AlisKdvTip)
                    .Include(u => u.SatisKdvTip)
                    .Select(u => new
                    {
                        u.UcretlendirmeID,
                        UrunTipAdi = u.UrunTip.UrunTipAdi,
                        u.UrunTanimi,
                        u.UrunModeli,
                        u.UrunSeriNo,
                        u.AlisFiyati,
                        AlisParaTipAdi = u.AlisParaTip.ParaTipAdi,
                        AlisKdvTipAdi = u.AlisKdvTip.KdvTipAdi,
                        u.SatisFiyati,
                        SatisParaTipAdi = u.SatisParaTip.ParaTipAdi,
                        SatisKdvTipAdi = u.SatisKdvTip.KdvTipAdi,
                        u.ServisRaporundaGizle
                    })
                    .ToListAsync();

                return Json(new { success = true, data = ucretlendirmeler });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetUcretlendirmeById(int id)
        {
            try
            {
                var ucretlendirme = await _context.Ucretlendirmeler
                    .Where(u => u.UcretlendirmeID == id)
                    .Select(u => new
                    {
                        u.UcretlendirmeID,
                        u.UrunTipID,
                        u.UrunTanimi,
                        u.UrunModeli,
                        u.UrunSeriNo,
                        u.AlisFiyati,
                        u.AlisParaTipID,
                        u.AlisKdvTipID,
                        u.SatisFiyati,
                        u.SatisParaTipID,
                        u.SatisKdvTipID,
                        u.ServisRaporundaGizle,
                        u.ServisID
                    })
                    .FirstOrDefaultAsync();

                if (ucretlendirme == null)
                {
                    return Json(new { success = false, message = "Ücretlendirme bulunamadı!" });
                }

                return Json(new { success = true, data = ucretlendirme });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Ücretlendirmeyi güncelleyen action
        [HttpPost]
        public async Task<IActionResult> UpdateUcretlendirme([FromForm] UcretlendirmeViewModel model)
        {
            try
            {
                var ucretlendirme = await _context.Ucretlendirmeler
                    .FirstOrDefaultAsync(u => u.UcretlendirmeID == model.UcretlendirmeID);

                if (ucretlendirme == null)
                {
                    return Json(new { success = false, message = "Güncellenecek ücretlendirme bulunamadı!" });
                }

                // Model değerlerini entity'ye aktar
                ucretlendirme.UrunTipID = model.UrunTipID;
                ucretlendirme.UrunTanimi = model.UrunTanimi;
                ucretlendirme.UrunModeli = model.UrunModeli;
                ucretlendirme.UrunSeriNo = model.UrunSeriNo;
                ucretlendirme.AlisFiyati = model.AlisFiyati;
                ucretlendirme.AlisParaTipID = model.AlisParaTipID;
                ucretlendirme.AlisKdvTipID = model.AlisKdvTipID;
                ucretlendirme.SatisFiyati = model.SatisFiyati;
                ucretlendirme.SatisParaTipID = model.SatisParaTipID;
                ucretlendirme.SatisKdvTipID = model.SatisKdvTipID;
                ucretlendirme.ServisRaporundaGizle = model.ServisRaporundaGizle;

                _context.Update(ucretlendirme);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Ücretlendirme başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Ücretlendirmeyi silen action
        [HttpPost]
        public async Task<IActionResult> DeleteUcretlendirme(int id)
        {
            try
            {
                var ucretlendirme = await _context.Ucretlendirmeler
                    .FirstOrDefaultAsync(u => u.UcretlendirmeID == id);

                if (ucretlendirme == null)
                {
                    return Json(new { success = false, message = "Silinecek ücretlendirme bulunamadı!" });
                }

                _context.Ucretlendirmeler.Remove(ucretlendirme);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Ücretlendirme başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // //Ucretlendirme Ürün tiplerini getiren action
        [HttpGet]
        public async Task<IActionResult> GetUrunTipleri()
        {
            try
            {
                var urunTipleri = await _context.UrunTipler
                    .Select(ut => new
                    {
                        ut.UrunTipID,
                        ut.UrunTipAdi
                    })
                    .ToListAsync();

                return Json(new { success = true, data = urunTipleri });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddUcretlendirme([FromForm] UcretlendirmeViewModel model)
        {
            try
            {
                var ucretlendirme = new Ucretlendirme
                {
                    ServisID = model.ServisID,
                    UrunTipID = model.UrunTipID,
                    UrunTanimi = model.UrunTanimi,
                    UrunModeli = model.UrunModeli,
                    UrunSeriNo = model.UrunSeriNo,
                    AlisFiyati = model.AlisFiyati,
                    AlisParaTipID = model.AlisParaTipID,
                    AlisKdvTipID = model.AlisKdvTipID,
                    SatisFiyati = model.SatisFiyati,
                    SatisParaTipID = model.SatisParaTipID,
                    SatisKdvTipID = model.SatisKdvTipID,
                    ServisRaporundaGizle = model.ServisRaporundaGizle
                };

                _context.Ucretlendirmeler.Add(ucretlendirme);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Ücretlendirme başarıyla eklendi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetDepartmansByCustomer(int musteriId)
        {
            var departmanlar = _context.Departmanlar
                .Where(d => d.MusteriID == musteriId)
                .Select(d => new
                {
                    departmanID = d.DepartmanID,
                    departmanAdi = d.DepartmanAdi,
                    yetkiliKisi = d.YetkiliKisi // Adding YetkiliKisi
                })
                .ToList();

            return Json(departmanlar);

        }

        [HttpGet]
        public IActionResult GetUcretlendirmeData()
        {
            try
            {
                var data = new
                {
                    kdvTipler = _context.KdvTipleri.Select(x => new { id = x.KdvTipID, text = x.KdvTipAdi }).ToList(),
                    paraTipler = _context.ParaTipleri.Select(x => new { id = x.ParaTipID, text = x.ParaTipAdi }).ToList(),
                    urunTipler = _context.UrunTipler.Select(x => new { id = x.UrunTipID, text = x.UrunTipAdi }).ToList()
                };

                return Json(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AnaSayfa()
        {
            //try
            //{
            //    var servisler = _context.Servisler
            //        .Include(s => s.Musteri)
            //        .Include(s => s.ServisDurum)
            //        .Include(s => s.Departman)
            //        .Include(s => s.ServisIslemPersoneller)
            //            .ThenInclude(sp => sp.ApplicationUser)
            //        .Where(s => s.ServisDurumID == servisDurumID)
            //        .Select(s => new ServisViewModel
            //        {
            //            ServisID = s.ServisID,
            //            MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
            //            ServisKonusu = s.ServisKonusu ?? "—",
            //            ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
            //            Tarih = s.DateTime,
            //            YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
            //            ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
            //                ? string.Join(", ", s.ServisIslemPersoneller.Select(sp => sp.ApplicationUser.Name + " " + sp.ApplicationUser.Surname))
            //                : "—"
            //        })
            //        .ToList();

            //    return View(servisler);
            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.WriteLine($"Error in GetServislerByDurum: {ex.Message}");
            //    return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
            //}



            return View();
        }

        //Admin/Servis/YeniServis
        //[HttpGet]     
        //public IActionResult YeniServis()
        //{

        //    try
        //    {
        //        // Check if context is initialized
        //        if (_context == null)
        //        {
        //            return Problem("Entity set 'ApplicationDbContext' is null.");
        //        }

        //        // Load data for dropdowns with error handling
        //        var musteriler = _context.Musteriler?.OrderBy(m => m.MusteriAdi).ToList() ?? new List<Musteri>();
        //        if (musteriler == null || !musteriler.Any())
        //        {
        //            // Log warning but continue with empty list
        //            ViewBag.MusterilerWarning = "Müşteri listesi boş veya yüklenemedi.";
        //        }
        //        ViewBag.Musteriler = new SelectList(musteriler, "MusteriID", "MusteriAdi");

        //        // Load ServisTipleri with error handling
        //        var servisTipleri = _context.KategoriServisTypelar?.ToList() ?? new List<KategoriServisType>();
        //        if (servisTipleri == null || !servisTipleri.Any())
        //        {
        //            ViewBag.ServisTipleriWarning = "Servis tipleri listesi boş veya yüklenemedi.";
        //        }
        //        ViewBag.ServisTipleri = new SelectList(servisTipleri, "ServisTypeID", "KategoriServisTypeAdi");

        //        // Load Departmanlar with error handling
        //        var departmanlar = _context.Departmanlar?.ToList() ?? new List<Departman>();
        //        if (departmanlar == null || !departmanlar.Any())
        //        {
        //            ViewBag.DepartmanlarWarning = "Departmanlar listesi boş veya yüklenemedi.";
        //        }

        //        ViewBag.Departmanlar = new SelectList(departmanlar, "DepartmanID", "DepartmanAdi");

        //        // Create new Servis instance with current date
        //        Servis servis = new Servis
        //        {
        //            DateTime = DateTime.Now
        //        };

        //        return View(servis);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        // Consider using a logging framework here
        //        ViewBag.ErrorMessage = "Veriler yüklenirken bir hata oluştu: " + ex.Message;

        //        // Initialize empty lists to prevent null reference errors in the view
        //        ViewBag.Musteriler = new SelectList(new List<Musteri>(), "MusteriID", "MusteriAdi");
        //        ViewBag.ServisTipleri = new SelectList(new List<KategoriServisType>(), "ServisTypeID", "KategoriServisTypeAdi");
        //        ViewBag.Departmanlar = new SelectList(new List<Departman>(), "DepartmanID", "DepartmanAdi");

        //        return View(new Servis { DateTime = DateTime.Now });
        //    }
        //}
        [HttpGet]
        public IActionResult YeniServis(int? id)
        {
            try
            {
                // Check if context is initialized
                if (_context == null)
                {
                    return Problem("Entity set 'ApplicationDbContext' is null.");
                }

                // Load data for dropdowns with error handling
                var musteriler = _context.Musteriler?.OrderBy(m => m.MusteriAdi).ToList() ?? new List<Musteri>();
                if (musteriler == null || !musteriler.Any())
                {
                    // Log warning but continue with empty list
                    ViewBag.MusterilerWarning = "Müşteri listesi boş veya yüklenemedi.";
                }
                ViewBag.Musteriler = new SelectList(musteriler, "MusteriID", "MusteriAdi");

                // Load ServisTipleri with error handling
                var servisTipleri = _context.KategoriServisTypelar?.ToList() ?? new List<KategoriServisType>();
                if (servisTipleri == null || !servisTipleri.Any())
                {
                    ViewBag.ServisTipleriWarning = "Servis tipleri listesi boş veya yüklenemedi.";
                }
                ViewBag.ServisTipleri = new SelectList(servisTipleri, "ServisTypeID", "KategoriServisTypeAdi");

                // Load Departmanlar with error handling
                var departmanlar = _context.Departmanlar?.ToList() ?? new List<Departman>();
                if (departmanlar == null || !departmanlar.Any())
                {
                    ViewBag.DepartmanlarWarning = "Departmanlar listesi boş veya yüklenemedi.";
                }

                ViewBag.Departmanlar = new SelectList(departmanlar, "DepartmanID", "DepartmanAdi");

                Servis servis;

                // Eğer id değeri varsa, ilgili Servis kaydını yükleyin
                if (id.HasValue)
                {
                    servis = _context.Servisler.FirstOrDefault(s => s.ServisID == id.Value);
                    if (servis == null)
                    {
                        return NotFound(); // Eğer servis bulunamazsa 404 döndür
                    }
                }
                else
                {
                    // Id değeri yoksa yeni bir Servis instance'ı oluştur
                    servis = new Servis
                    {
                        DateTime = DateTime.Now
                    };
                }

                return View(servis);
            }
            catch (Exception ex)
            {
                // Log the exception
                // Consider using a logging framework here
                ViewBag.ErrorMessage = "Veriler yüklenirken bir hata oluştu: " + ex.Message;

                // Initialize empty lists to prevent null reference errors in the view
                ViewBag.Musteriler = new SelectList(new List<Musteri>(), "MusteriID", "MusteriAdi");
                ViewBag.ServisTipleri = new SelectList(new List<KategoriServisType>(), "ServisTypeID", "KategoriServisTypeAdi");
                ViewBag.Departmanlar = new SelectList(new List<Departman>(), "DepartmanID", "DepartmanAdi");

                return View(new Servis { DateTime = DateTime.Now });
            }
        }
        public IActionResult Test()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniServis(Servis servis)
        {
            try
            {
                // Önemli: Sadece gerekli alanların dolu olup olmadığını kontrol et
                // Bir müşteri seçilmişse, servis konusu ve açıklaması varsa
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    servis.ApplicationUserId = user.Id;
                }
                if (servis.MusteriID > 0 &&
                    !string.IsNullOrEmpty(servis.ServisKonusu) &&
                    !string.IsNullOrEmpty(servis.ServisAciklamasi))
                {
                    // UrunID ve DepartmanID değerlerini kontrol et
                    if (servis.UrunID <= 0)
                    {
                        // Ürün seçilmemişse, bu alanı null olarak işaretle
                        // Entity Framework'ün bu değeri null olarak işlemesi için ModelState'i temizle
                        ModelState.Remove("UrunID");
                        ModelState.Remove("Urun");
                        servis.UrunID = null; // veya bir default değer
                    }

                    if (servis.DepartmanID <= 0 || servis.DepartmanID == null)
                    {
                        // Departman seçilmemişse, bu alanı null olarak işaretle
                        ModelState.Remove("DepartmanID");
                        ModelState.Remove("Departman");
                        servis.DepartmanID = null;
                    }

                    // Her durumda mevcut tarihi ayarla
                    if (servis.DateTime == null)
                    {
                        servis.DateTime = DateTime.Now;
                    }

                    // Servis durumu ayarla (default değer)
                    if (servis.ServisDurumID == null || servis.ServisDurumID <= 0)
                    {
                        servis.ServisDurumID = 1; // Bildirilenler durumu
                    }

                    _context.Add(servis);
                    _context.SaveChanges();
                    return Json(new { success = true });
                }

                // Eğer buraya geldiyse, model geçerli değil
                // Hatalar ile birlikte JSON yanıtı döndür
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage)
                                              .ToList();
                return Json(new { success = false, errors = errors });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = ex.Message });
            }
        }

        private void LoadDropdownData()
        {
            ViewBag.Musteriler = new SelectList(_context.Musteriler?.OrderBy(m => m.MusteriAdi).ToList() ?? new List<Musteri>(), "MusteriID", "MusteriAdi");
            ViewBag.ServisTipleri = new SelectList(_context.KategoriServisTypelar?.ToList() ?? new List<KategoriServisType>(), "ServisTypeID", "KategoriServisTypeAdi");
            ViewBag.Departmanlar = new SelectList(_context.Departmanlar?.ToList() ?? new List<Departman>(), "DepartmanID", "DepartmanAdi");
        }
        //YeniServis Kayıt ederken Müşteriye göre aktif olan ürünlerini getirir
        [HttpGet]
        public JsonResult GetProductsByCustomer(int musteriId)
        {
            try
            {
                var products = _context.Urunler
                    .Where(u => u.MusteriID == musteriId && u.AktifMi == true)
                    .Select(u => new
                    {
                        urunID = u.UrunID,

                        displayText = "Ürün Markası: " + u.UrunMarkasi + " : Ürün Modeli: " + u.UrunModeli + " : Ürün Seri No: " + u.UrunSeriNo


                    })
                    .ToList();

                return Json(products);
            }
            catch (Exception ex)
            {
                // Log exception
                return Json(new List<object>());
            }
        }

        //Yeni serviste departman kayıt ederken modaldan buraya departman kayıt yapılır
        // POST: Admin/Servis/DepartmanEkle
        [HttpPost]
        public async Task<IActionResult> DepartmanEkle([FromBody] Departman departman)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false });
            }

            try
            {
                _context.Departmanlar.Add(departman);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log exception
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UrunEkle([FromBody] Urun urun)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false });
            }

            try
            {
                _context.Urunler.Add(urun);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log exception
                return Json(new { success = false, message = ex.Message });
            }
        }

        //Servis listesi ve beraberinde kategoriservis
        public IActionResult Liste(int kategoriId, int durumId)
        {
            var servisler = _context.Servisler
                .Include(s => s.ServisDurum)
                .Include(s => s.KategoriServisType)
                .Where(s => s.ServisDurumID == durumId && s.ServisTypeID == kategoriId)
                .ToList();

            return View(servisler);
        }
        public IActionResult ServisTeknikListe(int kategoriId, int durumId)
        {
            var servisler = _context.Servisler
                .Include(s => s.ServisDurum)
                .Include(s => s.KategoriServisType)
                .Where(s => s.ServisDurumID == durumId && s.ServisTypeID == 1)
                .ToList();

            return View(servisler);
        }

        //ServisDurumlarını tıkladığında müşterilere ait bilgiler
        public IActionResult ServisListesi(int? durumId)
        {


            var servisListesi = _context.Servisler
    .Include(s => s.Musteri)
    .Include(s => s.ServisDurum)
    .Include(s => s.ServisIslemPersoneller)
        .ThenInclude(sip => sip.ApplicationUser)
    .Where(s => s.ServisDurum.ServisDurumID == durumId)
    .Select(s => new ServisViewModel
    {
        ServisID = s.ServisID,
        MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "",
        ServisKonusu = s.ServisKonusu,
        ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "",
        Tarih = s.DateTime,
        YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "",
        ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
            ? string.Join(", ", s.ServisIslemPersoneller.Select(p => p.ApplicationUser.Name + " " + p.ApplicationUser.Surname))
            : ""
    })
    .ToList();

            ViewBag.ServisDurumID = durumId;
            return View(servisListesi);
        }
        public IActionResult ServisTipPartial(int id)
        {
            var servis = _context.Servisler
                .Include(s => s.Musteri)
                .FirstOrDefault(s => s.ServisID == id);

            if (servis == null)
                return NotFound();

            return PartialView("_ServisDetayPartial");
        }

        [HttpGet]
        public IActionResult GetTumPersoneller()
        {
            var personeller = _userManager.Users.Select(u => new
            {
                id = u.Id,
                adsoyad = u.Name + " " + u.Surname
            }).ToList();

            return Json(personeller);
        }

        [HttpPost]
        public IActionResult SilIslemYapanPersonel(int id)
        {
            var kayit = _context.ServisIslemPersoneller.FirstOrDefault(x => x.ServisIslemPersonelID == id);
            if (kayit == null)
            {
                return Json(new { success = false, message = "Personel bulunamadı." });
            }

            _context.ServisIslemPersoneller.Remove(kayit);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> EkleIslemYapanPersonel(int ServisID, string islemYapanPersonelID)
        {
            // Kullanıcı var mı kontrol et
            var personel = await _userManager.FindByIdAsync(islemYapanPersonelID);

            if (personel == null)
                return Json(new { success = false, message = "Personel bulunamadı." });

            // Aynı personel zaten ekli mi kontrol et
            bool mevcut = await _context.ServisIslemPersoneller
                .AnyAsync(x => x.ServisID == ServisID && x.ApplicationUserId == islemYapanPersonelID);

            if (mevcut)
                return Json(new { success = false, message = "Bu personel zaten eklendi." });

            var servisIslem = new ServisIslemPersonel
            {
                ServisID = ServisID,
                ApplicationUserId = islemYapanPersonelID,
            };

            _context.ServisIslemPersoneller.Add(servisIslem);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                personelAdi = personel.Name + " " + personel.Surname,
                id = servisIslem.ServisIslemPersonelID
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetIslemYapanPersoneller(int id)
        {
            var personeller = await _context.ServisIslemPersoneller
                .Where(x => x.ServisID == id)
                .Include(x => x.ApplicationUser)
                .ToListAsync();

            var result = personeller.Select(x => new
            {
                id = x.ServisIslemPersonelID,
                personelAdi = x.ApplicationUser.Name + " " + x.ApplicationUser.Surname,
            });

            return Json(result);
        }
        public IActionResult ServisSeriNo()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SearchServis([FromBody] SearchServisRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SearchInput))
            {
                return BadRequest("Geçersiz arama sorgusu.");
            }

            var query = _context.Servisler
                .Include(s => s.Musteri)
                .Include(s => s.ServisDurum)
                .Include(s => s.Urun)
                .AsQueryable();





            // Log the search parameters
            System.Diagnostics.Debug.WriteLine($"SearchBy: {request.SearchBy}, SearchInput: {request.SearchInput}");

            if (request.SearchBy == "ServisID")
            {
                if (int.TryParse(request.SearchInput, out int servisId))
                {
                    query = query.Where(s => s.ServisID == servisId);
                }
                else
                {
                    // If input is not a valid integer but search is by ServisID, return empty result
                    return Json(new object[0]);
                }
            }
            else if (request.SearchBy == "SeriNo")
            {
                query = query.Where(s => s.Urun != null &&
                    (s.Urun.UrunSeriNo.Contains(request.SearchInput) ||
                     s.Urun.UrunModeli.Contains(request.SearchInput)));
            }

            var result = await query.Select(s => new
            {
                s.ServisID,
                s.UrunID,
                MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "Bilinmiyor",
                ServisKonusu = s.ServisKonusu ?? "Belirtilmemiş",
                Tarih = s.DateTime.HasValue ? s.DateTime.Value.ToString("dd.MM.yyyy") : "",
                ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "Belirtilmemiş",
                UrunMarkasi = s.Urun != null ? s.Urun.UrunMarkasi : "Belirtilmemiş",
                UrunModeli = s.Urun != null ? s.Urun.UrunModeli : "Belirtilmemiş"
            }).ToListAsync();

            // Log the query result
            System.Diagnostics.Debug.WriteLine($"Search results count: {result.Count}");

            return Json(result);
        }

        public async Task<IActionResult> Details(int id)
        {
            var servis = await _context.Servisler
                .Include(s => s.Musteri)
                .Include(s => s.Urun)
                .Include(s => s.ServisDurum)
                .FirstOrDefaultAsync(s => s.ServisID == id);

            if (servis == null) return NotFound();

            return View(servis);
        }
        public async Task<IActionResult> TumServisListesi()
        {
            var servisListesi = await _context.Servisler
                .Include(s => s.Musteri)
                .Include(s => s.Departman)
                .Include(s => s.Urun)
                .Include(s => s.ServisDurum)
                .Include(s => s.KategoriServisType)
                .Select(s => new ServisListesiViewModel
                {
                    ServisID = s.ServisID,
                    DateTime = s.DateTime,
                    MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "",
                    DepartmanAdi = s.Departman != null ? s.Departman.DepartmanAdi : "",
                    UrunMarkasi = s.Urun != null ? s.Urun.UrunMarkasi : "",
                    ServisDurumAdi = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "",
                    KategoriServisTypeAdi = s.KategoriServisType != null ? s.KategoriServisType.KategoriServisTypeAdi : ""
                })
                .OrderByDescending(s => s.ServisID)
                .ToListAsync();
            ViewBag.ServisListesi = servisListesi.ToList();
            return View();
        }
        public async Task<IActionResult> ServisDetay(int id)
        {
            var servis = await _context.Servisler.Include(s => s.ApplicationUser).Include(s => s.Musteri)
                .Include(s => s.ServisIslemPersoneller)
                .Include(s => s.Ucretlendirmeler)
                .Include(s => s.ServisDurum)
                .Include(s => s.KategoriServisType)
                .Include(s => s.Departman).Include(s => s.Urun)
                .SingleOrDefaultAsync(s => s.ServisID == id);

            if (servis == null)
            {
                return NotFound(); // Veya View("Error")
            }

            ViewData["KategoriServisTipleri"] = await _context.KategoriServisTypelar.ToListAsync();
            ViewData["ServisDurumlar"] = await _context.ServisDurumlar.ToListAsync();
            ViewBag.IslemYapanPersoneller = await _context.ApplicationUsers.ToListAsync();

            var musteri = await _context.Musteriler
                .Include(m => m.Departmanlar)
                .FirstOrDefaultAsync(m => m.MusteriID == servis.MusteriID);

            // ViewBag.Departmanlar2 = musteri?.Departmanlar.ToList() ?? new List<Departman>();
            //ViewBag.MusteriID = servis.MusteriID;

            return View(servis);
        }

        // ServisController.cs içine eklenecek metodlar
        // ServisController.cs içine eklenecek metodlar

        [HttpPost]
        public async Task<IActionResult> UpdateServisDetay(int servisId, string servisKonusu, string servisAciklamasi,
            int? servisDurumId, int? servisTypeId, DateTime? randevuTarihi, string departmanAdi, string yetkiliKisi,
            string dahiliNo, string yetkilikGsm, string urunMarkasi, string urunModeli, string urunSeriNo,
            string alinanAksesuar, string urunIncelemesi, string musteriAdi, string musteriTelefon, string musteriGsm,
            string musteriAdres, DateTime? servisDateTime)
        {
            try
            {
                // Mevcut servisi bul
                var servis = await _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.Departman)
                    .Include(s => s.Urun)
                    .FirstOrDefaultAsync(s => s.ServisID == servisId);

                if (servis == null)
                {
                    return Json(new { success = false, message = "Servis bulunamadı!" });
                }

                // Giriş yapan kullanıcının ID'sini al
                var currentUserId = _userManager.GetUserId(User);

                // Servis güncelleme (ApplicationUserId hariç)
                servis.ServisKonusu = servisKonusu;
                servis.ServisAciklamasi = servisAciklamasi;
                servis.ServisDurumID = servisDurumId;
                servis.ServisTypeID = servisTypeId;
                servis.DateTime = servisDateTime ?? randevuTarihi; // Servis DateTime güncelle
                if (servis.ServisDurumID == 4)
                {
                    servis.TeslimEdenUserID = currentUserId; // Giriş yapan kullanıcının ID'si
                }
                else
                {
                    servis.TeslimEdenUserID = null;
                }
                // Departman güncelleme
                if (servis.Departman != null)
                {
                    servis.Departman.DepartmanAdi = departmanAdi;
                    servis.Departman.YetkiliKisi = yetkiliKisi;
                    servis.Departman.DahiliNo = dahiliNo;
                    servis.Departman.Gsm = yetkilikGsm;
                }

                // Müşteri güncelleme
                if (servis.Musteri != null)
                {
                    servis.Musteri.MusteriAdi = musteriAdi;
                    servis.Musteri.Telefon = musteriTelefon;
                    servis.Musteri.Gsm = musteriGsm;
                    servis.Musteri.MusteriAdres = musteriAdres;
                }

                // Ürün güncelleme
                if (servis.Urun != null)
                {
                    servis.Urun.UrunMarkasi = urunMarkasi;
                    servis.Urun.UrunModeli = urunModeli;
                    servis.Urun.UrunSeriNo = urunSeriNo;
                }

                // Servis ürün bilgileri güncelleme
                servis.TeslimAlinanAksesuar = alinanAksesuar;
                servis.UrunIncelemesi = urunIncelemesi;

                // Değişiklikleri kaydet
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Servis bilgileri başarıyla güncellendi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Güncelleme işlemi sırasında hata oluştu: " + ex.Message });
            }
        }


        // Yeni bir endpoint
        [HttpGet]
        public async Task<IActionResult> MusteriyeAitDepartmanlar(int musteriId)
        {
            var departmanlar = await _context.Departmanlar
                .Where(d => d.MusteriID == musteriId)
                .Select(d => new {
                    d.DepartmanID,
                    Ad = d.DepartmanAdi + " - " + d.YetkiliKisi
                })
                .ToListAsync();

            return Json(departmanlar);
        }

        [HttpPost]
        public async Task<IActionResult> ServiseYeniDepartmanEkle(Departman model)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(model.DepartmanAdi) ||
                    string.IsNullOrEmpty(model.YetkiliKisi) ||
                    string.IsNullOrEmpty(model.Gsm))
                {
                    return Json(new { success = false, message = "Zorunlu alanları doldurunuz." });
                }

                // Check if customer exists
                var musteri = await _context.Musteriler.FindAsync(model.MusteriID);
                if (musteri == null)
                {
                    return Json(new { success = false, message = "Müşteri bulunamadı." });
                }

                // Save the department
                await _context.Departmanlar.AddAsync(model);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Departman başarıyla eklendi.",
                    departman = new
                    {
                        departmanID = model.DepartmanID,
                        departmanAdi = model.DepartmanAdi,
                        yetkiliKisi = model.YetkiliKisi
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ServiseDepartmaniKaydet(int servisId, int departmanId)
        {
            try
            {
                // Validate inputs
                if (servisId <= 0 || departmanId <= 0)
                {
                    return Json(new { success = false, message = "Geçersiz servis veya departman ID." });
                }

                // Get the service
                var servis = await _context.Servisler.FindAsync(servisId);
                if (servis == null)
                {
                    return Json(new { success = false, message = "Servis bulunamadı." });
                }

                // Get the department
                var departman = await _context.Departmanlar.FindAsync(departmanId);
                if (departman == null)
                {
                    return Json(new { success = false, message = "Departman bulunamadı." });
                }

                // Update the service's department
                servis.DepartmanID = departmanId;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Departman servise başarıyla atandı.",
                    departmanAdi = departman.DepartmanAdi + " - " + departman.YetkiliKisi
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetDepartmanDetails(int departmanId)
        {
            try
            {
                var departman = await _context.Departmanlar.FindAsync(departmanId);

                if (departman == null)
                {
                    return Json(new { success = false, message = "Departman bulunamadı." });
                }

                return Json(new
                {
                    success = true,
                    departman = new
                    {
                        departmanAdi = departman.DepartmanAdi,
                        yetkiliKisi = departman.YetkiliKisi,
                        dahiliNo = departman.DahiliNo,
                        gsm = departman.Gsm,
                        email = departman.Email,
                        telefon = departman.Telefon
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }


        //servisdetay dropdowna Departman adı ve yetkili kişi getirmek
        [HttpGet]
        public IActionResult GetMusteriDepartmanlari(int musteriId)
        {
            var departmanlar = _context.Departmanlar
                .Where(d => d.MusteriID == musteriId)
                .Select(d => new {
                    departmanID = d.DepartmanID,
                    departmanAdi = d.DepartmanAdi,
                    yetkiliKisi = d.YetkiliKisi
                }).ToList();

            return Json(new { success = true, departmanlar });
        }

        [HttpPost]

        public async Task<IActionResult> ServiseYeniUrunEkle(Urun model)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(model.UrunMarkasi) ||
                    string.IsNullOrEmpty(model.UrunModeli) ||
                    string.IsNullOrEmpty(model.UrunSeriNo))
                {
                    return Json(new { success = false, message = "Zorunlu alanları doldurunuz." });
                }

                // Check if customer exists
                var musteri = await _context.Musteriler.FindAsync(model.MusteriID);
                if (musteri == null)
                {
                    return Json(new { success = false, message = "Müşteri bulunamadı." });
                }

                // Save the product
                await _context.Urunler.AddAsync(model);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Ürün başarıyla eklendi.",
                    urun = new
                    {
                        urunID = model.UrunID,
                        urunMarkasi = model.UrunMarkasi,
                        urunModeli = model.UrunModeli,
                        urunSeriNo = model.UrunSeriNo
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ServiseYeniUrunKaydet(int servisId, int urunId)
        {
            try
            {
                // Validate inputs
                if (servisId <= 0 || urunId <= 0)
                {
                    return Json(new { success = false, message = "Geçersiz servis veya ürün ID." });
                }

                // Get the service
                var servis = await _context.Servisler.FindAsync(servisId);
                if (servis == null)
                {
                    return Json(new { success = false, message = "Servis bulunamadı." });
                }

                // Get the product
                var urun = await _context.Urunler.FindAsync(urunId);
                if (urun == null)
                {
                    return Json(new { success = false, message = "Ürün bulunamadı." });
                }

                // Update the service's product
                servis.UrunID = urunId;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Ürün servise başarıyla atandı.",
                    urunBilgisi = urun.UrunMarkasi + " " + urun.UrunModeli + " (" + urun.UrunSeriNo + ")"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUrunDetails(int urunId)
        {
            try
            {
                var urun = await _context.Urunler.FindAsync(urunId);

                if (urun == null)
                {
                    return Json(new { success = false, message = "Ürün bulunamadı." });
                }

                return Json(new
                {
                    success = true,
                    urun = new
                    {
                        urunMarkasi = urun.UrunMarkasi,
                        urunModeli = urun.UrunModeli,
                        urunSeriNo = urun.UrunSeriNo
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        //Servis Detay Get Müşteri Ürünleri
        [HttpGet]
        public async Task<IActionResult> GetMusteriUrunleri(int musteriId)
        {
            try
            {
                var urunler = await _context.Urunler
                    .Where(u => u.MusteriID == musteriId && u.AktifMi == true)
                    .Select(u => new
                    {
                        urunID = u.UrunID,
                        urunMarkasi = u.UrunMarkasi,
                        urunModeli = u.UrunModeli,
                        urunSeriNo = u.UrunSeriNo
                    })
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    urunler = urunler
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Hata oluştu: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult ServiseAlinanUrunleriGetir(int servisId)
        {
            var servis = _context.Servisler
                                 .Include(s => s.Musteri)
                                 .FirstOrDefault(s => s.ServisID == servisId);

            if (servis == null)
                return Json(new List<object>()); // Hata düzeltildi

            var musteriId = servis.MusteriID;

            var urunler = _context.Urunler
                .Where(u => u.MusteriID == musteriId && u.AktifMi == true)
                .Select(u => new
                {
                    id = u.UrunID,
                    text = u.UrunMarkasi + " - " + u.UrunModeli + " (" + u.UrunSeriNo + ")"
                }).ToList();

            return Json(urunler);
        }


        [HttpGet]
        public IActionResult UcretlendirmeModal()
        {
            var model = new UcretlendirmeViewModel
            {
                KdvTipler = _context.KdvTipleri.Select(x => new SelectListItem { Value = x.KdvTipID.ToString(), Text = x.KdvTipAdi }).ToList(),
                ParaTipler = _context.ParaTipleri.Select(x => new SelectListItem { Value = x.ParaTipID.ToString(), Text = x.ParaTipAdi }).ToList(),
                UrunTipler = _context.UrunTipler.Select(x => new SelectListItem { Value = x.UrunTipID.ToString(), Text = x.UrunTipAdi }).ToList()
            };

            return PartialView("_UcretlendirmePartial", model);
        }

        [HttpGet]
        public async Task<JsonResult> GetTahsilatDurumTipleri()
        {
            var tahsilatDurumTipleri = await _context.TahsilatDurumuTipler
                .Select(x => new { id = x.TahsilatDurumID, text = x.DurumAdi })
                .ToListAsync();

            return Json(tahsilatDurumTipleri);
        }


        // Tahsilat kayıt etmek için
        [HttpPost]
        public async Task<JsonResult> AddTahsilat([FromBody] TahsilatViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var tahsilat = new Tahsilatlar
                    {
                        TahsilatAciklamasi = model.TahsilatAciklamasi,
                        TahsilatDurumID = model.TahsilatDurumID,
                        ServisID = model.ServisID
                    };

                    await _context.Tahsilatlar.AddAsync(tahsilat);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true, message = "Tahsilat başarıyla kaydedildi." });
                }
                return Json(new { success = false, message = "Eksik veya hatalı bilgi!" });
            }
            catch (Exception error)
            {
                return Json(new { success = false, message = error.Message });
            }
        }

        [HttpGet]

        //tahsilattan müşteriye gidebilirim include ile Musteriden de tahsilattan ServisIslemyapanpersonele thenınclude ile gidebilirim yani birzincir halkası şeklinde then ınclude ile gidebilirim 
        public IActionResult GetFaturaEdilecekList()
        {
            var tahsilatlar = _context.Tahsilatlar
                .Where(t => t.TahsilatDurumID == 9)
                .Include(t => t.Servis)
                    .ThenInclude(s => s.Musteri)
                .Include(t => t.Servis)
                    .ThenInclude(s => s.ServisIslemPersoneller)
                        .ThenInclude(sip => sip.ApplicationUser)
                .Include(t => t.Servis.ServisDurum)
                .Select(t => new
                {
                    tahsilatID = t.TahsilatID,
                    musteriAdi = t.Servis.Musteri.MusteriAdi,
                    servisKonusu = t.Servis.ServisKonusu,
                    servisDurumu = t.Servis.ServisDurum.ServisDurumAdi,
                    servisTarihi = t.Servis.DateTime.HasValue ? t.Servis.DateTime.Value.ToString("dd.MM.yyyy HH:mm") : "",
                    // Convert the list to a comma-separated string
                    //ilgilenenPersonel = string.Join(", ", t.Servis.ServisIslemPersoneller.Select(x => x.ApplicationUser.Name)),
                    ilgilenenPersonel = string.Join(", ", t.Servis.ServisIslemPersoneller
    .Select(x => x.ApplicationUser.Name + " " + x.ApplicationUser.Surname)),
                    servisID = t.Servis.ServisID
                })
                .ToList();

            return Json(new { data = tahsilatlar });
        }

        //[HttpGet]
        //public IActionResult GetServislerByDurum(int servisDurumID)
        //{
        //    var servisler = _context.Servisler
        //        .Include(s => s.Musteri)
        //        .Include(s => s.ServisDurum)
        //        .Include(s => s.Departman)
        //        .Include(s => s.ServisIslemPersoneller)
        //            .ThenInclude(sp => sp.ApplicationUser)
        //        .Where(s => s.ServisDurumID == servisDurumID)
        //        .Select(s => new ServisViewModel
        //        {
        //            ServisID = s.ServisID,
        //            MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
        //            ServisKonusu = s.ServisKonusu ?? "—",
        //            ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
        //            Tarih = s.DateTime,
        //            YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
        //            ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
        //                ? string.Join(", ", s.ServisIslemPersoneller.Select(sp => sp.ApplicationUser.Name + " " + sp.ApplicationUser.Surname))
        //                : "—"
        //        })
        //        .ToList();

        //    return PartialView("_ServisListesiPartial", servisler ?? new List<ServisViewModel>());
        //}
        // ServisController.cs içinde
        [HttpGet]
        public IActionResult GetTeslimEdenBilgisi(int servisId)
        {
            try
            {
                var servis = _context.Servisler
                    .Include(s => s.ApplicationUser) // TeslimEdenUserID'ye karşılık gelen kullanıcı bilgisini dahil et
                    .FirstOrDefault(s => s.ServisID == servisId);

                if (servis != null && !string.IsNullOrEmpty(servis.TeslimEdenUserID))
                {
                    // TeslimEdenUserID'ye göre kullanıcı bilgisini al
                    var teslimEdenUser = _context.Users
                        .FirstOrDefault(u => u.Id == servis.TeslimEdenUserID);

                    if (teslimEdenUser != null)
                    {
                        var teslimEdenAdi = $"{teslimEdenUser.Name} {teslimEdenUser.Surname}";

                        return Json(new
                        {
                            success = true,
                            teslimEdenAdi = teslimEdenAdi
                        });
                    }
                }

                return Json(new
                {
                    success = false,
                    teslimEdenAdi = ""
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentUserInfoForServis(int? servisId = null)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kullanıcı giriş yapmamış"
                    });
                }

                var user = await _userManager.FindByIdAsync(currentUserId);

                if (user == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Kullanıcı bulunamadı"
                    });
                }

                // Eğer servis ID'si varsa, o serviste TeslimEdenUserID kontrolü yap
                if (servisId.HasValue)
                {
                    var servis = await _context.Servisler
                        .FirstOrDefaultAsync(s => s.ServisID == servisId.Value);

                    // Eğer servis mevcutsa ve TeslimEdenUserID boşsa, kullanıcı bilgilerini döndür
                    if (servis != null && string.IsNullOrEmpty(servis.TeslimEdenUserID))
                    {
                        var fullName = $"{user.Name} {user.Surname}".Trim();
                        return Json(new
                        {
                            success = true,
                            fullName = fullName,
                            userId = currentUserId,
                            canAssign = true
                        });
                    }
                    else if (servis != null && !string.IsNullOrEmpty(servis.TeslimEdenUserID))
                    {
                        // Zaten atanmış bir kullanıcı var, o kullanıcının bilgilerini getir
                        var assignedUser = await _userManager.FindByIdAsync(servis.TeslimEdenUserID);
                        if (assignedUser != null)
                        {
                            var assignedFullName = $"{assignedUser.Name} {assignedUser.Surname}".Trim();
                            return Json(new
                            {
                                success = true,
                                fullName = assignedFullName,
                                userId = servis.TeslimEdenUserID,
                                canAssign = false
                            });
                        }
                    }
                }

                var currentUserFullName = $"{user.Name} {user.Surname}".Trim();
                return Json(new
                {
                    success = true,
                    fullName = currentUserFullName,
                    userId = currentUserId,
                    canAssign = true
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Bir hata oluştu: " + ex.Message
                });
            }
        }

        public async Task<IActionResult> MyServices()
        {
            var userId = _userManager.GetUserId(User);

            var servisler = await _context.Servisler
                .Where(s => s.ApplicationUserId == userId)
                .Include(s => s.ApplicationUser)
                .ToListAsync();

            return View(servisler);
        }


        [HttpGet]
        public IActionResult GetServislerByDurum(int servisDurumID)
        {
            try
            {
                var servisler = _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.ServisDurum)
                    .Include(s => s.Departman)
                    .Include(s => s.ServisIslemPersoneller)
                        .ThenInclude(sp => sp.ApplicationUser)
                    .Where(s => s.ServisDurumID == servisDurumID)
                    .Select(s => new ServisViewModel
                    {
                        ServisID = s.ServisID,
                        MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
                        ServisKonusu = s.ServisKonusu ?? "—",
                        ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
                        Tarih = s.DateTime,
                        YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
                        ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
                            ? string.Join(", ", s.ServisIslemPersoneller.Select(sp => sp.ApplicationUser.Name + " " + sp.ApplicationUser.Surname))
                            : "—"
                    })
                    .ToList();

                return PartialView("_ServisListesiPartial", servisler);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetServislerByDurum: {ex.Message}");
                return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
            }



        }

        //11[HttpGet]
        //public async Task<IActionResult> GetKullanicininServisleri()
        //{
        //    try
        //    {
        //        // Giriş yapan kullanıcının ID'sini al - ASP.NET Core Identity için
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // User ID
        //        var userName = User.Identity.Name; // Username

        //        System.Diagnostics.Debug.WriteLine($"Current User ID: {userId}");
        //        System.Diagnostics.Debug.WriteLine($"Current User Name: {userName}");

        //        if (string.IsNullOrEmpty(userId))
        //        {
        //            System.Diagnostics.Debug.WriteLine("User not authenticated");
        //            return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
        //        }

        //        // Kullanıcının servislerini getir - birkaç farklı yol deneyebiliriz
        //        var servisler = await _context.Servisler
        //            .Include(s => s.Musteri)
        //            .Include(s => s.ServisDurum)
        //            .Include(s => s.Departman)
        //            .Include(s => s.ServisIslemPersoneller)
        //                .ThenInclude(sp => sp.ApplicationUser)
        //            .Where(s =>
        //                // Kullanıcı servise atanmış personel olarak kayıtlı
        //                s.ServisIslemPersoneller.Any(sp => sp.ApplicationUser.Id == userId) ||
        //                // Veya kullanıcı username ile kayıtlı (alternatif)
        //                s.ServisIslemPersoneller.Any(sp => sp.ApplicationUser.UserName == userName) ||
        //                // Veya servisi kullancı oluşturmuş (eğer CreatedBy field'ı varsa)
        //                s.CreatedBy == userId
        //            )
        //            .Select(s => new ServisViewModel
        //            {
        //                ServisID = s.ServisID,
        //                MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
        //                ServisKonusu = s.ServisKonusu ?? "—",
        //                ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
        //                Tarih = s.DateTime,
        //                YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
        //                ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
        //                    ? string.Join(", ", s.ServisIslemPersoneller.Select(sp => sp.ApplicationUser.Name + " " + sp.ApplicationUser.Surname))
        //                    : "—"
        //            })
        //            .ToListAsync();

        //        System.Diagnostics.Debug.WriteLine($"Found {servisler.Count} services for user");

        //        // Eğer hiç servis bulunamazsa test verisi ekle (geliştirme aşamasında)
        //        if (!servisler.Any())
        //        {
        //            System.Diagnostics.Debug.WriteLine("No services found, adding test data");
        //            servisler.Add(new ServisViewModel
        //            {
        //                ServisID = 999,
        //                MusteriAdi = "Test Müşteri (Kullanıcı Servisi)",
        //                ServisKonusu = "Test - Kullanıcıya ait servis",
        //                ServisDurumu = "Aktif",
        //                Tarih = DateTime.Now,
        //                YetkiliKisi = User.Identity.Name,
        //                ilgilenenpersonelAdi = User.Identity.Name
        //            });
        //        }

        //        return PartialView("_ServisListesiPartial", servisler);
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Error in GetKullanicininServisleri: {ex.Message}");
        //        System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

        //        return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
        //    }
        //}

        [HttpGet]
        public IActionResult GetKullanicininServisleri()
        {
            try
            {
                var userId = User.Identity.Name;
                System.Diagnostics.Debug.WriteLine($"User ID: {userId}");

                // Get the ApplicationUser ID based on UserName
                var applicationUser = _context.Users.FirstOrDefault(u => u.UserName == userId);
                if (applicationUser == null)
                {
                    System.Diagnostics.Debug.WriteLine("User not found");
                    return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
                }

                var servisler = _context.Servisler
                    .Include(s => s.Musteri)
                    .Include(s => s.ServisDurum)
                    .Include(s => s.Departman)
                    .Include(s => s.ApplicationUser) // Include the ApplicationUser for the service
                    .Where(s => s.ApplicationUserId == applicationUser.Id) // Filter by ApplicationUserId
                    .Select(s => new ServisViewModel
                    {
                        ServisID = s.ServisID,
                        MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
                        ServisKonusu = s.ServisKonusu ?? "—",
                        ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
                        Tarih = s.DateTime,
                        YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
                        ilgilenenpersonelAdi = s.ApplicationUser != null
                            ? s.ApplicationUser.Name + " " + s.ApplicationUser.Surname
                            : "—"
                    })
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Found {servisler.Count} user services");

                return PartialView("_ServisListesiPartial", servisler);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetKullanicininServisleri: {ex.Message}");
                return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
            }
        }

        //[HttpGet]
        //public IActionResult GetKullanicininServisleri()
        //{
        //    try
        //    {
        //        // Burada kullanıcının kendi servislerini getiren logic olmalı
        //        // Örnek implementation:
        //        var userId = User.Identity.Name; // veya User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        //        var servisler = _context.Servisler
        //            .Include(s => s.Musteri)
        //            .Include(s => s.ServisDurum)
        //            .Include(s => s.Departman)
        //            .Include(s => s.ServisIslemPersoneller)
        //                .ThenInclude(sp => sp.ApplicationUser)
        //            .Where(s => s.ServisIslemPersoneller.Any(sp => sp.ApplicationUser.UserName == userId))
        //            .Select(s => new ServisViewModel
        //            {
        //                ServisID = s.ServisID,
        //                MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
        //                ServisKonusu = s.ServisKonusu ?? "—",
        //                ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
        //                Tarih = s.DateTime,
        //                YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
        //                ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
        //                    ? string.Join(", ", s.ServisIslemPersoneller.Select(sp => sp.ApplicationUser.Name + " " + sp.ApplicationUser.Surname))
        //                    : "—"
        //            })
        //            .ToList();

        //        var result = servisler ?? new List<ServisViewModel>();

        //        return PartialView("_ServisListesiPartial", result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return PartialView("_ServisListesiPartial", new List<ServisViewModel>());
        //    }
        //}


        //[HttpGet]
        //public IActionResult GetKullanicininServisleri()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var servisler = _context.Servisler
        //        .Include(s => s.Musteri)
        //        .Include(s => s.ServisDurum)
        //        .Include(s => s.Departman)
        //        .Include(s => s.ServisIslemPersoneller)
        //            .ThenInclude(sp => sp.ApplicationUser)
        //        .Where(s => s.ApplicationUserId == userId)
        //        .Select(s => new ServisViewModel
        //        {
        //            ServisID = s.ServisID,
        //            MusteriAdi = s.Musteri != null ? s.Musteri.MusteriAdi : "—",
        //            ServisKonusu = s.ServisKonusu ?? "—",
        //            ServisDurumu = s.ServisDurum != null ? s.ServisDurum.ServisDurumAdi : "—",
        //            Tarih = s.DateTime,
        //            YetkiliKisi = s.Departman != null ? s.Departman.YetkiliKisi : "—",
        //            ilgilenenpersonelAdi = s.ServisIslemPersoneller.Any()
        //                ? string.Join(", ", s.ServisIslemPersoneller.Select(p => p.ApplicationUser.Name + " " + p.ApplicationUser.Surname))
        //                : "—"
        //        })
        //        .ToList();

        //    ViewBag.ServisSayisi = servisler.Count;
        //    return PartialView("_ServisListesiPartial", servisler ?? new List<ServisViewModel>());
        //}
        public IActionResult OdemeDurumuFaturaEdilecekListe()
        {
            return View();
        }
     
     
    }

}
