using Model;
namespace Exeption;
class PositionOcupeExeption : Exception
{
    public Point PointPlaccer {get;}
    public Point PointSurPossition {get;}

    public PositionOcupeExeption(Point pointPlacer,Point pointSurPossition) : 
    base("Exeption message : Le possition (" + pointPlacer.X + "," + pointPlacer.Y + ") est deja occuper par le point du joueur : " + pointSurPossition.Joueur.Name )
    {
        PointPlaccer = pointPlacer;
        PointSurPossition = pointSurPossition;
    }
}