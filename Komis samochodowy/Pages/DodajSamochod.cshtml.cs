using Komis_samochodowy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Komis_samochodowy.Pages
{

        public class DodajModel : PageModel
        {
        // Z rz¹dania http post, dane z formularza zostan¹ zmapowane do tej w³aœciwoœci
        [BindProperty]
            public Samochod NowySamochod { get; set; }

            public void OnGet()
            {
            }

            public IActionResult OnPost()
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

            int noweId = IndexModel._samochody.Count + 1;
                NowySamochod.Id = noweId;

                IndexModel._samochody.Add(NowySamochod);

                return RedirectToPage("/Index");
            }
        }
    }
