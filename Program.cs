using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("______GERENCIADOR DE CATALOGO_________\n");
        List<string> catalogo = new List<string>();

       
        Adicionar(catalogo);
        Adicionar(catalogo);
        Adicionar(catalogo);

        Mostrar(catalogo);

       
        Console.WriteLine("Digite o nome de um item para remover:");
        string itemParaRemover = Console.ReadLine();
        catalogo.Remove(itemParaRemover);

      
        Console.WriteLine("---- Adicionando um novo ----");
       Adicionar(catalogo);

        Buscar(catalogo);

        Mostrar(catalogo);
    }

  
    static void Adicionar(List<string> lista)
    {
        Console.Write("Digite o ingrediente: ");
        string item = Console.ReadLine();
        lista.Add(item);
    }

   
    static void Mostrar(List<string> lista)
    {
        Console.WriteLine("--- Catálogo ---");
        foreach (string ingrediente in lista)
        {
            Console.WriteLine("- " + ingrediente);
        }
    }

   
    static void Buscar(List<string> lista)
    {
        Console.WriteLine("Digite para buscar um ingrediente no catalogo:");
        string itemParaBuscar = Console.ReadLine();
        bool existe = lista.Contains(itemParaBuscar);
        Console.WriteLine($"{itemParaBuscar} Existe? " + existe);
    }
}
