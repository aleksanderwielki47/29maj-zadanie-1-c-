using System;
using System.Collections.Generic;

public class Student
{
 
    public string imie;
    public string nazwisko;
    public List<double> oceny = new List<double>();

    public Student(string imie, string nazwisko)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
    }
    public void dodajOcene(double ocena)
    {
        oceny.Add(ocena);
    }

    public double obliczSrednia()
    {
        if (oceny.Count == 0) return 0;

        double suma = 0;
        foreach (double o in oceny)
        {
            suma += o;
        }
        return suma / oceny.Count;
    }

    public void wyswietlOceny()
    {
        Console.Write("Oceny: ");
        foreach (double o in oceny)
        {
            Console.Write(o + " ");
        }
        Console.WriteLine();
    }
}
