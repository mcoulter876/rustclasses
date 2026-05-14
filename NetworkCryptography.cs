using System;
using Network;

// Token: 0x02000CE7 RID: 3303
public abstract class NetworkCryptography : INetworkCryptography
{
	// Token: 0x06005E1C RID: 24092 RVA: 0x00214BB8 File Offset: 0x00212DB8
	public unsafe ArraySegment<byte> EncryptCopy(Connection connection, ArraySegment<byte> data)
	{
		ArraySegment<byte> src = new ArraySegment<byte>(data.Array, data.Offset, data.Count);
		ArraySegment<byte> result = new ArraySegment<byte>(this.buffer, data.Offset, this.buffer.Length - data.Offset);
		if (data.Offset > 0)
		{
			byte[] array;
			byte* destination;
			if ((array = result.Array) == null || array.Length == 0)
			{
				destination = null;
			}
			else
			{
				destination = &array[0];
			}
			byte[] array2;
			byte* source;
			if ((array2 = data.Array) == null || array2.Length == 0)
			{
				source = null;
			}
			else
			{
				source = &array2[0];
			}
			Buffer.MemoryCopy((void*)source, (void*)destination, (long)result.Array.Length, (long)data.Offset);
			array2 = null;
			array = null;
		}
		this.EncryptionHandler(connection, src, ref result);
		return result;
	}

	// Token: 0x06005E1D RID: 24093 RVA: 0x00214C7C File Offset: 0x00212E7C
	public unsafe ArraySegment<byte> DecryptCopy(Connection connection, ArraySegment<byte> data)
	{
		ArraySegment<byte> src = new ArraySegment<byte>(data.Array, data.Offset, data.Count);
		ArraySegment<byte> result = new ArraySegment<byte>(this.buffer, data.Offset, this.buffer.Length - data.Offset);
		if (data.Offset > 0)
		{
			byte[] array;
			byte* destination;
			if ((array = result.Array) == null || array.Length == 0)
			{
				destination = null;
			}
			else
			{
				destination = &array[0];
			}
			byte[] array2;
			byte* source;
			if ((array2 = data.Array) == null || array2.Length == 0)
			{
				source = null;
			}
			else
			{
				source = &array2[0];
			}
			Buffer.MemoryCopy((void*)source, (void*)destination, (long)result.Array.Length, (long)data.Offset);
			array2 = null;
			array = null;
		}
		this.DecryptionHandler(connection, src, ref result);
		return result;
	}

	// Token: 0x06005E1E RID: 24094 RVA: 0x00214D40 File Offset: 0x00212F40
	public void Encrypt(Connection connection, ref ArraySegment<byte> data)
	{
		ArraySegment<byte> src = new ArraySegment<byte>(data.Array, data.Offset, data.Count);
		ArraySegment<byte> arraySegment = new ArraySegment<byte>(data.Array, data.Offset, data.Array.Length - data.Offset);
		this.EncryptionHandler(connection, src, ref arraySegment);
		data = arraySegment;
	}

	// Token: 0x06005E1F RID: 24095 RVA: 0x00214D9C File Offset: 0x00212F9C
	public void Decrypt(Connection connection, ref ArraySegment<byte> data)
	{
		ArraySegment<byte> src = new ArraySegment<byte>(data.Array, data.Offset, data.Count);
		ArraySegment<byte> arraySegment = new ArraySegment<byte>(data.Array, data.Offset, data.Array.Length - data.Offset);
		this.DecryptionHandler(connection, src, ref arraySegment);
		data = arraySegment;
	}

	// Token: 0x06005E20 RID: 24096
	protected abstract void EncryptionHandler(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst);

	// Token: 0x06005E21 RID: 24097
	protected abstract void DecryptionHandler(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst);

	// Token: 0x04004CF2 RID: 19698
	private byte[] buffer = new byte[8388608];
}
