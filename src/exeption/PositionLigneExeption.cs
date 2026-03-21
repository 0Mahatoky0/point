using Model;

namespace Exeption;
class PositionLigneExeption : Exception 
{
    public Ligne[] Lignes {get;}
   public Point Position {get;}

    public PositionLigneExeption(Point position,Ligne[] lignes) :
    base("Le position " + position.ToString() + "est occuper par un ou plusieur ligne dons la premire est : " + lignes[0]?.ToString())
    {
        this.Position = position;
        this.Lignes = lignes;
    }
}