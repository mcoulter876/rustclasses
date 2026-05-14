using System;
using UnityEngine;

// Token: 0x02000D3B RID: 3387
[Serializable]
public class ByteMap
{
	// Token: 0x06005F1B RID: 24347 RVA: 0x0021AC4C File Offset: 0x00218E4C
	public ByteMap(int size, int bytes = 1)
	{
		this.size = size;
		this.bytes = bytes;
		this.values = new byte[bytes * size * size];
	}

	// Token: 0x06005F1C RID: 24348 RVA: 0x0021AC74 File Offset: 0x00218E74
	public ByteMap(int size, byte[] values, int bytes = 1)
	{
		this.size = size;
		this.bytes = bytes;
		this.values = values;
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06005F1D RID: 24349 RVA: 0x0021AC94 File Offset: 0x00218E94
	public int Size
	{
		get
		{
			return this.size;
		}
	}

	// Token: 0x1700075A RID: 1882
	public uint this[int x, int y]
	{
		get
		{
			int num = y * this.bytes * this.size + x * this.bytes;
			switch (this.bytes)
			{
			case 1:
				return (uint)this.values[num];
			case 2:
			{
				uint num2 = (uint)this.values[num];
				uint num3 = (uint)this.values[num + 1];
				return num2 << 8 | num3;
			}
			case 3:
			{
				uint num4 = (uint)this.values[num];
				uint num3 = (uint)this.values[num + 1];
				uint num5 = (uint)this.values[num + 2];
				return num4 << 16 | num3 << 8 | num5;
			}
			default:
			{
				uint num6 = (uint)this.values[num];
				uint num3 = (uint)this.values[num + 1];
				uint num5 = (uint)this.values[num + 2];
				uint num7 = (uint)this.values[num + 3];
				return num6 << 24 | num3 << 16 | num5 << 8 | num7;
			}
			}
		}
		set
		{
			int num = y * this.bytes * this.size + x * this.bytes;
			switch (this.bytes)
			{
			case 1:
				this.values[num] = (byte)(value & 255U);
				return;
			case 2:
				this.values[num] = (byte)(value >> 8 & 255U);
				this.values[num + 1] = (byte)(value & 255U);
				return;
			case 3:
				this.values[num] = (byte)(value >> 16 & 255U);
				this.values[num + 1] = (byte)(value >> 8 & 255U);
				this.values[num + 2] = (byte)(value & 255U);
				return;
			default:
				this.values[num] = (byte)(value >> 24 & 255U);
				this.values[num + 1] = (byte)(value >> 16 & 255U);
				this.values[num + 2] = (byte)(value >> 8 & 255U);
				this.values[num + 3] = (byte)(value & 255U);
				return;
			}
		}
	}

	// Token: 0x04004E13 RID: 19987
	[SerializeField]
	private int size;

	// Token: 0x04004E14 RID: 19988
	[SerializeField]
	private int bytes;

	// Token: 0x04004E15 RID: 19989
	[SerializeField]
	private byte[] values;
}
