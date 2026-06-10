using Komis_samochodowy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Komis_samochodowy.Pages
{
    public class EdytujModel : PageModel
    {
        [BindProperty]
        public Samochod EdytowanySamochod { get; set; }

        public IActionResult OnGet(int id)
        {
            EdytowanySamochod = Komis_samochodowy.Pages.IndexModel._samochody.FirstOrDefault(s => s.Id == id);

            if (EdytowanySamochod == null)
            {
                return RedirectToPage("/Index"); // Jeœli nie ma takiego auta, wracamy
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var autoWBloku = IndexModel._samochody.FirstOrDefault(s => s.Id == id);
            if (autoWBloku != null)
            {
                autoWBloku.Marka = EdytowanySamochod.Marka;
                autoWBloku.Model = EdytowanySamochod.Model;
                autoWBloku.RokProdukcji = EdytowanySamochod.RokProdukcji;
                autoWBloku.Cena = EdytowanySamochod.Cena;
            }

            return RedirectToPage("/Index");
        }
    }
}
