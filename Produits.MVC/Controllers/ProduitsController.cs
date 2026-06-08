using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Produits.MVC.Models;
using Produits.MVC.Services;

namespace Produits.MVC.Controllers
{
    public class ProduitsController : Controller
    {
        private readonly GestionProduits gestionProduits = new GestionProduits();

        // GET: ProduitsController
        public async Task <ActionResult> Index(string nom)
        {

            if (nom != null)
            {
                var produitFiltre =  await gestionProduits.ObtenirSelonNomAsync(nom);
                return View(produitFiltre);
            }
            var listeProduit = await gestionProduits.ObtenirToutAsync();
            return View(listeProduit);
        }

        // GET: ProduitsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProduitsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProduitsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <ActionResult> Create(Produit produit)
        {
            if (ModelState.IsValid)
            {
                await gestionProduits.AjouterAsync(produit);
                return RedirectToAction(nameof(Index));
            }
            return View(produit);
        }
        

        // GET: ProduitsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            Produit produit = await gestionProduits.ObtenirSelonIdAsync(id);
            return View(produit);
        }

        // POST: ProduitsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Produit produit)
        {
            Produit produitExistant = await gestionProduits.ObtenirSelonIdAsync(id);
            if (produitExistant.Vedette)
            {
                ModelState.AddModelError("", "Le produit vedette ne peut être modifié");
                return View(produit);
            }

            if (ModelState.IsValid)
            {
                await gestionProduits.ModifierAsync(produit);
                return RedirectToAction(nameof(Index));
            }
            return View(produit);
        }

        // GET: ProduitsController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            Produit produit = await gestionProduits.ObtenirSelonIdAsync(id);
            return View(produit);
        }

        // POST: ProduitsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Produit produit)
        {
            Produit produitDelete = await gestionProduits.ObtenirSelonIdAsync(produit.Id);

            if (produitDelete.Vedette)
            {
                ModelState.AddModelError("", "Le produit vedette ne peut être supprimé");
                return View(produitDelete);
            }
            else
                {
                    await gestionProduits.SupprimerProduitAsync(produit.Id);
                    return RedirectToAction(nameof(Index));
                }          
        }    

    }
}
