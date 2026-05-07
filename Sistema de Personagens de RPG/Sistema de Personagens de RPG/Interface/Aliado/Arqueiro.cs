class Arqueiro : Personagem, IAtaque
{
    public Arqueiro(string nome, int vida, int nivel) : base(nome, nivel)
    {
    }

    public void Atacar()
    {
        if(Vida <= 0)
        {
            return;
        }

        Console.WriteLine($"{Nome} atirou!");
    }

    public override void ExibirStatus()
    {
        base.ExibirStatus();

        Console.WriteLine($"Classe: Arqueiro");
    }
}
