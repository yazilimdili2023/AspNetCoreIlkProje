using AspNetIlkProje.Models;

namespace AspNetIlkProje.Models
{
    public class Haber
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }



        public static List<Haber> Haberler = new List<Haber>
        {
            new Haber { Id = 1, Baslik = "Ekonomide Yeni Gelişmeler", Icerik = "Piyasalar bugün hareketli bir seyir izledi." },
            new Haber { Id = 2, Baslik = "Teknoloji Devinden Yeni Ürün", Icerik = "Şirket, yeni telefon modelini tanıttı." },
            new Haber { Id = 3, Baslik = "Spor Dünyasında Transfer Sezonu", Icerik = "Takımlar yeni transferlerini açıkladı." },
            new Haber { Id = 4, Baslik = "Hava Durumu Uyarısı", Icerik = "Meteoroloji, bölgede sağanak yağış bekliyor." },
            new Haber { Id = 5, Baslik = "Eğitimde Yeni Dönem Başlıyor", Icerik = "Okullar yeni eğitim yılına hazırlanıyor." }
        };



    }



}

//public class HaberViewModel
//{
//    public List<Haber> Haberler { get; set; }
//    public int ToplamHaber { get; set; }
//    public string SonHaber { get; set; }
//}
//var haberler = HaberData.Haberler;
//var model = new HaberViewModel
//{
//    Haberler = haberler,
//    ToplamHaber = haberler.Count,
//    SonHaber = haberler.LastOrDefault()?.Baslik
//};
//return View(model);