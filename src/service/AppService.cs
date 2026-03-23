using System.Text;
using Model;

namespace Service;
class AppService
{
    public Joueur[] Joueurs {get;}
    public GrilleService GrilleService {get;}
    private CannonService CannonService {get;}
    private JoueurService JoueurService {get;}

    public void PlacerPoint(Point point)
    {
        Point pointJoueur = new (point.X,point.Y,JoueurService.JoueurCourant);
        GrilleService.PlacerPoint(pointJoueur);
        SwichJoueur();
    }
    public void LancerBalle(int puissance)
    {
        CannonService.LancerBalle(puissance,JoueurService.JoueurCourant);
        SwichJoueur();
    }

    public void CannonCouranteVersHaut()
    {
       CannonService.CannonCourante.Haut();
    }

    public void CannonCouranteVersBas()
    {
       CannonService.CannonCourante.Bas();
    }

    private void SwichJoueur()
    {
        JoueurService.JourSuivant();
        CannonService.ChangerCannon(JoueurService.JoueurCourant);
    }

    public Joueur GetJoueurCourante()
    {
        return JoueurService.JoueurCourant;
    }

    public Cannon GetCannonCourante()
    {
        Cannon cc = CannonService.CannonCourante;
        return cc;
    }

    public AppService(int tailleGrille,int nbPointLignes,Joueur[] joueurs)
    {
        Joueurs = joueurs;
        GrilleService = InitGrilleService(tailleGrille,nbPointLignes);
        CannonService = InitCanonService(joueurs,GrilleService);
        JoueurService = InitJoueurService(joueurs);
    }

    //placement de point 


    private static GrilleService InitGrilleService(int taille,int nbPointLigne)
    {
        Grille grille = new (taille,nbPointLigne);
        GrilleService newGrilleService = new(grille);
        return newGrilleService;
    }

    private static CannonService InitCanonService(Joueur[] joueurs,GrilleService grilleService)
    {
        List<Cannon> cannons = [];
        //creation du cannon de chaque joueur
        foreach(Joueur j in joueurs)
        {
            cannons.Add(new Cannon(j,new Point(0,0),grilleService.Grille));
        }
        CannonService cannonService = new ([.. cannons],grilleService);
        return cannonService;
    }

    private static JoueurService InitJoueurService(Joueur[] joueurs)
    {
        JoueurService joueurService = new ([.. joueurs]);
        return joueurService;
    }

} 