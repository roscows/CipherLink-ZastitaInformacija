using System;
using System.IO;
using System.Text.Json;
using System.Text;

public static class MetadataManager
{
	public class FileHeader
	{
		public string FileName { get; set; }
		public long FileSize { get; set; }
		public string CreatedAt { get; set; }
		public string Algorithm { get; set; }
		public string HashAlgorithm { get; set; }
		public string OriginalHash { get; set; }
	}

	public static byte[] CreateHeader(string filePath, string algorithm, string hashValue)
	{
		FileInfo fi = new FileInfo(filePath);
		var header = new FileHeader
		{
			FileName = fi.Name,
			FileSize = fi.Length,
			CreatedAt = fi.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
			Algorithm = algorithm,
			HashAlgorithm = "SHA-2",
			OriginalHash = hashValue
		};

		string jsonString = JsonSerializer.Serialize(header);
		byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonString);

		byte[] lengthPrefix = BitConverter.GetBytes(jsonBytes.Length);

		byte[] finalHeader = new byte[lengthPrefix.Length + jsonBytes.Length];
		Buffer.BlockCopy(lengthPrefix, 0, finalHeader, 0, lengthPrefix.Length);
		Buffer.BlockCopy(jsonBytes, 0, finalHeader, lengthPrefix.Length, jsonBytes.Length);

		return finalHeader;
	}
}