using System;
using System.Collections.Generic;

public class PcbcProcessor
{
    private Lea _lea;

    public PcbcProcessor(Lea lea) { _lea = lea; }

    public byte[] Encrypt(byte[] data, byte[] iv)
    {
        int padding = 16 - (data.Length % 16);
        byte[] paddedData = new byte[data.Length + padding];
        Array.Copy(data, paddedData, data.Length);
        for (int i = data.Length; i < paddedData.Length; i++) paddedData[i] = (byte)padding;

        byte[] output = new byte[paddedData.Length];
        byte[] prevP = new byte[16];
        byte[] prevC = new byte[16];
        Array.Copy(iv, prevC, 16);

        for (int i = 0; i < paddedData.Length; i += 16)
        {
            byte[] currentP = new byte[16];
            Array.Copy(paddedData, i, currentP, 0, 16);

            byte[] xorBlock = new byte[16];
            for (int j = 0; j < 16; j++)
                xorBlock[j] = (byte)(currentP[j] ^ (i == 0 ? iv[j] : (prevP[j] ^ prevC[j])));

            uint[] pBlock = BytesToUint(xorBlock);
            uint[] cBlock = new uint[4];
            _lea.EncryptBlock(pBlock, cBlock);

            byte[] encryptedBytes = UintToBytes(cBlock);
            Array.Copy(encryptedBytes, 0, output, i, 16);

            Array.Copy(currentP, prevP, 16);
            Array.Copy(encryptedBytes, prevC, 16);
        }
        return output;
    }

    public byte[] Decrypt(byte[] encryptedData, byte[] iv)
    {
        byte[] output = new byte[encryptedData.Length];
        byte[] prevP = new byte[16];
        byte[] prevC = new byte[16];
        Array.Copy(iv, prevC, 16);

        for (int i = 0; i < encryptedData.Length; i += 16)
        {
            byte[] currentC = new byte[16];
            Array.Copy(encryptedData, i, currentC, 0, 16);

            uint[] cBlock = BytesToUint(currentC);
            uint[] decryptedUintBlock = new uint[4];
            _lea.DecryptBlock(cBlock, decryptedUintBlock);
            byte[] decryptedBytes = UintToBytes(decryptedUintBlock);

            byte[] currentP = new byte[16];
            for (int j = 0; j < 16; j++)
                currentP[j] = (byte)(decryptedBytes[j] ^ (i == 0 ? iv[j] : (prevP[j] ^ prevC[j])));

            Array.Copy(currentP, 0, output, i, 16);

            Array.Copy(currentP, prevP, 16);
            Array.Copy(currentC, prevC, 16);
        }
        return RemovePadding(output);
    }

    private uint[] BytesToUint(byte[] b) => new uint[] {
        BitConverter.ToUInt32(b, 0), BitConverter.ToUInt32(b, 4),
        BitConverter.ToUInt32(b, 8), BitConverter.ToUInt32(b, 12)
    };

    private byte[] UintToBytes(uint[] u)
    {
        byte[] b = new byte[16];
        Buffer.BlockCopy(u, 0, b, 0, 16);
        return b;
    }

    private byte[] RemovePadding(byte[] input)
    {
        if (input.Length == 0) return input;
        int paddingValue = input[input.Length - 1];
        if (paddingValue < 1 || paddingValue > 16) return input;

        int newLen = input.Length - paddingValue;
        if (newLen < 0) return input;

        byte[] result = new byte[newLen];
        Array.Copy(input, result, newLen);
        return result;
    }
}