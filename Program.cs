using Atividade_O_O;

internal class Program
{
    private static void Main()
    {
        Livro livro1 = new Livro();
        livro1.Titulo = "O Senhor dos Anéis";
        livro1.Autor = "J.R.R. Tolkien";
        livro1.Editora = "HarperCollins";
        livro1.AnoLancamento = 1954;

        Livro livro2 = new Livro();
        livro2.Titulo = "O menino do pijama listrado";
        livro2.Autor = "John Boyne";
        livro2.Editora = "David Fickling Books";
        livro2.AnoLancamento = 2006;

        Livro livro3 = new Livro();
        livro3.Titulo = "Dom Casmurro";
        livro3.Autor = "Machado de Assis";
        livro3.Editora = "Garnier";
        livro3.AnoLancamento = 1899;

        Console.WriteLine($"Título: {livro1.Titulo}, Autor: {livro1.Autor}, Editora: {livro1.Editora}, Ano de Lançamento: {livro1.AnoLancamento}");
        Console.WriteLine($"Título: {livro2.Titulo}, Autor: {livro2.Autor}, Editora: {livro2.Editora}, Ano de Lançamento: {livro2.AnoLancamento}");
        Console.WriteLine($"Título: {livro3.Titulo}, Autor: {livro3.Autor}, Editora: {livro3.Editora}, Ano de Lançamento: {livro3.AnoLancamento}");
        Console.WriteLine("\n------------------------------ESTUDANTES------------------------------");

        var aluno1 = new Aluno()
        {
            RM = 3386,
            Nome = "João Silva",
            Nascimento = new DateTime(2009, 9, 11),
            Email = "narutosaske14@gmail.com",
        };

        var aluno2 = new Aluno()
        {
            RM = 4000,
            Nome = "Enzo Paraná",
            Nascimento = new DateTime(2008, 12, 21),
            Email = "EnzoGamer123@gmail.com",
        };

        var aluno3 = new Aluno()
        {
            RM = 4034,
            Nome = "Almir São Paulo",
            Nascimento = new DateTime(2009, 1, 9),
            Email = "AlmirMatadorDePorco@gmail.com",
        };

        Console.WriteLine($"RM: {aluno1.RM}, Nome: {aluno1.Nome}, Nascimento: {aluno1.Nascimento:dd/MM/yyyy}, Email: {aluno1.Email}");
        Console.WriteLine($"RM: {aluno2.RM}, Nome: {aluno2.Nome}, Nascimento: {aluno2.Nascimento:dd/MM/yyyy}, Email: {aluno2.Email}");
        Console.WriteLine($"RM: {aluno3.RM}, Nome: {aluno3.Nome}, Nascimento: {aluno3.Nascimento:dd/MM/yyyy}, Email: {aluno3.Email}");
        Console.WriteLine("\n------------------------------PRODUTOS------------------------------");

        var produto1 = new Produto()
        {
            Codigo = 1,
            Nome = "Notebook",
            Preco = 3500.00m,
            Estoque = 10
        };

        var produto2 = new Produto()
        {
            Codigo = 2,
            Nome = "Caneta",
            Preco = 3.50m,
            Estoque = 23
        };

        var produto3 = new Produto()
        {
            Codigo = 3,
            Nome = "Garrafa",
            Preco = 20.00m,
            Estoque = 5
        };

        Console.WriteLine($"Código: {produto1.Codigo}, Nome: {produto1.Nome}, Preço: R${produto1.Preco}, Estoque: {produto1.Estoque}, Valor de estoque: {produto1.ValorEstoque():0.00}");
        Console.WriteLine($"Código: {produto2.Codigo}, Nome: {produto2.Nome}, Preço: R${produto2.Preco}, Estoque: {produto2.Estoque}, Valor de estoque: {produto2.ValorEstoque():0.00}");
        Console.WriteLine($"Código: {produto3.Codigo}, Nome: {produto3.Nome}, Preço: R${produto3.Preco}, Estoque: {produto3.Estoque}, Valor de estoque: {produto3.ValorEstoque():0.00}");
        Console.WriteLine("\n------------------------------VEÍCULOS------------------------------");

        var veiculo1 = new Carros()
        {
            Marca = "Toyota",
            Modelo = "Corolla",
            Velocidade = 0
        };

        Console.WriteLine($"Marca: {veiculo1.Marca}, Modelo: {veiculo1.Modelo}, Velocidade: {veiculo1.Velocidade} km/h");
        Console.WriteLine($"Acelerando 20 km/h: {veiculo1.Acelerar(20)} km/h");
        Console.WriteLine($"Acelerando 40 km/h: {veiculo1.Acelerar(40)} km/h");
        Console.WriteLine($"Desacelerando 10 km/h: {veiculo1.Desacelerar(10)} km/h");

        Console.WriteLine("\n------------------------------PESSOAS------------------------------");

        var f1 = new Funcionario("Ana", 20, "Analista");
        var f2 = new Funcionario("Bruno", 30, "Gerente");
        var f3 = new Funcionario("Carlos", 25, "Desenvolvedor");

        f1.Exibir();
        f2.Exibir();
        f3.Exibir();

        f1.Envelhecer(1);
        f2.Envelhecer(2);
        f3.Envelhecer(3);

        Console.WriteLine("\n------------------------------ANIMAIS------------------------------");
        var gato = new Gato();
        var porco = new Porco();
        var capivara = new Capivara();

        gato.Exibir();
        gato.EmitirSom();

        porco.Exibir();
        porco.EmitirSom();

        capivara.Exibir();
        capivara.EmitirSom();

        Console.WriteLine("\n------------------------------BANCOS------------------------------");

        var conta1 = new ContaCorrente("Itaú", 4853, 74853745, 3400.34m, 350.00m);
        var conta2 = new ContaCorrente("Bradesco", 1234, 98765432, 564.20m, 300.00m);
        var conta3 = new ContaCorrente("Santander", 5678, 12345678, 783.00m, 500.00m);

        Console.WriteLine($"Banco: {conta1.Banco}, Agência: {conta1.Agencia}, Conta: {conta1.Conta}, Saldo: R${conta1.Saldo}, Limite: R${conta3.Limite}");
        Console.WriteLine($"Banco: {conta2.Banco}, Agência: {conta2.Agencia}, Conta: {conta2.Conta}, Saldo: R${conta2.Saldo}, Limite: R${conta3.Limite}");
        Console.WriteLine($"Banco: {conta3.Banco}, Agência: {conta3.Agencia}, Conta: {conta3.Conta}, Saldo: R${conta3.Saldo}, Limite: R${conta3.Limite}");
        Console.WriteLine($"\nDepositando R$500 na conta 1: Saldo atual: R${conta1.Depositar(500)}");
        Console.WriteLine($"Sacando R$200 da conta 2: Saldo atual: R${conta2.Sacar(200)}");
        Console.WriteLine($"Sacando R$1000 da conta 3: Saldo atual: R${conta3.Sacar(1000)}");
    }
}