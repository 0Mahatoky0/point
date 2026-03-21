using Model;

namespace Exeption;
class PositionVideExeption : Exception 
{
    public Grille Grille {get;}
   public Point Position {get;}

    public PositionVideExeption(Point position,Grille grille ) :
    base("Le position " + position.ToString() + "est vide")
    {
        this.Position = position;
        this.Grille = grille;
    }
}