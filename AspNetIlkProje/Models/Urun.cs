namespace AspNetIlkProje.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }



    public static List<Urun> urunler = new List<Urun>
{
    new Urun { Id = 1, Baslik = "Kablosuz Kulaklık", Icerik = "Yüksek ses kalitesi ve uzun pil ömrü sunan kablosuz kulaklık." },
    new Urun { Id = 2, Baslik = "Akıllı Saat", Icerik = "Nabız ölçer ve bildirim özellikli akıllı saat." },
    new Urun { Id = 3, Baslik = "Mekanik Klavye", Icerik = "RGB aydınlatmalı, hızlı tepkili mekanik klavye." },
    new Urun { Id = 4, Baslik = "Taşınabilir Şarj Cihazı", Icerik = "10000mAh kapasiteli hızlı şarj özellikli powerbank." },
    new Urun { Id = 5, Baslik = "Bluetooth Hoparlör", Icerik = "Su geçirmez, taşınabilir bluetooth hoparlör." }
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