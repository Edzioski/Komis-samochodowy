using Komis_samochodowy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Komis_samochodowy.Pages
{
    public class IndexModel : PageModel
    {
        // Postawowa lista samochodów, która bêdzie wyœwietlana na stronie. W prawdziwej aplikacji dane te pochodzi³yby z bazy danych.
        public static List<Samochod> _samochody = new List<Samochod>
        {
            new Samochod { Id = 1, Marka = "Audi", Model = "A4", RokProdukcji = 2015, Cena = 45000 },
            new Samochod { Id = 2, Marka = "Toyota", Model = "Yaris", RokProdukcji = 2018, Cena = 38000 }
        };

        public List<Samochod> Samochody => _samochody;

        public void OnGet()
        {
        }

        // Metoda do usuwania auta. Przyjmuje parametr 'id' z formularza w tabeli
        public IActionResult OnPostUsun(int id)
        {
            Samochod DoUsuniecia = _samochody.FirstOrDefault(s => s.Id == id);
            if (DoUsuniecia != null)
            {
                _samochody.Remove(DoUsuniecia);
            }
            return RedirectToPage();
        }
    }
}