using System;
using System.Collections.Generic;
using System.Linq;

// Classes de Domínio seguindo o Diagrama UML

public class Emprestimo
{
    // Atributos privados acessados via Propriedades
    public DateTime DtEmprestimo { get; private set; }
    // A propriedade DtDevolucao foi corrigida, removendo o 'public' duplicado.
    public DateTime DtDevolucao { get; set; } 

    // Construtor
    public Emprestimo()
    {
        DtEmprestimo = DateTime.Now;
    }

    // Método auxiliar para verificar se o empréstimo está 'aberto' (não devolvido)
    public bool EstaEmAberto()
    {
        // Se o ano da devolução for o valor padrão (1), o exemplar ainda está emprestado.
        return DtDevolucao.Year < 2; 
    }

    public override string ToString()
    {
        string status = EstaEmAberto() ? "Em Aberto" : $"Devolvido em {DtDevolucao:dd/MM/yyyy}";
        return $"Empréstimo: {DtEmprestimo:dd/MM/yyyy} - Status: {status}";
    }
}

public class Exemplar
{
    public int Tombo { get; private set; }
    public List<Emprestimo> Emprestimos { get; private set; }

    public Exemplar(int tombo)
    {
        Tombo = tombo;
        Emprestimos = new List<Emprestimo>();
    }

    // + emprestar(): bool
    public bool Emprestar()
    {
        if (Disponivel())
        {
            // Cria um novo empréstimo
            Emprestimos.Add(new Emprestimo());
            return true;
        }
        return false;
    }

    // + devolver(): bool
    public bool Devolver()
    {
        // Pega o ÚLTIMO empréstimo que esteja 'Em Aberto'
        Emprestimo emprestimoAberto = Emprestimos.LastOrDefault(e => e.EstaEmAberto());

        if (emprestimoAberto != null)
        {
            // Registra a data de devolução como 'agora'
            emprestimoAberto.DtDevolucao = DateTime.Now;
            return true;
        }
        return false;
    }

    // + disponivel(): bool
    public bool Disponivel()
    {
        // Está disponível se não houver empréstimos, OU se o último empréstimo não estiver em aberto.
        return !Emprestimos.Any() || !Emprestimos.Last().EstaEmAberto();
    }

    // + qtdeEmprestimos(): int
    public int QtdeEmprestimos()
    {
        return Emprestimos.Count;
    }
}

public class Livro
{
    // Atributos conforme o diagrama
    public int Isbn { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public string Editora { get; private set; }
    public List<Exemplar> Exemplares { get; private set; }

    // Construtor
    public Livro(int isbn, string titulo, string autor, string editora)
    {
        Isbn = isbn;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        Exemplares = new List<Exemplar>();
    }

    // + adicionarExemplar(Exemplar exemplar): void
    public void AdicionarExemplar(Exemplar exemplar)
    {
        Exemplares.Add(exemplar);
    }

    // + qtdeExemplares(): int
    public int QtdeExemplares()
    {
        return Exemplares.Count;
    }

    // + qtdeDisponiveis(): int
    public int QtdeDisponiveis()
    {
        // Usa LINQ Count para contar quantos exemplares estão disponíveis
        return Exemplares.Count(e => e.Disponivel());
    }

    // + qtdeEmprestimos(): int
    public int QtdeEmprestimos()
    {
        // Usa LINQ Sum para somar a quantidade de empréstimos de todos os exemplares
        return Exemplares.Sum(e => e.QtdeEmprestimos());
    }

    // + percDisponibilidade(): double
    public double PercDisponibilidade()
    {
        int total = QtdeExemplares();
        int disponiveis = QtdeDisponiveis();

        if (total == 0)
        {
            return 0.0;
        }

        // Garante que a divisão seja de ponto flutuante (double)
        return ((double)disponiveis / total) * 100.0;
    }
    
    // Método para exibir a pesquisa SINTÉTICA
    public void DadosSinteticos()
    {
        Console.WriteLine($"\n--- Dados Sintéticos do Livro: {Titulo} ---");
        Console.WriteLine($"ISBN: {Isbn} | Autor: {Autor} | Editora: {Editora}");
        Console.WriteLine($"Total de Exemplares: {QtdeExemplares()}");
        Console.WriteLine($"Exemplares Disponíveis: {QtdeDisponiveis()}");
        Console.WriteLine($"Total de Empréstimos: {QtdeEmprestimos()}");
        Console.WriteLine($"Percentual de Disponibilidade: {PercDisponibilidade():F2}%");
    }

    // Método para exibir a pesquisa ANALÍTICA
    public void DadosAnaliticos()
    {
        DadosSinteticos(); // Começa com os dados sintéticos
        
        Console.WriteLine("\n--- Detalhes dos Exemplares ---");
        if (Exemplares.Count == 0)
        {
            Console.WriteLine("Nenhum exemplar cadastrado.");
            return;
        }

        foreach (var exemplar in Exemplares)
        {
            string status = exemplar.Disponivel() ? "DISPONÍVEL" : "EMPRESTADO";
            Console.WriteLine($"  [Tombo: {exemplar.Tombo} | Status: {status} | Qtde Empréstimos: {exemplar.QtdeEmprestimos()}]");
            
            if (exemplar.QtdeEmprestimos() > 0)
            {
                Console.WriteLine("    Histórico de Empréstimos:");
                foreach (var emprestimo in exemplar.Emprestimos)
                {
                    Console.WriteLine($"      -> {emprestimo}");
                }
            }
        }
    }
}

public class Livros
{
    // Atributo: a lista de livros que forma o acervo
    private List<Livro> acervo;

    public Livros()
    {
        acervo = new List<Livro>();
    }

    // + adicionar(Livro livro): void
    public void Adicionar(Livro livro)
    {
        acervo.Add(livro);
    }

    // + pesquisar(Livro livro): Livro (pesquisa por ISBN)
    public Livro Pesquisar(int isbn)
    {
        return acervo.FirstOrDefault(l => l.Isbn == isbn);
    }
    
    // Método auxiliar para facilitar a operação de empréstimo/devolução pelo tombo
    public Exemplar PesquisarExemplar(int tombo)
    {
        // Itera sobre todos os livros e procura o exemplar em suas listas
        foreach(var livro in acervo)
        {
            var exemplar = livro.Exemplares.FirstOrDefault(e => e.Tombo == tombo);
            if(exemplar != null)
            {
                return exemplar;
            }
        }
        return null;
    }
}

// Classe Principal da Aplicação Console

public class Program
{
    private static Livros _acervoGeral = new Livros();

    public static void Main(string[] args)
    {
        // Inicializa com alguns dados para facilitar os testes
        InicializarDadosTeste();
        
        int opcao;
        do
        {
            ExibirMenu();
            if (int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.Clear();
                switch (opcao)
                {
                    case 1: AdicionarLivro(); break;
                    case 2: PesquisarLivro(false); break; 
                    case 3: PesquisarLivro(true); break;  
                    case 4: AdicionarExemplar(); break;
                    case 5: RegistrarEmprestimo(); break;
                    case 6: RegistrarDevolucao(); break;
                    case 0: Console.WriteLine("Obrigado por usar o sistema! Voltando aos estudos de Engenharia de Software II..."); break;
                    default: Console.WriteLine("Opção inválida. Tente novamente."); break;
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Digite um número.");
            }
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
            Console.Clear();
        } while (opcao != 0);
    }

    private static void ExibirMenu()
    {
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine(" SISTEMA DE GERENCIAMENTO DE ACERVO (ADS 4º SEM) ");
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("0. Sair");
        Console.WriteLine("1. Adicionar livro");
        Console.WriteLine("2. Pesquisar livro (sintético)");
        Console.WriteLine("3. Pesquisar livro (analítico)");
        Console.WriteLine("4. Adicionar exemplar");
        Console.WriteLine("5. Registrar empréstimo (por tombo)");
        Console.WriteLine("6. Registrar devolução (por tombo)");
        Console.WriteLine("-------------------------------------------------");
        Console.Write("Escolha uma opção: ");
    }

    private static void AdicionarLivro()
    {
        Console.WriteLine("--- Adicionar Novo Livro ---");
        Console.Write("ISBN (apenas números): ");
        if (!int.TryParse(Console.ReadLine(), out int isbn))
        {
            Console.WriteLine("ISBN inválido. Operação cancelada."); return;
        }

        if (_acervoGeral.Pesquisar(isbn) != null)
        {
            Console.WriteLine($"Livro com ISBN {isbn} já cadastrado."); return;
        }

        Console.Write("Título: ");
        string titulo = Console.ReadLine();
        Console.Write("Autor: ");
        string autor = Console.ReadLine();
        Console.Write("Editora: ");
        string editora = Console.ReadLine();

        Livro novoLivro = new Livro(isbn, titulo, autor, editora);
        _acervoGeral.Adicionar(novoLivro);
        Console.WriteLine($"\nLivro '{titulo}' adicionado com sucesso ao acervo!");
    }

    private static void PesquisarLivro(bool analitico)
    {
        Console.WriteLine(analitico ? "--- Pesquisar Livro (Analítico) ---" : "--- Pesquisar Livro (Sintético) ---");
        Console.Write("Digite o ISBN do livro para pesquisa: ");
        if (!int.TryParse(Console.ReadLine(), out int isbn))
        {
            Console.WriteLine("ISBN inválido."); return;
        }

        Livro livro = _acervoGeral.Pesquisar(isbn);
        if (livro != null)
        {
            if (analitico)
            {
                livro.DadosAnaliticos();
            }
            else
            {
                livro.DadosSinteticos();
            }
        }
        else
        {
            Console.WriteLine($"Livro com ISBN {isbn} não encontrado no acervo.");
        }
    }

    private static void AdicionarExemplar()
    {
        Console.WriteLine("--- Adicionar Novo Exemplar ---");
        Console.Write("Digite o ISBN do livro: ");
        if (!int.TryParse(Console.ReadLine(), out int isbn))
        {
            Console.WriteLine("ISBN inválido. Operação cancelada."); return;
        }

        Livro livro = _acervoGeral.Pesquisar(isbn);
        if (livro == null)
        {
            Console.WriteLine($"Livro com ISBN {isbn} não encontrado."); return;
        }

        Console.Write("Tombo do exemplar (número único): ");
        if (!int.TryParse(Console.ReadLine(), out int tombo))
        {
            Console.WriteLine("Tombo inválido. Operação cancelada."); return;
        }
        
        // Verifica se o tombo já existe no acervo.
        if (_acervoGeral.PesquisarExemplar(tombo) != null)
        {
            Console.WriteLine($"Tombo {tombo} já está em uso em outro exemplar. Operação cancelada."); return;
        }

        Exemplar novoExemplar = new Exemplar(tombo);
        livro.AdicionarExemplar(novoExemplar);
        Console.WriteLine($"\nExemplar (Tombo: {tombo}) adicionado ao livro '{livro.Titulo}' com sucesso!");
    }
    
    private static void RegistrarEmprestimo()
    {
        Console.WriteLine("--- Registrar Empréstimo ---");
        Console.Write("Digite o Tombo do exemplar a ser emprestado: ");
        if (!int.TryParse(Console.ReadLine(), out int tombo))
        {
            Console.WriteLine("Tombo inválido."); return;
        }

        Exemplar exemplar = _acervoGeral.PesquisarExemplar(tombo);
        if (exemplar == null)
        {
            Console.WriteLine($"Exemplar com Tombo {tombo} não encontrado.");
            return;
        }

        if (exemplar.Emprestar())
        {
            Console.WriteLine($"\nEmpréstimo do exemplar (Tombo: {tombo}) registrado com sucesso!");
        }
        else
        {
            Console.WriteLine($"\nFalha: O exemplar (Tombo: {tombo}) JÁ ESTÁ EMPRESTADO e não pode ser emprestado novamente.");
        }
    }

    private static void RegistrarDevolucao()
    {
        Console.WriteLine("--- Registrar Devolução ---");
        Console.Write("Digite o Tombo do exemplar a ser devolvido: ");
        if (!int.TryParse(Console.ReadLine(), out int tombo))
        {
            Console.WriteLine("Tombo inválido."); return;
        }

        Exemplar exemplar = _acervoGeral.PesquisarExemplar(tombo);
        if (exemplar == null)
        {
            Console.WriteLine($"Exemplar com Tombo {tombo} não encontrado.");
            return;
        }

        if (exemplar.Devolver())
        {
            Console.WriteLine($"\nDevolução do exemplar (Tombo: {tombo}) registrada com sucesso!");
        }
        else
        {
            Console.WriteLine($"\nFalha: O exemplar (Tombo: {tombo}) JÁ ESTÁ DISPONÍVEL ou não possui empréstimo em aberto.");
        }
    }
    
    private static void InicializarDadosTeste()
    {
        // Livro 1: POO em Java
        Livro livro1 = new Livro(12345, "Programação Orientada a Objetos com Java", "Alex ADS", "IFSP Edições");
        livro1.AdicionarExemplar(new Exemplar(101)); 
        livro1.AdicionarExemplar(new Exemplar(102));
        livro1.Exemplares[1].Emprestar(); // Tombo 102: Emprestado
        livro1.AdicionarExemplar(new Exemplar(103));
        livro1.Exemplares[2].Emprestar(); 
        livro1.Exemplares[2].Devolver(); // Tombo 103: Devolveu e está Disponível
        
        // Livro 2: Banco de Dados II
        Livro livro2 = new Livro(67890, "Modelagem e NoSQL Avançado", "Profa. Maria", "DB Press");
        livro2.AdicionarExemplar(new Exemplar(201));
        livro2.Exemplares[0].Emprestar(); // Tombo 201: Emprestado
        livro2.AdicionarExemplar(new Exemplar(202)); // Tombo 202: Disponível

        _acervoGeral.Adicionar(livro1);
        _acervoGeral.Adicionar(livro2);
        
        Console.WriteLine("Dados de teste carregados: 2 Livros e 5 Exemplares. (Pressione ENTER)");
    }
}