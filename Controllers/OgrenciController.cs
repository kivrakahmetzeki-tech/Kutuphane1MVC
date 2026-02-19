using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Kutuphane1MVC.Models;

namespace Kutuphane1MVC.Controllers;

public class OgrencilerController : Controller
{
    private readonly ILogger<OgrencilerController> _logger;

    public OgrencilerController(ILogger<OgrencilerController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        
        List    <Ogrenci> ogrenciler = new List<Ogrenci>()
        {
            new Ogrenci(){Id=1, Ad="Ahmet", Soyad="Yilmaz", Sinif="10-A", Yas="15"},
            
            new Ogrenci(){Id=2, Ad="Mehmet", Soyad="Demir", Sinif="11-B", Yas="16"},
            
            new Ogrenci(){Id=3, Ad="Ayse", Soyad="Kara", Sinif="12-C", Yas="17"},
            
            new Ogrenci(){Id=4, Ad="Fatma", Soyad="Sari", Sinif="10-A", Yas="15"},
            
            new Ogrenci(){Id=5, Ad="Ali", Soyad="Can", Sinif="11-B", Yas="16"},
            
            new Ogrenci(){Id=6, Ad="Zeynep", Soyad="Yildiz", Sinif="12-C", Yas="17"},
            
            new Ogrenci(){Id=7, Ad="Emre", Soyad="Kaplan", Sinif="10-A", Yas="15"},
            
            new Ogrenci(){Id=8, Ad="Elif", Soyad="Gunes", Sinif="11-B", Yas="16"},
          
            new Ogrenci(){Id=9, Ad="Murat", Soyad="Kilic", Sinif="12-C", Yas="17"},


        };
        ViewBag.Ogrenciler = ogrenciler;
        return View(ogrenciler);
    }
    
    [HttpGet]


    public IActionResult Ekle(Ogrenci ogrenci)
    {

        Veritabaniiii.OgrenciListesi.Add(ogrenci);
        return RedirectToAction("Index");
    
    }

    [HttpPost]


   



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
