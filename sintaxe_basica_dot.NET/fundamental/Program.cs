using System.Reflection;
using SintaxesFundamentos.models;


Person person = new Person
{
    FullName = "Juliana França",
    Age = 38
};
person.ToPresent();

string toPresent = "Hello, welcome!";
int amount = 1;
double height = 1.47;
decimal price = 50.00M;
bool conditional = true;

Console.WriteLine(toPresent);
Console.WriteLine("Value of the quantity variable: " + amount);
Console.WriteLine("Value of the height variable: " + height.ToString("0.00"));
Console.WriteLine("Value of the price variable: " + price);
Console.WriteLine("value of the conditional variable: " + conditional);

DateTime currentDate = DateTime.Now;
Console.WriteLine(currentDate);

DateTime dateWithoutTime = DateTime.Now;
Console.WriteLine(dateWithoutTime.ToString("dd/MM/yyyy"));


int a1 = 25;
int b1 = 75;
int c1 = a1 + b1;

Console.WriteLine(c1);

int a2 = 35;
int b2 = 20;
int c2 = a2 + b2;
//c2 = c2 + 5;
//c2 += 5;
//c2 -= 5;
c2 *= 5;
Console.WriteLine(c2);

//Cast or castiing
int d1 = Convert.ToInt32("10");
Console.WriteLine(d1);

int d2 = int.Parse("20");
Console.WriteLine(d2);

int d3 = Convert.ToInt32(null);
Console.WriteLine(d3);

int integer = 20;
string a = integer.ToString();
Console.WriteLine(a);

int d4 = 50;
double d5 = d4;
Console.WriteLine(d5);

int d6 = 5;
long d7 = d6;
Console.WriteLine(d7);

long e = 7;
int b = Convert.ToInt32(e);
Console.WriteLine(b);

int e1 = int.MaxValue;
long f = e1;
Console.WriteLine(f);

double a3 = 8 / 2 + 2;
Console.WriteLine(a3);

double a4 = 8 / (2 + 2);
Console.WriteLine(a4);

string e2 = "15-";
int f1 = 0;
int.TryParse(e2, out f1);
Console.WriteLine($"Resultado realizado com sucesso: {f1}");



int quantityStock = 20;
int quantityShopping = 5;
bool sales = quantityStock >= quantityShopping;

 Console.WriteLine($"Quantidade em estoque: {quantityStock}");
 Console.WriteLine($"Quantidade de compras: {quantityShopping}");
 Console.WriteLine($"É possivel realizar a venda? {sales}");

if (sales)
{
    Console.WriteLine("Venda efetuada com sucesso.");
}
else
{
    Console.WriteLine("Desculpe,Não temos a quantidade desejada em estoque. ");
}



int quantityStock1 = 3;
int quantityShopping1 = 5;
bool sales1 = quantityStock1 >= quantityShopping1;

 Console.WriteLine($"Quantidade em estoque: {quantityStock1}");
 Console.WriteLine($"Quantidade de compras: {quantityShopping1}");
 Console.WriteLine($"É possivel realizar a venda? {sales1}");

if (sales1)
{
    Console.WriteLine("Venda efetuada com sucesso.");
}
else
{
    Console.WriteLine("Desculpe,Não temos a quantidade desejada em estoque. ");
}



int quantityStock2 = 3;
int quantityShopping2 = 0;
bool sales2 = quantityShopping2 > 0 && quantityStock2 >= quantityShopping2;

 Console.WriteLine($"Quantidade em estoque: {quantityStock2}");
 Console.WriteLine($"Quantidade de compras: {quantityShopping2}");
 Console.WriteLine($"É possivel realizar a venda? {sales2}");

if (quantityShopping2 == 0)
{
    Console.WriteLine("venda inválida."); 
}

else if (sales2)
{
    Console.WriteLine("Venda efetuada com sucesso.");
}
else
{
    Console.WriteLine("Desculpe,Não temos a quantidade desejada em estoque. ");
}


Console.WriteLine("Digite uma letra:");
string? letra = Console.ReadLine();

switch (letra)
{
    case "a":
    case "e":
    case "i":
    case "o":
    case "u":

        Console.WriteLine("É uma vogal");
        break;
    default:
        Console.WriteLine("Não é uma vogal");
        break;
}



// if (letra == "a" ||
//     letra == "e" ||
//     letra == "i" ||
//     letra == "o" ||
//     letra == "u")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else
// {
//     Console.WriteLine("Não é uma vogal.");
// }




// if (letra == "a")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else if (letra == "e")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else if (letra == "i")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else if (letra == "o")
// {
//     Console.WriteLine("É uma vogal.");
// }
// else if (letra == "u")
// {
//     Console.WriteLine("É uma vogal.");
// }
//  else 
// {
//     Console.WriteLine("Não é uma vogal.");
// }


bool fullAge = true;
bool responsibleAuthorization = false;

if (fullAge || responsibleAuthorization)
{
    Console.WriteLine("Entrada liberada.");
}
else
{
    Console.WriteLine("Entrada não liberada.");
}


bool fullAge1 = false;
bool responsibleAuthorization1 = true;

if (fullAge1 || responsibleAuthorization1)
{
    Console.WriteLine("Entrada liberada.");
}
else
{
    Console.WriteLine("Entrada não liberada.");
}


bool fullAge2 = false;
bool responsibleAuthorization2 = false;

if (fullAge2 || responsibleAuthorization2)
{
    Console.WriteLine("Entrada liberada.");
}
else
{
    Console.WriteLine("Entrada não liberada.");
}


bool minimumPresence = true;
double minimumGrade = 7 ;

if (minimumPresence && minimumGrade >= 7)
{
    Console.WriteLine("Você esta aprovado!");
}
else
{
    Console.WriteLine("Você esta reprovado!");
}


bool minimumPresence1 = false;
double minimumGrade1 = 7 ;

if (minimumPresence1 && minimumGrade1 >= 7)
{
    Console.WriteLine("Você esta aprovado!");
}
else
{
    Console.WriteLine("Você esta reprovado!");
}

bool minimumPresence2 = true;
double minimumGrade2 = 6.5 ;

if (minimumPresence2 && minimumGrade2 >= 7)
{
    Console.WriteLine("Você esta aprovado!");
}
else
{
    Console.WriteLine("Você esta reprovado!");
}


bool rained = false;
bool thisAfternoon = false;

if (!rained && !thisAfternoon)
{
    Console.WriteLine("Tudo certo, bora pedalar!");
}
else
{
    Console.WriteLine("Hoje você não pode pedalar, tente novamente outro dia.");
}


bool rained1 = true;
bool thisAfternoon1 = false;

if (!rained1 && !thisAfternoon1)
{
    Console.WriteLine("Tudo certo, bora pedalar!");
}
else
{
    Console.WriteLine("Hoje você não pode pedalar, tente novamente outro dia.");
}

bool rained2 = false;
bool thisAfternoon2 = true;

if (!rained2 && !thisAfternoon2 )
{
    Console.WriteLine("Tudo certo, bora pedalar!");
}
else
{
    Console.WriteLine("Hoje você não pode pedalar, tente novamente outro dia.");
}

Console.WriteLine("Calculadora");
Calculator calc = new Calculator(); 
calc.Sum(10, 40);
calc.Subtract(35, 5);
calc.Multiply(3, 4);
calc.Divide(15, 3);
calc.Potency(4, 4);
calc.Sine(60);
calc.Cosine(60);
calc.Tangent(60);
calc.SquareRoot(9);


Console.WriteLine("Incrementação dos numeros");
int number = 20;
Console.WriteLine(number);
Console.WriteLine($"Icrementando o valor {number}");
number++;
Console.WriteLine($"O valor total do incremento é: {number}");

int numberDesc = 40;
Console.WriteLine(numberDesc);
Console.WriteLine($"descrementando o valor {numberDesc}");
numberDesc--;
Console.WriteLine($"O valor total do descremento é: {numberDesc}");


Console.WriteLine("Laços de repetição");
int num = 5;
for (int count = 0; count <= 10; count++)
{
    Console.WriteLine($"{num} x {count} = {num * count}");
}


int num1 = 10;
int count1 = 0;
while (count1 <= 10)
{
    Console.WriteLine($"{count1 + 1}° Execução: {num1} x {count1} = {num1 * count1}");
    count1++;
}



int num2 = 9;
int count2 = 1;
while (count2 <= 10)
{
    Console.WriteLine($"{count2 + 1}° Execução: {num2} x {count2} = {num2 * count2}");
    count2++;

    if (count2 == 6)
    {
        break;
    }

}

Console.WriteLine("Fazendo opções de menus");
int sums = 0, numbers = 0;
do
{
    Console.WriteLine("Digite um numero (0 para parar): ");
    numbers = Convert.ToInt32(Console.ReadLine());
    sums += numbers;

} while (numbers != 0);
Console.WriteLine($"Resultado total é: {sums}");


string? op;
bool displayMenu = true;
while (displayMenu)
{
    Console.Clear();
    Console.WriteLine("Digite uma das opções:");
    Console.WriteLine("1 - Cadastra usuário.");
    Console.WriteLine("2 - Consultar usuário.");
    Console.WriteLine("3 - Deletar usuário.");
    Console.WriteLine("4 - Encerrar.");

    op = Console.ReadLine();
    switch (op)
    {
        case "1":
            Console.WriteLine("Cadastro do usuário.");
            break;

        case "2":
            Console.WriteLine("Consulta dos dados do usuário.");
            break;

        case "3":
            Console.WriteLine("Excluir os dados do usuário.");
            break;


        case "4":
            Console.WriteLine("Encerrar");
            displayMenu = false;
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;

    }
}



Console.WriteLine("Array Integers");
int[] arrayIntegers = new int[4];

arrayIntegers[0] = 75;
arrayIntegers[1] = 68;
arrayIntegers[2] = 57;
arrayIntegers[3] = 44;

Console.WriteLine("Array utilizando For");
for (int count = 0; count < arrayIntegers.Length; count++)
{
    Console.WriteLine($"Posição do Nº {count} - {arrayIntegers[count]}");
}


Console.WriteLine("Array utilizando Foreach");
int countForeach = 0;
foreach (int value in arrayIntegers)
{
    Console.WriteLine($"Posição do Nº {countForeach} - {value}");
    countForeach++;
}


Console.WriteLine("Aumentando a posição do array");
int[] arrayInteger = new int[4];

arrayInteger[0] = 95;
arrayInteger[1] = 78;
arrayInteger[2] = 47;
arrayInteger[3] = 39;

Array.Resize(ref arrayInteger, arrayInteger.Length * 2 );

Console.WriteLine("Array utilizando For");
for (int count = 0; count < arrayInteger.Length; count++)
{
    Console.WriteLine($"Posição do Nº {count} - {arrayInteger[count]}");
}



Console.WriteLine("Copia do array antingo para o novo");
int[] arrayInte= new int[4];

arrayInte[0] = 97;
arrayInte[1] = 88;
arrayInte[2] = 73;
arrayInte[3] = 62;

int[] arrayIntegerDoubled = new int[arrayInte.Length * 2];
Array.Copy(arrayInte, arrayIntegerDoubled, arrayInte.Length);

Console.WriteLine("Array utilizando For");
for (int count = 0; count < arrayInte.Length; count++)
{
    Console.WriteLine($"Posição do Nº {count} - {arrayInte[count]}");
}


Console.WriteLine("Listas");

List<string> roster = new List<string>();

roster.Add("São Pulo");
roster.Add("Minas Gerais");
roster.Add("Bahia");
roster.Add("Paraná");
roster.Add("Goiás");
roster.Add("Amazonas");
roster.Add("Santa Catarina");
roster.Add("Pernambuco");

Console.WriteLine("Array utilizando For");
for (int count = 0; count < roster.Count; count++)
{
    Console.WriteLine($"Posição Nº {count} - {roster[count]}");
}

Console.WriteLine("Array utilizando Foreach");
int countF = 0;
foreach (string start in roster)
{
    Console.WriteLine($"Posição Nº {countF} - {start}");
    countF++;
}

Console.WriteLine("Lista de estados do Brasil");

List<string> list = new List<string>();

list.Add("São Pulo");
list.Add("Minas Gerais");
list.Add("Rio de Janeiro");
list.Add("Bahia");
list.Add("Paraná");
list.Add("Goiás");
list.Add("Amazonas");
list.Add("Santa Catarina");
list.Add("Pernambuco");

 Console.WriteLine($"Lista de estados do Brasil {list.Count} - Capacidade:{list.Capacity}");
list.Add("Alagoas");
Console.WriteLine($"Lista de estados do Brasil {list.Count} - Capacidade:{list.Capacity}");
list.Remove("Minas Gerais");
Console.WriteLine($"Lista de estados do Brasil {list.Count} - Capacidade:{list.Capacity}");