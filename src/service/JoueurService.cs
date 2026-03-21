using Model;

namespace Service;
class JoueurService
{
    public Joueur JoueurCourant{get;set;}
    public List<Joueur> ListJoueurs;

    public JoueurService( List<Joueur> joueurs)
    {
        ListJoueurs = joueurs;
        JoueurCourant = ListJoueurs[0];
    }
}