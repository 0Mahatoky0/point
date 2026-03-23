using Model;
using Service;
class MainApp
{
    public static void Main(String[] args)
    {
        int tailleGrille = 20;
        int nbPointLigne = 3;

        Joueur jt1 = new ("J1");
        Joueur jt2 = new ("J2");
        
        AppService appService = new (tailleGrille,nbPointLigne,[jt1,jt2]);


        Point pointA = new(2,4,jt1);
        Point pointB = new(3,3,jt1);
        Point pointC = new(4,2,jt1);

        Point pointD = new(0,0,jt2);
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

         appService.PlacerPoint(pointA);
         appService.PlacerPoint(pointB);
         appService.PlacerPoint(pointC);
         appService.PlacerPoint(pointD);
         appService.LancerBalle(1);

         Console.WriteLine(appService.GrilleService.Grille.GetPoint(0,0).Joueur.Name);

        // grilleService.PlacerPoint(pointE);
        // grilleService.PlacerPoint(pointF);
        // grilleService.PlacerPoint(pointG);
        // grilleService.PlacerPoint(pointH);
        //  grilleService.PlacerPoint(pointI);
        // Console.WriteLine(grilleService.PlacerPoint(pointJ));
        //grilleService.SuprimerPoint(new Point(1,2),jt1);

        //cannonService.CannonCourante.Bas();
        //cannonService.CannonCourante.Bas();
        // Console.WriteLine(cannonService.LancerBalle(3,jt1));
        // joueurService.JourSuivant();
        // joueurService.JourSuivant();
        // joueurService.JourSuivant();
        // Console.WriteLine(joueurService.JoueurCourant + " tour n : " + joueurService.NumeroTour);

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