using Model;

namespace Service;
class JoueurService
{
    public Joueur JoueurCourant{get;set;}
    public int NumeroTour ; 
    public List<Joueur> ListJoueurs;

    public JoueurService( List<Joueur> joueurs)
    {
        ListJoueurs = joueurs;
        JoueurCourant = ListJoueurs[0];
    }

    public void JourSuivant()
    {
        NumeroTour += 1 ; 
        int indexJoueur  = NumeroTour % ListJoueurs.Count;
        Joueur joueurSuivant = ListJoueurs[indexJoueur];
        JoueurCourant = joueurSuivant;
    }
}