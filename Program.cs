// See https://aka.ms/new-console-template for more information

// var f0 = new Fracao(5, 10);
// Console.WriteLine(f0.Numerador == 5);
// Console.WriteLine(f0.Denominador == 10);
// Console.WriteLine(f0.Numerador);
// Console.WriteLine(f0.Denominador);

// feitos

// var f1 = new Fracao(5, 10);
// Console.WriteLine(f1.Numerador == 1); // True
// Console.WriteLine(f1.Denominador == 2); // True
// Console.WriteLine(f1.ToString() == "1/2"); // True
// Console.WriteLine(f1); // 1/2

// var f2 = new Fracao(3); // 3 inteiros
// Console.WriteLine(f2); // "3/1"

// var f3 = new Fracao("30/40"); // Necessário fazer o split e parse da string, ver "".Split e int.Parse
// Console.WriteLine(f3.Numerador == 3); // True
// Console.WriteLine(f3.Denominador == 4); // True
// Console.WriteLine(f3); // "3/4"

// var f4 = new Fracao(0.345);
// // https://www.wolframalpha.com/input/?i=rationalize+0.345
// Console.WriteLine(f4); // "69/200"

// var f5 = new Fracao(0.4);
// Console.WriteLine(f5.Numerador == 2); // True
// Console.WriteLine(f5.Denominador == 5); // True
// Console.WriteLine(f5); // "2/5"

// https://www.wolframalpha.com/input?i=1%2F2+%2B+2%2F1
// var f6 = f1.Somar(2); // 1/2 + 2/1
// Console.WriteLine(f6); // "5/2"

// var f7 = f1 + 2;
// Console.WriteLine(f7); // "5/2"

// nao feitos

// var f8 = f7 + 0.5; // 5/2 + 1/2
// Console.WriteLine(f8); // "3/1"

var a = new Fracao(5, 2);
Console.WriteLine(a);
var b = new Fracao(0.2862);
Console.WriteLine(b);

//var f9 = f7 + 0.2862; // https://www.wolframalpha.com/input/?i=rationalize+0.2862
var f9 = a + b; //13931/5000
Console.WriteLine(f9); // "16431/5000"
Console.WriteLine(a.Teste);
Console.WriteLine(b.Teste);

