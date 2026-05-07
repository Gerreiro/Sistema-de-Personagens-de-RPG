abstract class Personagem
{
    public string Nome { get; set; }
    public int Vida { get; set; }
    public int Nivel { get; set; }

    public Personagem(string nome, int nivel)
    {
        Nome = nome;
        Vida = 100;
        Nivel = nivel;
    }

    public virtual void ExibirStatus()
    {
        Console.WriteLine(Nome, Vida, Nivel);
    }
}
