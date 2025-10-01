using System;

public class DesafioLogica
{
    public static string ReverseString(string original)
    {
        char[] resultado = new char[original.Length];

        for (int i = 0; i < original.Length; i++)
        {
            int indiceReverso = (original.Length - 1) - i;
            resultado[i] = original[indiceReverso];
        }

        return new string(resultado);
    }

    public static void Main(string[] args)
    {
        string textoOriginal = Console.ReadLine();
        string textoInvertido = ReverseString(textoOriginal);

        Console.WriteLine($"Original: {textoOriginal}");
        Console.WriteLine($"Invertido: {textoInvertido}");
    }
}