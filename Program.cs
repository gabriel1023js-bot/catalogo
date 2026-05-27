Console.WriteLine("______GERENCIADOR DE CATALOGO_________");
Console.WriteLine();

Console.WriteLine("Menu Inicial");
List<string> catalogo = new List<string>();
catalogo.Add("- hamburguer");
catalogo.Add("- batata");
catalogo.Add("- refrigerante");
foreach(string ingrediente in catalogo)
{
    Console.WriteLine(ingrediente);
}
catalogo.Remove("refrigerante");
catalogo.Add("pizza de quatro queijo");
bool existe = catalogo.Contains("- batata");
Console.WriteLine(existe);
int posicao = catalogo.IndexOf("pizza de quatro queijos");
Console.WriteLine(posicao);

foreach(string ingrediente in catalogo)
{
    Console.WriteLine(ingrediente);
}