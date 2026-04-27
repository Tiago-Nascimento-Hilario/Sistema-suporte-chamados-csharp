// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.IO;

List<String> listaDeChamados = new List<String>();
string pastaDocumentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

string caminhoArquivo = Path.Combine( pastaDocumentos, "chamados.csv");

void ExibirLogo() 
{
    Console.WriteLine("\r\n█▀ █░█ █▀█ █▀█ █▀█ ▀█▀ █▀▀\r\n▄█ █▄█ █▀▀ █▄█ █▀▄ ░█░ ██▄");

}
void ExibirMenu()
{
    ExibirLogo();
    Console.WriteLine("\r\n1 - Cadastrar\r\n2 - Listar\r\n3 - Excluir\r\n4 - Sair");
    Console.Write("\r\nDigite a opção desejada: ");
    
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

    switch(opcaoEscolhidaNumerica)
    {
        case 1: Cadastrar();
            break;
        case 2: Listar();
            break;
        case 3: Excluir();
            break;
        case 4: Sair();
            break;
        default: Console.WriteLine("Opção inválida");
            break;
    }

}
void Cadastrar()
{
    Console.Clear();
    ExibirLogo();
    DateTime data = DateTime.Now;
    Console.Write("\nInforme os dados do chamado Ex(REQ-00000 ou INC-00000): ");
    string chamado = Console.ReadLine()!;

    if (chamado.Length < 9 || chamado.Length > 9)
    {
        Console.WriteLine("\nFormato do chamado inválido. O formato deve ser REQ-00000 ou INC-00000");
        Console.WriteLine("Pressione uma tecla para retornar ao menu.");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();

    } 
        string dadosDoChamado = $"{chamado.ToUpper()} {data}{Environment.NewLine}";
    
    try
    {
        File.AppendAllText(caminhoArquivo, dadosDoChamado);
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Erro ao salvar no arquivo: {ex.Message}");
    }

    //listaDeChamados.Add($"{dadosDoChamado}");
    
    Console.WriteLine("\nChamado reistrado com sucesso!\nPressione uma tecla para retorna ao menu.");
    Console.ReadKey();
    Console.Clear();
    ExibirMenu();
}


void Excluir()
{
    Console.Clear();
    ExibirLogo();

    Console.Write("\nInforme o chamado (Ex: INC-00000 ou REQ-00000): ");
    string chamadoParaExcluir = Console.ReadLine()!;

    if (!File.Exists(caminhoArquivo))
    {
        Console.WriteLine("Não há chamados cadastrados.");
        Thread.Sleep(3000);
        ExibirMenu();
        return;
    }

    string[] linhas = File.ReadAllLines(caminhoArquivo);

    List<string> novasLinhas = new List<string>();

    foreach (string linha in linhas)
    {
        if (!linha.StartsWith(chamadoParaExcluir + " "))
        {
            novasLinhas.Add(linha);
        }
    }

    if (linhas.Length == novasLinhas.Count)
    {
        Console.WriteLine("\nChamado não encontrado.");
    }
    else
    {
        File.WriteAllLines(caminhoArquivo, novasLinhas);
        Console.WriteLine("\nChamado excluído com sucesso!");
    }

    Console.WriteLine("Pressione uma tecla para retornar ao menu.");
    Console.ReadKey();
    Console.Clear();
    ExibirMenu();
}


void Listar()
{
    Console.Clear();
    ExibirLogo();
    string[] linhas = File.ReadAllLines(caminhoArquivo);

    if (linhas.Length > 1)
    {
        Console.WriteLine($"\n{linhas.Length} chamados Registrados\n");
    }
    else 
    {
        Console.WriteLine($"\n{linhas.Length} chamado Registrado\n");
    }


    if (File.Exists(caminhoArquivo))
    {
        foreach(string linha in linhas) 
        {
            Console.WriteLine(linha);
        }
    }
    else
    {
        Console.WriteLine("Não há chamados cadastrado");
    }

    Console.Write("\nPrecione uma tecla para retorna ao menu");
    Console.ReadKey();
    Console.Clear();
    ExibirMenu();

}
void Sair()
{
    Console.Clear();
    ExibirLogo();
    Console.WriteLine("\nEncerrando a aplicação.");
    Thread.Sleep(2000);
    Environment.Exit(0);

}

ExibirMenu();
Console.ReadKey();