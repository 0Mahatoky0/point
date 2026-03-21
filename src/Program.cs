using Model;
using Service;
class MainApp
{
    public static void Main(String[] args)
    {
        Joueur jt1 = new ("JOueur test 1");
        Joueur jt2 = new ("JOueur test 2");
        Grille grille = new(5,3);

        GrilleService grilleService = new(grille);
    
        Point pointA = new(3,0,jt1);
        Point pointB = new(3,1,jt1);
        Point pointC = new(3,2,jt1);
        Point pointE = new(2,1,jt1);
        Point pointD = new(4,3,jt1);
        Point pointF = new(2,3,jt1);
        Point pointG = new(1,4,jt1);

        grilleService.PlacerPoint(pointA);
        grilleService.PlacerPoint(pointC);
        grilleService.PlacerPoint(pointB);
        grilleService.PlacerPoint(pointD);
        grilleService.PlacerPoint(pointE);
        grilleService.PlacerPoint(pointF);
        grilleService.PlacerPoint(pointG);

        Console.WriteLine(grilleService.GetLignesPoint(pointC)[3]);

        // Console.WriteLine(grilleService.Grille.Points[1].Y);
    }
}