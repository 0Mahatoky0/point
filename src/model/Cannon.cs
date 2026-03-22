namespace Model;
class Cannon : ElementJoueur
{
    public Point Position {get;}
    public Grille GrilleCible;
    public Cannon(Joueur joueur,Point position,Grille grilleCible) : base(joueur)
    {
        Position = position;
        GrilleCible = grilleCible;
    }

    public void Haut()
    {
        Position.Y -= 1;
    }

    public void Bas()
    {
        Position.Y += 1;
    }

    public void Gauche()
    {
        Position.X -= 1;
    }

    public void Droite()
    {
        Position.X += 1;
    }
}