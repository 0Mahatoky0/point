using Model;

namespace Exeption;
class BalleNonCadrerExeption : Exception
{
    public Balle Balle {get;}
    public Grille Grille {get;}

    public BalleNonCadrerExeption(Balle balle,Grille grille) :
    base("La Balle n est pas cadrer : " + balle)
    {
        Balle = balle;
        Grille = grille;
    }
}