namespace Model;
class Cannon : ElementJoueur
{
    public Point Position;
    public Grille GrilleCible;
    public Cannon(Joueur joueur,Point position,Grille grilleCible) : base(joueur)
    {
        Position = position;
        GrilleCible = grilleCible;
    }
}