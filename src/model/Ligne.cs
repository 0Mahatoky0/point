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

        public override string ToString()
        {
            string val = "";
            foreach(Point p in Points)
            {
                val += p.ToString();
            }
            return val;
        }

        public int NbPoint()
        {
            return this.Points.Length;
        }
    } 
}