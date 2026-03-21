using Model;

namespace Exeption;
class AutoMutilationPointExeption : Exception 
{
    public Point Position {get;}
    public  Joueur Joueur {get;}

    public AutoMutilationPointExeption(Point position,Joueur joueur) :
    base("C est votre Point qui est  Sur la possition : " + position.ToString() + " Mr : " + joueur.Name )
    {
        Position = position;
        Joueur = joueur;
    }
}