using System;
using System.IO;

class Program
{
    static string caminhoArquivo = "dados/usuarios.csv";

    static void Main()
    {
        Directory.CreateDirectory("dados");

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1) Cadastrar usuário");
            Console.WriteLine("2) Listar usuários");
            Console.WriteLine("3) Buscar usuário pelo nome");
            Console.WriteLine("4) Sair");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CadastrarUsuario();
                    break;
                case "2":
                    ListarUsuarios();
                    break;
                case "3":
                    BuscarUsuario();
                    break;
                case "4":
                    Console.WriteLine("Saindo...");
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }

    static void CadastrarUsuario()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();
        Console.Write("Digite a idade: ");
        string idade = Console.ReadLine();

        using (StreamWriter sw = new StreamWriter(caminhoArquivo, true))
        {
            sw.WriteLine($"{nome};{idade}");
        }

        Console.WriteLine("Usuário cadastrado com sucesso!");
    }

    static void ListarUsuarios()
    {
        if (!File.Exists(caminhoArquivo))
        {
            Console.WriteLine("Nenhum usuário cadastrado ainda.");
            return;
        }

        string[] linhas = File.ReadAllLines(caminhoArquivo);
        foreach (string linha in linhas)
        {
            string[] partes = linha.Split(';');
            Console.WriteLine($"Nome: {partes[0]}, Idade: {partes[1]}");
        }
    }

    static void BuscarUsuario()
    {
        if (!File.Exists(caminhoArquivo))
        {
            Console.WriteLine("Nenhum usuário cadastrado ainda.");
            return;
        }

        Console.Write("Digite o nome para buscar: ");
        string termo = Console.ReadLine();
        bool encontrado = false;

        string[] linhas = File.ReadAllLines(caminhoArquivo);
        foreach (string linha in linhas)
        {
            string[] partes = linha.Split(';');
            if (partes[0].ToLower().Contains(termo.ToLower()))
            {
                Console.WriteLine($"Nome: {partes[0]}, Idade: {partes[1]}");
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Nenhum usuário encontrado com esse nome.");
        }
    }
}
