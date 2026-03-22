using System.Diagnostics.Tracing;
using System.Dynamic;
using Exeption;
using Model;

namespace Service;
class CannonService
{
    public Cannon CannonCourante{get;set;}
    private readonly GrilleService _grilleSerivce;
    public Cannon[] ListCannon {get;}
    public CannonService(Cannon[] listCannon,GrilleService grilleService)
    {
        ListCannon = listCannon;
        CannonCourante = ListCannon[0];
        _grilleSerivce = grilleService;
    }

    public void ChangerCannon(Joueur joueur)
    {
        Cannon cannonJoueur = CannonJoueur(joueur);
        CannonCourante = cannonJoueur;
    }

    public Cannon CannonJoueur(Joueur joueur)
    {
        foreach(Cannon cannon in ListCannon)
        {
            if(cannon.Joueur == joueur)
            {
                return cannon;
            }
        }
        throw new CannonJoueurIntrovableExeption(joueur,this);
    }

    public Balle LancerBalle(int puissance,Joueur lanceur)
    {
        Balle balle = PositionApresLancer(puissance,lanceur);

        //verifier si ca corespond a une case
        if(!BalleCadrer(balle))
        {
            throw new BalleNonCadrerExeption(balle,CannonCourante.GrilleCible);   
        }

        if(!CorespondCase(balle))
        {
            throw new LancerRaterExeption(balle);
        }

        Point pointImpact = new ((int)balle.X,(int)balle.Y);

        _grilleSerivce.SuprimerPoint(pointImpact,lanceur);

        return balle;
    }

    private bool CorespondCase(Balle balle)
    {
        if(EstEntier(balle.X) && EstEntier(balle.Y))
        {
            return true;
        }
        return false;
    }

    private bool BalleCadrer(Balle balle)
    {
        int tailleGrille = CannonCourante.GrilleCible.Taille;
        if(balle.X > tailleGrille || balle.X < 0
            || balle.Y > tailleGrille || balle.Y < 0)
        {
            return false;
        }
        return true;
    }

    private Balle PositionApresLancer(int puissance,Joueur lanceur)
    {
        double x = CannonCourante.Position.X;
        double y = CannonCourante.Position.Y;
        Balle balle = new (x,y,lanceur);

        //calculer quelle est la distance en fonction du puissance
        double ratio = CannonCourante.GrilleCible.Taille / 8.0;
        double distanceParcouru = (puissance - 1 ) * ratio;
        
        balle.X += distanceParcouru;

        return balle;
    }  

    private bool EstEntier(double val)
    {
        int valInt = (int) val;
        return (val - valInt) == 0; 
    }
}