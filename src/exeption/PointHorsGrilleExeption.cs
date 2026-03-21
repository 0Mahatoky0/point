using Model;

namespace Exeption;
class PointHorsGrilleExeption : Exception 
{
    public Grille Grille {get;}
    public  Point Point ;

    public PointHorsGrilleExeption(Grille grille , Point point ) :
    base("Le point " + point.ToString() + " est Hors du grille de taille : " + grille.Taille )
    {
        Grille = grille;
        Point = point;
    }
}