using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{

    //Şöyle birşey yapmak istiyorum Admin sayfası olsun.Yani Admine ait setting sayfası olsun.Setting sayfasında kullanıcı kayıtları yapmak istiyorum yani bir Register formu olacak. Admin olan sayfaya giriş yaptığında sadece admine setting sayfası görünsün.Admin kullanıcı setting sayfasından Asp.netNetUser veri tablosunda bulunan Role sutununa ait admin, muhasebe yetkili personel veya başka role sahip kullanıcı adlar ile, ve adı, soyadı, email, şifre ve şifreyi doğrula gibi alanlarla kayıt yapsın. Admin bu kayıt işlemi yaptıktan sonra setting sayfasında yani Register bölümünde hangi rolleri kayıt yapmışsa dropdownlistte sayfa yenilenmeden bu bu rolerin isimlerini görsün.Sayfa yenilenmeden ajaxla rol kayıtlarını kayıt yapabiliriz.Şifre doğrula alanları mümkünse ücret ödenmeden mail üzerinden doğrulamak istiyorum.IdentitydbContext yapısı kullanarak yaz.IDentityDbContext kullanıyorum.. Projeyi ve Aşağıda yazdığım ApplicationUser clasını dikate alarak yaz.Admin setting sayfasıdan kayıt işlemi gerçekleştikten sonra sayfa yenilenmeden Datatablelistelesinde listelesin, ister güncellesin.ister silsin.Ve ister adı, soyadı, mail, veya rollerini alanlarını güncellesin.silme güncelleme ikon butonları olsun.silme işlemi gerçekleştikten sonra toastır ile silme yada güncelleme mesajları verilsin.Birtane aşağıda Login sayafası hazırladım.Şekilli setting sayfasında bulunan Register formunu siz söylenenlere uygun siz hazırlayın


    //AspNetUsers tablolarını oluşturur migration uygula
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Surname { get; set; }

        [Required]
        public string? Role { get; set; }

        public ICollection<Servis> Servisler { get; set; } = new List<Servis>();

        public ICollection<ServisIslemPersonel> ServisIslemPersoneller { get; set; } = new List<ServisIslemPersonel>();
        public override string? NormalizedUserName
        {
            get => base.NormalizedUserName;
            set => base.NormalizedUserName = value?.ToUpperInvariant();
        }

        public override string? NormalizedEmail
        {
            get => base.NormalizedEmail;
            set => base.NormalizedEmail = value?.ToUpperInvariant();
        }
    }


}
