using Model;
using Exeption;

namespace Service;

class GrilleService
{

    public Grille Grille { get; }

    public GrilleService(Grille grille)
    {
        Grille = grille;
    }

    public void SuprimerPoint(Point position, Joueur actionneur)
    {
        Console.Write("Supresion sur la possition : " + position + " par : " + actionneur.Name + " : ");
        if (PossitionLibre(position))
        {
            throw new PositionVideExeption(position, Grille);
        }

        Ligne[] lignes = LignePosition(position);
        bool positionLigne = lignes.Length != 0;
        if (positionLigne)
        {
            throw new PositionLigneExeption(position, lignes);
        }

        if(PointJoueurSur(position,actionneur))
        {
            throw new AutoMutilationPointExeption(position,actionneur);
        }

        Grille.SuprimerPoint(position);
        Console.WriteLine("OK");
    }

    private bool PointJoueurSur(Point position, Joueur joueur)
    {
        Point? p = Grille.GetPoint(position.X, position.Y);
        if (p != null && p.Joueur == joueur) return true;
        return false;
    }

    private Ligne[] LignePosition(Point position)
    {
        List<Ligne> lignes = [];
        foreach (Ligne l in Grille.Lignes)
        {
            if (l.OccupePosition(position))
            {
                lignes.Add(l);
            }
        }
        return [.. lignes];
    }

    private bool PossitionLibre(Point position)
    {
        return this.Grille.GetPoint(position.X, position.Y) == null;
    }

    public int PlacerPoint(Point point)
    {
        Console.Write("Placement du point " + point);
        //verififer si le point existe deja dans la grille
        Point? pointSurPosition = Grille.PointSurPossition(point);
        bool positionLibre = pointSurPosition == null;

        if (positionLibre)
        {
            Grille.PlacerPoint(point);
            Console.WriteLine(" ok .");
            return TracerLignePoint(point);
        }
        else
        {
            throw new PositionOcupeExeption(point, pointSurPosition!);
        }
    }

    private int TracerLignePoint(Point point)
    {
        Ligne[] lignes = GetLignesPoint(point);
        lignes = FiltreIntersection(lignes);

        foreach (Ligne l in lignes)
        {
            Grille.Lignes.Add(l);
            Console.WriteLine("Ligne cree : " + l + " du joueur : " + l.Joueur.Name);
        }
        return lignes.Length;
    }

    // recuperer uniquement les lignes qui n ons pas d intercetion avec d autre ligne d autre joueur 
    private Ligne[] FiltreIntersection(Ligne[] lignes)
    {
        //si il n y a pas de ligne , aucunne filtrage n est requise
        if (Grille.Lignes.Count == 0)
        {
            return lignes;
        }

        List<Ligne> ligneFiltrer = [.. lignes];
        foreach (Ligne l in lignes)
        {
            foreach (Ligne grilleLigne in Grille.Lignes)
            {
                if (l.Joueur != grilleLigne.Joueur && l.Intersect(grilleLigne))
                {
                    ligneFiltrer.Remove(l);
                }
            }
        }
        return [.. ligneFiltrer];
    }

    private Ligne[] GetLignesPoint(Point point)
    {
        List<Ligne> lignes = [];

        Ligne transversal = GetDiagonalTransversal(point);
        Ligne natural = GetDiagonalNaturel(point);
        Ligne vertical = GetLigneVeritcal(point);
        Ligne horizontal = GetLigneOrizontal(point);

        if (transversal.NbPoint() >= Grille.NbPointLigne) lignes.Add(transversal);
        if (natural.NbPoint() >= Grille.NbPointLigne) lignes.Add(natural);
        if (vertical.NbPoint() >= Grille.NbPointLigne) lignes.Add(vertical);
        if (horizontal.NbPoint() >= Grille.NbPointLigne) lignes.Add(horizontal);

        return [.. lignes];
    }

    private Ligne GetDiagonalTransversal(Point point)
    {
        LinkedList<Point> line = [];
        line.AddFirst(point);

        int x = point.X - 1;
        int y = point.Y + 1;
        for (; x >= 0 && y < Grille.Taille; x--, y++)
        {
            Point? p = Grille.GetPoint(x, y);
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddFirst(p);
            }
        }

        x = point.X + 1;
        y = point.Y - 1;
        for (; x < Grille.Taille && y >= 0; x++, y--)
        {
            Point? p = Grille.GetPoint(x, y);
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddLast(p);
            }
        }

        return new Ligne([.. line], point.Joueur);
    }

    private Ligne GetDiagonalNaturel(Point point)
    {
        LinkedList<Point> line = [];
        line.AddFirst(point);

        int x = point.X - 1;
        int y = point.Y - 1;
        for (; x >= 0 && y >= 0; x--, y--)
        {
            Point? p = Grille.GetPoint(x, y);
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddFirst(p);
            }
        }

        x = point.X + 1;
        y = point.Y + 1;
        for (; x < Grille.Taille && y < Grille.Taille; x++, y++)
        {
            Point? p = Grille.GetPoint(x, y);
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddLast(p);
            }
        }

        return new Ligne([.. line], point.Joueur);
    }
    private Ligne GetLigneVeritcal(Point point)
    {
        LinkedList<Point> line = [];
        int x = point.X;
        line.AddFirst(point);

        for (int y = point.Y - 1; y >= 0; y--)
        {
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            Point? p = Grille.GetPoint(x, y);
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddFirst(p);
            }
        }

        for (int y = point.Y + 1; y < Grille.Taille; y++)
        {
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            Point? p = Grille.GetPoint(x, y);
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddLast(p);
            }
        }
        return new Ligne([.. line], point.Joueur);
    }
    private Ligne GetLigneOrizontal(Point point)
    {
        LinkedList<Point> line = [];
        int y = point.Y;
        line.AddFirst(point);

        for (int x = point.X - 1; x >= 0; x--)
        {
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            Point? p = Grille.GetPoint(x, y);
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddFirst(p);
            }
        }

        for (int x = point.X + 1; x < Grille.Taille; x++)
        {
            //si il n y a pas de point ou le point n a partient pas au meme joueur => s arrete
            Point? p = Grille.GetPoint(x, y);
            if (p == null || p?.Joueur != point.Joueur)
            {
                break;
            }
            else
            {
                line.AddLast(p);
            }
        }
        return new Ligne([.. line], point.Joueur);
    }

}