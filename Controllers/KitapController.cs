using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Kutuphane1MVC.Models;
using System.Security.Cryptography.X509Certificates;

namespace Kutuphane1MVC.Controllers;

public class KitapController : Controller
{
    private readonly ILogger<KitapController> _logger;

    public KitapController(ILogger<KitapController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        if(Veritabani.KitapListesi.Count == 0)

        {
            Veritabani.KitapListesi.Clear();
        }
        
        List<Kitap> kitaplar = new List<Kitap>()
        
        
        {
            new Kitap(){Id=1, Ad="Sefiller", Yazar="Victor Hugo", Kategori="Klasik", SayfaSayisi="1234"},

            new Kitap(){Id=2, Ad="Suç ve Ceza", Yazar="Fyodor Dostoyevski", Kategori="Klasik", SayfaSayisi="5678"},

            new Kitap(){Id=3, Ad="Yabancı", Yazar="Albert Camus", Kategori="Felsefi Roman", SayfaSayisi="4321"},

            new Kitap(){Id=4, Ad="Simyacı", Yazar="Paulo Coelho", Kategori="Macera", SayfaSayisi="8765"},

            new Kitap(){Id=5, Ad="Kürk Mantolu Madonna", Yazar="Sabahattin Ali", Kategori="Türk Edebiyatı", SayfaSayisi="3456"},

            new Kitap(){Id=6, Ad="1984", Yazar="George Orwell", Kategori="Distopya", SayfaSayisi="2345"},

            new Kitap(){Id=7, Ad="Hayvan Çiftliği", Yazar="George Orwell", Kategori="Siyasi Alegori", SayfaSayisi="1234"},

            new Kitap(){Id=8, Ad="Karamazov Kardeşler", Yazar="Fyodor Dostoyevski", Kategori="Klasik", SayfaSayisi="5678"},

            new Kitap(){Id=9, Ad="Savaş ve Barış", Yazar="Lev Tolstoy", Kategori="Klasik", SayfaSayisi="4321"},

            new Kitap(){Id=10, Ad="Bülbülü Öldürmek", Yazar="Harper Lee", Kategori="Klasik", SayfaSayisi="8765"},
        };

        Veritabani.KitapListesi.AddRange(kitaplar);
        
        

        return View(Veritabani.KitapListesi);

    }
    
    
    public IActionResult Sil(int id)
    {if(Veritabani.KitapListesi.Count > 10)
        
        {
            Kitap kitap = Veritabani.KitapListesi.FirstOrDefault(k => k.Id == id);
            if (kitap != null)
            {
                Veritabani.KitapListesi.Remove(kitap);
            }
        }
        return RedirectToAction("Index");
    }



    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }
    [HttpPost]

    public IActionResult Ekle(Kitap kitap)
    {
        Veritabani.KitapListesi.Add(kitap);
        return RedirectToAction("Index");
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
