using Exeption;

namespace Model
{
    class Grille
    {
        public int Taille {get;}
        private Point?[][] Points{get;}
        public List<Ligne> Lignes{get;}
        public int NbPointLigne {get;}

        public Grille(int taille,int nbPointLigne)
        {
            NbPointLigne = nbPointLigne;
            Taille = taille;

            //ajocation du tab de point 
            Points = new Point[Taille][];
            for (int i = 0; i < Points.Length; i++)
            {
                Points[i] = new Point[Taille];
            }

            Lignes = [];
        }


        public Point? PointSurPossition(Point point)
        {
            VerfiferPointHorsGrille(point);
            return GetPoint(point.X,point.Y);
        }

        private void VerfiferPointHorsGrille(Point point)
        {
            //verifier si le point est hors du grille 
            if(point.X <  0 || point.Y < 0 || point.X >= Taille || point.Y >= Taille)
            {
                throw new PointHorsGrilleExeption(this,point);
            }
        }

        public Point? GetPoint(int x,int y)
        {
            VerfiferPointHorsGrille(new Point(x,y,new Joueur("System")));
            return Points[x][y];
        }

        public void SuprimerPoint(Point position)
        {
            VerfiferPointHorsGrille(position);
            Point? p = GetPoint(position.X, position.Y) ?? throw new PositionVideExeption(position, this);
            Points[position.X][position.Y] = null;
        }

        public void PlacerPoint(Point point)
        {
            VerfiferPointHorsGrille(point);
            Points[point.X][point.Y] = point;
        }
    }
}