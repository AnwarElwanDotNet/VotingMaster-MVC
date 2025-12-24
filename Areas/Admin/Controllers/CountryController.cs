using Microsoft.AspNetCore.Mvc;
using VoteMaster;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class CountryController : Controller
    {
        ClsCountries clsCountries = new ClsCountries();
        // GET: CountryController
        public ActionResult List()
        {
            return View(clsCountries.GetAllCountries());
        }

        public ActionResult Edit(int? id)
        {
            var Country = new CountryModel();
            if (id != null)
            {
                Country = clsCountries.editCountryById(id);
            }
            return View(Country);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(CountryModel country)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", country);
            }

            clsCountries.saveCountry(country);

            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            clsCountries.deleteCountry(id);
            return RedirectToAction("List");
        }

    }
}
