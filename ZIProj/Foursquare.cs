using System;
using System.Collections.Generic;
using System.Linq;

public class Foursquare
{
    private byte[] table1 = new byte[256];
    private byte[] table2 = new byte[256];

    public Foursquare(string key1, string key2)
    {
        table1 = GenerateTable(key1);
        table2 = GenerateTable(key2);
    }
    private byte[] GenerateTable(string key)
    {
        byte[] keyBytes = System.Text.Encoding.UTF8.GetBytes(key);
        HashSet<byte> used = new HashSet<byte>();
        List<byte> table = new List<byte>();

        foreach (byte b in keyBytes)
        {
            if (!used.Contains(b))
            {
                table.Add(b);
                used.Add(b);
            }
        }

        for (int i = 0; i < 256; i++)
        {
            byte b = (byte)i;
            if (!used.Contains(b))
            {
                table.Add(b);
                used.Add(b);
            }
        }
        return table.ToArray();
    }

    public byte[] Encrypt(byte[] data)
    {
        // Foursquare radi u parovima ako je neparan broj, dodajemo nulu na kraj.
        bool padded = false;
        if (data.Length % 2 != 0)
        {
            Array.Resize(ref data, data.Length + 1);
            data[data.Length - 1] = 0;
            padded = true;
        }

        byte[] output = new byte[data.Length];
        for (int i = 0; i < data.Length; i += 2)
        {
            byte a = data[i];
            byte b = data[i + 1];

            int rowA = a / 16;
            int colA = a % 16;
            int rowB = b / 16;
            int colB = b % 16;

            // Zamena: (RedA, KolB) iz prve tabele, (RedB, KolA) iz druge
            output[i] = table1[rowA * 16 + colB];
            output[i + 1] = table2[rowB * 16 + colA];
        }
        Logger.Log("Foursquare: Enkripcija završena.");
        return output;
    }

    public byte[] Decrypt(byte[] data)
    {
        byte[] output = new byte[data.Length];
        for (int i = 0; i < data.Length; i += 2)
        {
            byte c1 = data[i];
            byte c2 = data[i + 1];

            // Pronađi pozicije u tabelama
            int index1 = Array.IndexOf(table1, c1);
            int index2 = Array.IndexOf(table2, c2);

            int rowA = index1 / 16;
            int colB = index1 % 16;
            int rowB = index2 / 16;
            int colA = index2 % 16;

            output[i] = (byte)(rowA * 16 + colA);
            output[i + 1] = (byte)(rowB * 16 + colB);
        }
        Logger.Log("Foursquare: Dekripcija završena.");
        return output;
    }
}