namespace Model
{
    class Joueur
    {
       public string Name {get;set;}
       public int Score;

        public Joueur(string name)
        {
            Name = name;
            Score = 0;
        }
    }
}