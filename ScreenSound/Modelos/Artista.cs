namespace ScreenSound.Modelos; 

internal class Artista 
{
    private List<Musica> musicas = new List<Musica>();

    // Construtor para criar um artista com nome e bio, e uma foto de perfil padrão
    // Em 'FotoPerfil' é possível colocar uma URL de uma imagem para personalizar a foto do artista
    public Artista(string nome, string bio)
    {
        Nome = nome;
        Bio = bio;
        FotoPerfil = "https://cdn.pixabay.com/photo/2016/08/08/09/17/avatar-1577909_1280.png";
    }

    public string Nome { get; set; }
    public string FotoPerfil { get; set; }
    public string Bio { get; set; }
    public int Id { get; set; }

    public void AdicionarMusica(Musica musica)
    {
        musicas.Add(musica);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia do artista {Nome}");
        foreach (var musica in musicas)
        {
            Console.WriteLine($"Música: {musica.Nome}");
        }
    }

    // Sobrescreve o método ToString para exibir as informações do artista de forma legível
    public override string ToString()
    {
        return $@"Id: {Id}
            Nome: {Nome}
            Foto de Perfil: {FotoPerfil}
            Bio: {Bio}";
    }
}