class Mago: Personagem, IAtaque, ICurar
{
    public int Mana {  get; set; }

    public Mago(int mana, string nome,int nivel) : base (nome, nivel)
    {
        Mana = mana;
    }

    public void Atacar()
    {
        if(Mana <= 0 || Vida <= 0)
        {
            return;
        }

        Mana--;

        Console.WriteLine($"{Nome} atacou com magia!");
        Console.WriteLine($"Mana restante: {Mana}");
    }

    public void Curar()
    {
        if(Vida <= 0 || Mana <= 0)
        {
            return;
        }
        if(Vida < 100)
        {
            Console.WriteLine("Mago curou");
            Console.WriteLine($"Vida : {Vida}");
            Mana--;
        }
    }

    public override void ExibirStatus()
    {
        base.ExibirStatus();

        Console.WriteLine($"Classe: Mago");
        Console.WriteLine($"Estamina: {Mana}");
    }
}
