using System;

public class Lea
{
    private uint[][] _roundKeys = new uint[24][];
    private static readonly uint[] Delta = { 0xc3efe9db, 0x44626b02, 0x79e27c8a, 0x78df30ec };

    public Lea(byte[] key)
    {
        if (key.Length != 16) throw new Exception("LEA-128 zahteva ključ od 16 bajtova.");
        GenerateRoundKeys(key);
    }

    private uint ROL(uint value, int count) => (value << count) | (value >> (32 - count));
    private uint ROR(uint value, int count) => (value >> count) | (value << (32 - count));

    private void GenerateRoundKeys(byte[] key)
    {
        uint[] T = new uint[4];
        for (int i = 0; i < 4; i++)
            T[i] = BitConverter.ToUInt32(key, i * 4);

        for (int i = 0; i < 24; i++)
        {
            uint d = ROL(Delta[i % 4], i);
            T[0] = ROL(T[0] + d, 1);
            T[1] = ROL(T[1] + ROL(d, 1), 3);
            T[2] = ROL(T[2] + ROL(d, 2), 6);
            T[3] = ROL(T[3] + ROL(d, 3), 11);

            _roundKeys[i] = new uint[] { T[0], T[1], T[2], T[1], T[3], T[1] };
        }
    }

    public void EncryptBlock(uint[] P, uint[] C)
    {
        uint x0 = P[0], x1 = P[1], x2 = P[2], x3 = P[3];

        for (int i = 0; i < 24; i++)
        {
            uint next_x3 = x0;
            uint next_x0 = ROL((x0 ^ _roundKeys[i][0]) + (x1 ^ _roundKeys[i][1]), 9);
            uint next_x1 = ROR((x1 ^ _roundKeys[i][2]) + (x2 ^ _roundKeys[i][3]), 6);
            uint next_x2 = ROR((x2 ^ _roundKeys[i][4]) + (x3 ^ _roundKeys[i][5]), 3);

            x0 = next_x0; x1 = next_x1; x2 = next_x2; x3 = next_x3;
        }
        C[0] = x0; C[1] = x1; C[2] = x2; C[3] = x3;
    }

    public void DecryptBlock(uint[] C, uint[] P)
    {
        uint x0 = C[0], x1 = C[1], x2 = C[2], x3 = C[3];

        for (int i = 23; i >= 0; i--)
        {
            uint next_x0 = x3; 
            uint next_x1 = (ROR(x0, 9) - (next_x0 ^ _roundKeys[i][0])) ^ _roundKeys[i][1];
            uint next_x2 = (ROL(x1, 6) - (next_x1 ^ _roundKeys[i][2])) ^ _roundKeys[i][3];
            uint next_x3 = (ROL(x2, 3) - (next_x2 ^ _roundKeys[i][4])) ^ _roundKeys[i][5];

            x0 = next_x0; x1 = next_x1; x2 = next_x2; x3 = next_x3;
        }
        P[0] = x0; P[1] = x1; P[2] = x2; P[3] = x3;
    }
}