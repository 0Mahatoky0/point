using Model;

namespace Exeption;
class LancerRaterExeption : Exception
{
    public Balle Balle {get;}

    public LancerRaterExeption(Balle balle) :
    base("Le position de la balle ne peux pas corespondre a une case  : " + balle)
    {
        Balle = balle;
    }
}