using System.Numerics;

namespace Model
{
    class Balle : ElementJoueur
    {
        public double X {get;set;}
        public double Y {get;set;}
    

        public Balle(double x , double y,Joueur proprietaire)  : base(proprietaire)
        {
            this.X = x;
            this.Y = y;
        }

         public Balle(double x , double y)  : base(new Joueur("System position"))
        {
            this.X = x;
            this.Y = y;
        }

        public bool EstSurPosition(Point point)
        {
            return point.X == X && point.Y == Y ;
        }

        public bool MemePosition(Point point)
        {
            return X == point.X && Y == point.Y; 
        }

        public override string ToString()
        {
            return "balle : ( " + this.X + "," +  this.Y + " )";
        }
    }
}