using System;
using UnityEngine;

// Token: 0x02000D3C RID: 3388
[Serializable]
public sealed class ByteQuadtree
{
	// Token: 0x06005F20 RID: 24352 RVA: 0x0021AE68 File Offset: 0x00219068
	public void UpdateValues(byte[] baseValues)
	{
		this.size = Mathf.RoundToInt(Mathf.Sqrt((float)baseValues.Length));
		this.levels = Mathf.RoundToInt(Mathf.Max(Mathf.Log((float)this.size, 2f), 0f)) + 1;
		this.values = new global::ByteMap[this.levels];
		this.values[0] = new global::ByteMap(this.size, baseValues, 1);
		for (int i = 1; i < this.levels; i++)
		{
			global::ByteMap byteMap = this.values[i - 1];
			global::ByteMap byteMap2 = this.values[i] = this.CreateLevel(i);
			for (int j = 0; j < byteMap2.Size; j++)
			{
				for (int k = 0; k < byteMap2.Size; k++)
				{
					byteMap2[k, j] = byteMap[2 * k, 2 * j] + byteMap[2 * k + 1, 2 * j] + byteMap[2 * k, 2 * j + 1] + byteMap[2 * k + 1, 2 * j + 1];
				}
			}
		}
	}

	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x06005F21 RID: 24353 RVA: 0x0021AF84 File Offset: 0x00219184
	public int Size
	{
		get
		{
			return this.size;
		}
	}

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x06005F22 RID: 24354 RVA: 0x0021AF8C File Offset: 0x0021918C
	public global::ByteQuadtree.Element Root
	{
		get
		{
			return new global::ByteQuadtree.Element(this, 0, 0, this.levels - 1);
		}
	}

	// Token: 0x06005F23 RID: 24355 RVA: 0x0021AFA0 File Offset: 0x002191A0
	private global::ByteMap CreateLevel(int level)
	{
		int num = 1 << this.levels - level - 1;
		int bytes = 1 + (level + 3) / 4;
		return new global::ByteMap(num, bytes);
	}

	// Token: 0x04004E16 RID: 19990
	[SerializeField]
	private int size;

	// Token: 0x04004E17 RID: 19991
	[SerializeField]
	private int levels;

	// Token: 0x04004E18 RID: 19992
	[SerializeField]
	private global::ByteMap[] values;

	// Token: 0x02000D3D RID: 3389
	public struct Element
	{
		// Token: 0x06005F25 RID: 24357 RVA: 0x0021AFD4 File Offset: 0x002191D4
		public Element(global::ByteQuadtree source, int x, int y, int level)
		{
			this.source = source;
			this.x = x;
			this.y = y;
			this.level = level;
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06005F26 RID: 24358 RVA: 0x0021AFF4 File Offset: 0x002191F4
		public bool IsLeaf
		{
			get
			{
				return this.level == 0;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06005F27 RID: 24359 RVA: 0x0021B000 File Offset: 0x00219200
		public bool IsRoot
		{
			get
			{
				return this.level == this.source.levels - 1;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06005F28 RID: 24360 RVA: 0x0021B018 File Offset: 0x00219218
		public int ByteMap
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06005F29 RID: 24361 RVA: 0x0021B020 File Offset: 0x00219220
		public uint Value
		{
			get
			{
				return this.source.values[this.level][this.x, this.y];
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06005F2A RID: 24362 RVA: 0x0021B048 File Offset: 0x00219248
		public Vector2 Coords
		{
			get
			{
				return new Vector2((float)this.x, (float)this.y);
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06005F2B RID: 24363 RVA: 0x0021B060 File Offset: 0x00219260
		public int Depth
		{
			get
			{
				return this.source.levels - this.level - 1;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06005F2C RID: 24364 RVA: 0x0021B078 File Offset: 0x00219278
		public global::ByteQuadtree.Element Parent
		{
			get
			{
				if (this.IsRoot)
				{
					throw new Exception("Element is the root and therefore has no parent.");
				}
				return new global::ByteQuadtree.Element(this.source, this.x / 2, this.y / 2, this.level + 1);
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06005F2D RID: 24365 RVA: 0x0021B0B0 File Offset: 0x002192B0
		public global::ByteQuadtree.Element Child1
		{
			get
			{
				if (this.IsLeaf)
				{
					throw new Exception("Element is a leaf and therefore has no children.");
				}
				return new global::ByteQuadtree.Element(this.source, this.x * 2, this.y * 2, this.level - 1);
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06005F2E RID: 24366 RVA: 0x0021B0E8 File Offset: 0x002192E8
		public global::ByteQuadtree.Element Child2
		{
			get
			{
				if (this.IsLeaf)
				{
					throw new Exception("Element is a leaf and therefore has no children.");
				}
				return new global::ByteQuadtree.Element(this.source, this.x * 2 + 1, this.y * 2, this.level - 1);
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06005F2F RID: 24367 RVA: 0x0021B124 File Offset: 0x00219324
		public global::ByteQuadtree.Element Child3
		{
			get
			{
				if (this.IsLeaf)
				{
					throw new Exception("Element is a leaf and therefore has no children.");
				}
				return new global::ByteQuadtree.Element(this.source, this.x * 2, this.y * 2 + 1, this.level - 1);
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06005F30 RID: 24368 RVA: 0x0021B160 File Offset: 0x00219360
		public global::ByteQuadtree.Element Child4
		{
			get
			{
				if (this.IsLeaf)
				{
					throw new Exception("Element is a leaf and therefore has no children.");
				}
				return new global::ByteQuadtree.Element(this.source, this.x * 2 + 1, this.y * 2 + 1, this.level - 1);
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06005F31 RID: 24369 RVA: 0x0021B19C File Offset: 0x0021939C
		public global::ByteQuadtree.Element MaxChild
		{
			get
			{
				global::ByteQuadtree.Element child = this.Child1;
				global::ByteQuadtree.Element child2 = this.Child2;
				global::ByteQuadtree.Element child3 = this.Child3;
				global::ByteQuadtree.Element child4 = this.Child4;
				uint value = child.Value;
				uint value2 = child2.Value;
				uint value3 = child3.Value;
				uint value4 = child4.Value;
				if (value >= value2 && value >= value3 && value >= value4)
				{
					return child;
				}
				if (value2 >= value3 && value2 >= value4)
				{
					return child2;
				}
				if (value3 >= value4)
				{
					return child3;
				}
				return child4;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06005F32 RID: 24370 RVA: 0x0021B214 File Offset: 0x00219414
		public global::ByteQuadtree.Element RandChild
		{
			get
			{
				global::ByteQuadtree.Element child = this.Child1;
				global::ByteQuadtree.Element child2 = this.Child2;
				global::ByteQuadtree.Element child3 = this.Child3;
				global::ByteQuadtree.Element child4 = this.Child4;
				uint value = child.Value;
				uint value2 = child2.Value;
				uint value3 = child3.Value;
				uint value4 = child4.Value;
				float num = value + value2 + value3 + value4;
				float value5 = UnityEngine.Random.value;
				if (value / num >= value5)
				{
					return child;
				}
				if ((value + value2) / num >= value5)
				{
					return child2;
				}
				if ((value + value2 + value3) / num >= value5)
				{
					return child3;
				}
				return child4;
			}
		}

		// Token: 0x04004E19 RID: 19993
		private global::ByteQuadtree source;

		// Token: 0x04004E1A RID: 19994
		private int x;

		// Token: 0x04004E1B RID: 19995
		private int y;

		// Token: 0x04004E1C RID: 19996
		private int level;
	}
}
