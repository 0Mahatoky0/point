using Model;
using Service;

namespace Exeption;
class CannonJoueurIntrovableExeption : Exception 
{
    public  Joueur Joueur {get;}
    public CannonService CannonService {get;}

    public CannonJoueurIntrovableExeption(Joueur joueur,CannonService cannonService) :
    base("Le joueur  : " + joueur.ToString() + " n a pas de cannon ")
    {
        CannonService = cannonService;
        Joueur = joueur;
    }
}