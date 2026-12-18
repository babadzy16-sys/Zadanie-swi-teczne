//[" + prezenty[r.Next(4)] + "] wykorzystane jest do wyboru znaczka prezentu z już istniejącego ciągu znaków ( podobne do ozdoby)
//Margin jest wykorzystany do stworzenia otstempów (nie pamiętam czy było to na lekcji przez to dodaje komentarz) i jest to zmienna która jest wykorzystywana do stworzenia marginesu w zależności od liczby prezentów.﻿
        Random r = new Random();
        string ozdoby = "*-@#+";
        string prezenty = "#@*+";

        Console.Write("Podaj liczbe poziomow od 3 do 15: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 3)
        {
            Console.WriteLine("Minimum 3 poziomy.");
            return;
        }
        if (n > 15)
        {
            Console.WriteLine("Choinka jest za duza!");
            return;
        }

        Console.Write("Podaj liczbe prezentow (0 = brak): ");
        int p = int.Parse(Console.ReadLine());
        if (p < 0) p = 0;

        int pien = 2;
        if (n >= 6) pien = 3;
        if (n >= 10) pien = 4;

        int lewe = (p + 1) / 2;  
        int prawe = p / 2;       

        int margines = 0;         
        if (4 * lewe > n) margines = 4 * lewe - n;

        for (int s = 0; s < margines + n + 1; s++) Console.Write(" ");
        Console.WriteLine("*");

        for (int i = 1; i <= n; i++)
        {

            for (int s = 0; s < margines + n - i + 1; s++) Console.Write(" ");
            Console.Write("/");
            for (int j = 0; j < 2 * i - 1; j++)
            {
                if (i > 1 && j % 2 == 0 && r.Next(2) == 0)
                    Console.Write(ozdoby[r.Next(5)]);
                else
                    Console.Write(" ");
            }
            Console.WriteLine("\\");
         
            for (int s = 0; s < margines + n - i; s++) Console.Write(" ");
            Console.Write("/");
            for (int j = 0; j < 2 * i + 1; j++) Console.Write("_");
            Console.WriteLine("\\");
        }

        for (int i = 1; i < pien; i++)
        {
            for (int s = 0; s < margines + n; s++) Console.Write(" ");
            Console.WriteLine("| |");
        }
      
        for (int s = 0; s < margines + n - 4 * lewe; s++) Console.Write(" ");
        for (int k = 0; k < lewe; k++)
            Console.Write("[" + prezenty[r.Next(4)] + "] ");
        Console.Write("|_|");
        for (int k = 0; k < prawe; k++)
            Console.Write(" [" + prezenty[r.Next(4)] + "]");
        Console.WriteLine();
 
