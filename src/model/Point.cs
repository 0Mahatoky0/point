namespace Model
{
    class Point : ElementJoueur
    {
        public int X {get;set;}
        public int Y {get;set;}
    

        public Point(int x , int y,Joueur proprietaire)  : base(proprietaire)
        {
            this.X = x;
            this.Y = y;
        }

        public bool EstSurPosition(Point point)
        {
            return point.X == X && point.Y == Y ;
        }

        public override string ToString()
        {
            return "( " + this.X + "," +  this.Y + " )";
        }
    }
}