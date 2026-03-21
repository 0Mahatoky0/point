namespace Model;
abstract class ElementJoueur
{
    public Joueur Joueur{get;}

    public ElementJoueur(Joueur joueur)
    {
        Joueur = joueur;
    }
}