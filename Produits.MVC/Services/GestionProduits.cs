using Produits.MVC.Models;

namespace Produits.MVC.Services
{
    public class GestionProduits
    {
        private static List<Produit> _produits;

        private string CheminFichier = @"./produits.csv";
        public GestionProduits()
        {
            _produits = new List<Produit>();
            if (!File.Exists(CheminFichier))
                File.Create(CheminFichier).Close();
        }


        public async Task<List<Produit>> ObtenirToutAsync()
        {
            if (_produits.Count == 0 || _produits == null)
            {
                await ChargerToutAsync();
            }
            return _produits;
        }

        public async Task<Produit> ObtenirSelonIdAsync(int id)
        {
            var produits = await ObtenirToutAsync();
            return produits.SingleOrDefault(p => p.Id == id);
        }

        public async Task <List<Produit>> ObtenirSelonNomAsync(string nom)
        {
            var produits = await ObtenirToutAsync();
            return produits.FindAll(p => p.Nom.ToLower().Contains(nom.ToLower()) || p.Vedette==true);
        }

        public async Task AjouterAsync(Produit produit)
        {
            await ObtenirToutAsync();
            //Génération du nouvel Id
            int id = 1;
            if (_produits.Any())
                id = _produits.Max(p => p.Id) + 1;

            produit.Id = id;

            //Si le nouveau produit est vedette
            if (produit.Vedette)
            {
                //On va chercher le précédent produit vedette
                Produit produitVedette = _produits.FirstOrDefault(p => p.Vedette);
                if (produitVedette != null)
                {
                    produitVedette.Vedette = false;
                }
            }
            _produits.Add(produit);
            await EnregistrerToutAsync();
        }

        public async Task ModifierAsync(Produit produit)
        {
            Produit produitExistant = await ObtenirSelonIdAsync(produit.Id);
            if (produitExistant != null)
            {
                produitExistant.Nom = produit.Nom;
                produitExistant.Description = produit.Description;
                produitExistant.Prix = produit.Prix;
                produitExistant.Quantite = produit.Quantite;
                produitExistant.Image = produit.Image;
                produitExistant.Vedette = produit.Vedette;
                await EnregistrerToutAsync();
            }
        }

        public async Task SupprimerProduitAsync(int id)
        {
            Produit produitExistant = await ObtenirSelonIdAsync(id);
            if (produitExistant != null)
            {
                _produits.Remove(produitExistant);
                await EnregistrerToutAsync();
            }
        }


        protected async Task EnregistrerToutAsync()
        {
            using (StreamWriter sw = new StreamWriter(CheminFichier))
            {
                foreach (Produit produit in _produits)
                {
                    await sw.WriteLineAsync(produit.Id + ";" + produit.Nom + ";" + produit.Description + ";" + produit.Prix + ";" + produit.Quantite + ";" + produit.Image + ";" + produit.Vedette);
                }
            }
        }

        //protected async Task EnregistrerProduitAsync(Produit produit)
        //{
        //    using (StreamWriter sw = new StreamWriter(CheminFichier, true))
        //    {
        //        await sw.WriteLineAsync(produit.Id + ";" + produit.Nom + ";" + produit.Description + ";" + produit.Prix + ";" + produit.Quantite + ";" + produit.Image + ";" + produit.Vedette);

        //    }
        //}

        protected async Task ChargerToutAsync()
        {
            using (StreamReader sr = new StreamReader(CheminFichier))
            {
                string ligne;
                while ((ligne = await sr.ReadLineAsync()) != null)
                {
                    string[] champs = ligne.Split(";");
                    Produit produit = new Produit();
                    produit.Id = int.Parse(champs[0]);
                    produit.Nom = champs[1];
                    produit.Description = champs[2];
                    produit.Prix = decimal.Parse(champs[3]);
                    produit.Quantite = int.Parse(champs[4]);
                    produit.Image = champs[5];
                    produit.Vedette = bool.Parse(champs[6]);
                    _produits.Add(produit);
                }
            }
        }
    }
}
