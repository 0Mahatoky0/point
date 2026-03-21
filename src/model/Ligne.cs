using System.Diagnostics.CodeAnalysis;
using System.Runtime.ConstrainedExecution;

namespace Model
{
    class Ligne : ElementJoueur
    {
        public Point[] Points {get;}
        
        public Ligne(Point[] points ,Joueur joueur) : base(joueur)
        {
            Points = points;
        }

        public bool OccupePosition(Point position)
        {
            foreach (Point p in Points)
            {
                if(p.MemePosition(position))
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            string val = "";
            foreach(Point p in Points)
            {
                val += p.ToString();
            }
            return val;
        }

        public bool Intersect(Ligne ligne)
        {
            for (int i = 0; i < Points.Length - 1; i++)
            {
                Point p = Points[i];
                Point pPlusUn = Points[i + 1];

                for (int j = 0; j < ligne.Points.Length - 1 ;j++)
                {
                    Point op = ligne.Points[j];
                    Point opPlusUn = ligne.Points[j + 1];

                    if(p.X == op.X && pPlusUn.X == opPlusUn.X && p.Y == op.Y + 1 && pPlusUn.Y == opPlusUn.Y -1)
                    {
                        return true;
                    }
                    if(p.X == op.X && pPlusUn.X == opPlusUn.X && p.Y == op.Y - 1 && pPlusUn.Y == opPlusUn.Y + 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public int NbPoint()
        {
            return this.Points.Length;
        }
    } 
}