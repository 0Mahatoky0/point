using Model;
using Service;
class MainApp
{
    public static void Main(String[] args)
    {
        Joueur jt1 = new ("J1");
        Joueur jt2 = new ("J2");
        Grille grille = new(20,3);

        GrilleService grilleService = new(grille);

        //system de cannon
        Cannon cannon = new (jt1,new Point(0,0),grille);
        CannonService cannonService = new ([cannon],grilleService);

        //Systeme de joueur
        JoueurService joueurService = new ([jt1,jt2]);

        Point pointA = new(2,4,jt1);
        Point pointB = new(3,3,jt1);
        Point pointC = new(4,2,jt1);

        Point pointD = new(1,2,jt2);
        Point pointE = new(2,3,jt2);
        Point pointF = new(3,4,jt2);
        Point pointG = new(2,2,jt2);
        Point pointH = new(2,1,jt2);
        Point pointI = new(0,0,jt2);
        Point pointJ = new(3,2,jt2);

        // Ligne ligneA = new([pointA,pointB,pointC],jt1);
        // grille.Lignes.Add(ligneA);
        // Ligne ligneB = new([pointE,pointD],jt2);
        // Ligne ligneC = new([pointH,pointI],jt2);

        grilleService.PlacerPoint(pointA);
        grilleService.PlacerPoint(pointB);
        grilleService.PlacerPoint(pointC);
        grilleService.PlacerPoint(pointD);

        // grilleService.PlacerPoint(pointE);
        // grilleService.PlacerPoint(pointF);
        // grilleService.PlacerPoint(pointG);
        // grilleService.PlacerPoint(pointH);
         grilleService.PlacerPoint(pointI);
        Console.WriteLine(grilleService.PlacerPoint(pointJ));
        //grilleService.SuprimerPoint(new Point(1,2),jt1);
        Console.WriteLine(grille.GetPoint(1,2));

        cannonService.CannonCourante.Bas();
        cannonService.CannonCourante.Bas();
        //Console.WriteLine(cannonService.LancerBalle(1,jt1));


        Console.WriteLine(grille.GetPoint(0,0));
        joueurService.JourSuivant();
        joueurService.JourSuivant();
        joueurService.JourSuivant();
        Console.WriteLine(joueurService.JoueurCourant + " tour n : " + joueurService.NumeroTour);

        //Console.WriteLine(grilleService.GetLignesPoint(pointJ)[0]);
        

        //Console.WriteLine(grille.Lignes[0]);
        
        // Console.WriteLine(grille.Lignes[0]);

        // Console.WriteLine(grilleService.PlacerPoint(pointD));
        // Console.WriteLine(grilleService.PlacerPoint(pointE));

        // //h I
        // grilleService.PlacerPoint(pointH);
        // grilleService.PlacerPoint(pointI);

        // // J K
        // grilleService.PlacerPoint(pointJ);
        // grilleService.PlacerPoint(pointK);

        
        // Console.WriteLine(grille.Lignes[2]);
    }
}