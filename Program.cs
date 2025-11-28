//1
// using EAD_28_11_CLASSES;

// Pessoa pessoa = new Pessoa();
// Console.WriteLine("Escreva seu nome");
// pessoa.Nome = Console.ReadLine();

// Console.WriteLine("Escreva sua idade");
// pessoa.Idade = int.Parse(Console.ReadLine());

// pessoa.Apresentar();

using EAD_28_11_CLASSES;


//2
// ContaBancaria conta = new ContaBancaria();
// Console.WriteLine("Digite o numero da sua conta");
// conta.NumeroConta = Console.ReadLine();

// conta.Saldo = 1000.00;

// Console.WriteLine("Digite a operação que deseja fazer:");

// Console.WriteLine("Sacar");
// Console.WriteLine("Depositar");
// Console.WriteLine("Exibir Saldo");
// string operacao = Console.ReadLine();


// if (operacao.ToUpper() == "SACAR")
// {
//    Console.WriteLine("digite o valor que você deseja sacar");
// double sacar = double.Parse(Console.ReadLine());

// if (sacar<=conta.Saldo){
// conta.Sacar(sacar);
// }
// else
// {
//     Console.WriteLine("Valor não disponível para sacar. Digite um valor menor");
// } 
// }

//     if (operacao.ToUpper() == "DEPOSITAR")
// {
//     Console.WriteLine("Digite o valor que deseja depositar");
//     double deposito = double.Parse(Console.ReadLine());

//     conta.Deposito(deposito);
// }

// if (operacao.ToUpper() == "EXIBIR SALDO")
// {
//     conta.ExibirSaldo();
// }

//3
// Calculadora calcular = new Calculadora();
// Console.WriteLine("Digite a operação que deseja realizar");
// Console.WriteLine("Somar");
//  Console.WriteLine("Subtrair");
//  Console.WriteLine("Multiplicar");
//  Console.WriteLine("Dividir");
// string operacao = Console.ReadLine();


// if (operacao.ToUpper() == "SOMAR")
// {
//     Console.WriteLine("Digite o primeiro valor");
//     calcular.A = int.Parse(Console.ReadLine());
//     Console.WriteLine("digite o segundo valor");
//     calcular.B = int.Parse(Console.ReadLine());
//     Console.WriteLine("O resultado é " + calcular.Somar());
// }

// if (operacao.ToUpper() == "SUBTRAIR")
// {
//     Console.WriteLine("Digite o primeiro valor");
//     calcular.A = int.Parse(Console.ReadLine());
//     Console.WriteLine("digite o segundo valor");
//     calcular.B = int.Parse(Console.ReadLine());
//     Console.WriteLine("O resultado é " + calcular.Subtrair());
// }

// if (operacao.ToUpper() == "MULTIPLICAR")
// {
//     Console.WriteLine("Digite o primeiro valor");
//     calcular.A = int.Parse(Console.ReadLine());
//     Console.WriteLine("digite o segundo valor");
//     calcular.B = int.Parse(Console.ReadLine());
//     Console.WriteLine("O resultado é " + calcular.Multiplicar());
// }

// if (operacao.ToUpper() == "DIVIDIR")
// {
//     Console.WriteLine("Digite o dividendo");
//     calcular.A = int.Parse(Console.ReadLine());
//     Console.WriteLine("digite o divisor");
//     calcular.B = int.Parse(Console.ReadLine());
//     Console.WriteLine("O resultado é " + calcular.Dividir());
// }

//4
// Produto compra = new Produto();
// Console.WriteLine("Digite o nome do produto que deseja comprar");
// compra.Nome = Console.ReadLine();

// Console.WriteLine("Digite a quantidade que deseja comprar ");
// compra.Quantidade = int.Parse(Console.ReadLine());

// Console.WriteLine("Digite o valor, por unidade, do produto ");
// compra.Preco = double.Parse(Console.ReadLine());

// compra.Total();

//5
Aluno aluno= new Aluno();
Console.WriteLine("Digite o nome do aluno ");
aluno.Nome= Console.ReadLine();

Console.WriteLine("Digite a Nota 1 do aluno ");
aluno.A = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a Nota 2 do aluno ");
aluno.B = double.Parse(Console.ReadLine());

aluno.Media();













