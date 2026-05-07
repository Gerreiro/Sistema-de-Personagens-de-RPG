class Guerreiro: Personagem, IAtaque
{
    public int Estamina { get; set; }
    public Guerreiro(string nome, int vida, int nivel, int estamina) : base (nome, nivel)
    {
        Estamina = estamina;
    }

    public void Atacar()
    {
        if(Estamina <= 0 || Vida <= 0)
        {
            return;
        }

        Estamina--;


        Console.WriteLine($"{Nome} atacou com espada!");
        Console.WriteLine($"Estamina restante: {Estamina}");
    }

    public override void ExibirStatus()
    {
        base.ExibirStatus();

        Console.WriteLine($"Classe: Guerreiro");
        Console.WriteLine($"Estamina: {Estamina}");
    }
}
