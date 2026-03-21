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
    
        Point pointA = new(2,4,jt1);
        Point pointB = new(3,3,jt1);
        Point pointC = new(4,2,jt1);

        Point pointE = new(2,3,jt2);
        Point pointD = new(3,4,jt2);

        Point pointG = new(1,4,jt1);

        Ligne ligneJ1 = new([pointA,pointB,pointC],jt1);
        Ligne ligneJ2 = new([pointE,pointD],jt2);

        grilleService.PlacerPoint(pointA);
        grilleService.PlacerPoint(pointC);
        grilleService.PlacerPoint(pointB);
        grilleService.PlacerPoint(pointD);
        grilleService.PlacerPoint(pointE);

        Console.WriteLine(ligneJ1.Intersect(ligneJ2));

        // Console.WriteLine(grilleService.Grille.Points[1].Y);
    }
}