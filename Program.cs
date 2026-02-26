  
Console.WriteLine("Digite o primeiro número:");
double numero_01 = Convert.ToDouble (Console.ReadLine());

Console.WriteLine("Digite o segundo número:");


double numero_02 = Convert.ToDouble(Console.ReadLine);

///Operações 
// Adição


Console.WriteLine($" A soma dos números {numero_01} e {numero_02} é igual a {numero_01 + numero_02}");

double Subs_nums = numero_01 - numero_02;

Console.WriteLine("A substração dos números"  +  numero_01 + "e " + numero_02 + "é igual" + Subs_nums);

Double multipicacao = numero_01 * numero_02;

String mensagem = string.Format("A multiplicação dos números {0} e {1} e {3}", numero_01,numero_02, multipicacao);

Console.WriteLine(mensagem);

Double divisao = numero_01/ numero_02;

Console.WriteLine($"A divisão do número {numero_01} e {numero_02} é igual a {divisao};" );
