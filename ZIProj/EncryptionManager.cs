using System;
using System.IO;
using System.Text.Json;

public static class EncryptionManager
{
    public static void ProcessFile(string inputPath, string outputDir, string k1, string k2, bool useLea, byte[] leaKey, byte[] iv)
    {
        try
        {
            byte[] originalData = File.ReadAllBytes(inputPath);
            Sha2 sha = new Sha2();
            string hash = sha.ComputeHash(originalData);

            byte[] encryptedData;
            string algName;

            if (useLea)
            {
                algName = "LEA-PCBC";
                Lea lea = new Lea(leaKey);
                PcbcProcessor pcbc = new PcbcProcessor(lea);
                encryptedData = pcbc.Encrypt(originalData, iv);
            }
            else
            {
                algName = "Foursquare";
                Foursquare fs = new Foursquare(k1, k2);
                encryptedData = fs.Encrypt(originalData);
            }

            byte[] header = MetadataManager.CreateHeader(inputPath, algName, hash);
            string fileName = Path.GetFileName(inputPath) + ".enc";
            string outputPath = Path.Combine(outputDir, fileName);

            using (FileStream sw = new FileStream(outputPath, FileMode.Create))
            {
                sw.Write(header, 0, header.Length);
                sw.Write(encryptedData, 0, encryptedData.Length);
            }

            Logger.Log($"Uspešno kriptovano ({algName}): {Path.GetFileName(inputPath)}");
        }
        catch (Exception ex)
        {
            Logger.Log($"GREŠKA: {ex.Message}");
        }
    }

    public static void DecryptAndVerify(string inputPath, string outputDir, string k1, string k2, byte[] leaKey, byte[] iv)
    {
        try
        {
            using (FileStream fs = new FileStream(inputPath, FileMode.Open))
            {
                byte[] lenBuf = new byte[4];
                fs.Read(lenBuf, 0, 4);
                int headerLen = BitConverter.ToInt32(lenBuf, 0);

                byte[] headerBuf = new byte[headerLen];
                fs.Read(headerBuf, 0, headerLen);
                string json = System.Text.Encoding.UTF8.GetString(headerBuf);
                var header = JsonSerializer.Deserialize<MetadataManager.FileHeader>(json);

                byte[] encryptedData = new byte[fs.Length - fs.Position];
                fs.Read(encryptedData, 0, encryptedData.Length);

                byte[] decryptedData;
                if (header.Algorithm == "LEA-PCBC")
                {
                    Lea lea = new Lea(leaKey);
                    PcbcProcessor pcbc = new PcbcProcessor(lea);
                    decryptedData = pcbc.Decrypt(encryptedData, iv);
                }
                else
                {
                    Foursquare fsAlg = new Foursquare(k1, k2);
                    decryptedData = fsAlg.Decrypt(encryptedData);
                }

                Sha2 sha = new Sha2();
                string currentHash = sha.ComputeHash(decryptedData);

                if (currentHash == header.OriginalHash)
                {
                    Logger.Log("VERIFIKACIJA USPEŠNA!");
                    string finalPath = Path.Combine(outputDir, "ORIGINAL_" + header.FileName);
                    File.WriteAllBytes(finalPath, decryptedData);
                }
                else
                {
                    Logger.Log("Heševi se ne poklapaju!");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"Greška: {ex.Message}");
        }
    }
}