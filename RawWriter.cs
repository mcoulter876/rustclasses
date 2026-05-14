using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020012BD RID: 4797
public static class RawWriter
{
	// Token: 0x06007017 RID: 28695 RVA: 0x0027BE3C File Offset: 0x0027A03C
	public static void Write(IEnumerable<byte> data, string path)
	{
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				foreach (byte value in data)
				{
					binaryWriter.Write(value);
				}
			}
		}
	}

	// Token: 0x06007018 RID: 28696 RVA: 0x0027BEC0 File Offset: 0x0027A0C0
	public static void Write(IEnumerable<int> data, string path)
	{
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				foreach (int value in data)
				{
					binaryWriter.Write(value);
				}
			}
		}
	}

	// Token: 0x06007019 RID: 28697 RVA: 0x0027BF44 File Offset: 0x0027A144
	public static void Write(IEnumerable<short> data, string path)
	{
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				foreach (short value in data)
				{
					binaryWriter.Write(value);
				}
			}
		}
	}

	// Token: 0x0600701A RID: 28698 RVA: 0x0027BFC8 File Offset: 0x0027A1C8
	public static void Write(IEnumerable<ushort> data, string path)
	{
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				foreach (ushort value in data)
				{
					binaryWriter.Write(value);
				}
			}
		}
	}

	// Token: 0x0600701B RID: 28699 RVA: 0x0027C04C File Offset: 0x0027A24C
	public static void Write(IEnumerable<float> data, string path)
	{
		using (FileStream fileStream = File.Open(path, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				foreach (float value in data)
				{
					binaryWriter.Write(value);
				}
			}
		}
	}
}
