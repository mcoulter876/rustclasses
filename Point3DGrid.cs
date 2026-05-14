using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;

namespace Facepunch.MarchingCubes
{
	// Token: 0x020015F0 RID: 5616
	[GenerateTestsForBurstCompatibility]
	public struct Point3DGrid : IDisposable
	{
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06007CA7 RID: 31911 RVA: 0x002C0F8C File Offset: 0x002BF18C
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06007CA8 RID: 31912 RVA: 0x002C0F94 File Offset: 0x002BF194
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06007CA9 RID: 31913 RVA: 0x002C0F9C File Offset: 0x002BF19C
		public int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06007CAA RID: 31914 RVA: 0x002C0FA4 File Offset: 0x002BF1A4
		public int Length
		{
			get
			{
				return this._array.Length;
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06007CAB RID: 31915 RVA: 0x002C0FB4 File Offset: 0x002BF1B4
		public int3 Bounds
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x06007CAC RID: 31916 RVA: 0x002C0FBC File Offset: 0x002BF1BC
		public Point3DGrid(int width, int height, int depth)
		{
			this._width = width;
			this._height = height;
			this._depth = depth;
			this._bounds = new int3(this._width, this._height, this._depth);
			this._widthHeight = this._width * this._height;
			this._array = new NativeBitArray(this._widthHeight * this._depth, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this._hasDisposed = false;
		}

		// Token: 0x06007CAD RID: 31917 RVA: 0x002C1034 File Offset: 0x002BF234
		public void Clear()
		{
			this._array.Clear();
		}

		// Token: 0x06007CAE RID: 31918 RVA: 0x002C1050 File Offset: 0x002BF250
		public void CopyToByteArray(ref byte[] arr)
		{
			NativeArray<byte> nativeArray = this._array.AsNativeArray<byte>();
			if (arr.Length < nativeArray.Length)
			{
				arr = new byte[nativeArray.Length];
			}
			nativeArray.CopyTo(arr);
		}

		// Token: 0x06007CAF RID: 31919 RVA: 0x002C1090 File Offset: 0x002BF290
		public unsafe void CopyFromByteArray(byte[] arr, int count)
		{
			NativeArray<byte> nativeArray = this._array.AsNativeArray<byte>();
			if (count != nativeArray.Length)
			{
				Debug.LogError("Trying to load non-matching sized grid");
				return;
			}
			fixed (byte[] array = arr)
			{
				byte* source;
				if (arr == null || array.Length == 0)
				{
					source = null;
				}
				else
				{
					source = &array[0];
				}
				UnsafeUtility.MemCpy(nativeArray.GetUnsafePtr<byte>(), (void*)source, (long)(count * UnsafeUtility.SizeOf<byte>()));
			}
		}

		// Token: 0x06007CB0 RID: 31920 RVA: 0x002C10F0 File Offset: 0x002BF2F0
		public void CopyFromNativeBitArray(ref NativeBitArray other)
		{
			this._array.Copy(0, ref other, 0, this._array.Length);
		}

		// Token: 0x06007CB1 RID: 31921 RVA: 0x002C111C File Offset: 0x002BF31C
		public bool InBounds(int3 p)
		{
			return !math.any(p < 0) && !math.any(p >= this._bounds);
		}

		// Token: 0x06007CB2 RID: 31922 RVA: 0x002C1144 File Offset: 0x002BF344
		public bool InBoundsNotTouching(int3 p)
		{
			return !math.any(p < 1) && !math.any(p >= this._bounds - new int3(1));
		}

		// Token: 0x06007CB3 RID: 31923 RVA: 0x002C1178 File Offset: 0x002BF378
		public int ToIndex(int3 p)
		{
			return this.ToIndex(p.x, p.y, p.z);
		}

		// Token: 0x06007CB4 RID: 31924 RVA: 0x002C1194 File Offset: 0x002BF394
		public int ToIndex(int x, int y, int z)
		{
			return x + y * this.Width + z * this._widthHeight;
		}

		// Token: 0x17000A52 RID: 2642
		public bool this[int directIndex]
		{
			get
			{
				return this._array.IsSet(directIndex);
			}
			set
			{
				this._array.Set(directIndex, value);
			}
		}

		// Token: 0x17000A53 RID: 2643
		public bool this[int x, int y, int z]
		{
			get
			{
				return this._array.IsSet(this.ToIndex(x, y, z));
			}
			set
			{
				this._array.Set(this.ToIndex(x, y, z), value);
			}
		}

		// Token: 0x17000A54 RID: 2644
		public bool this[int3 p]
		{
			get
			{
				return this[p.x, p.y, p.z];
			}
			set
			{
				this[p.x, p.y, p.z] = value;
			}
		}

		// Token: 0x06007CBB RID: 31931 RVA: 0x002C126C File Offset: 0x002BF46C
		public float Sample(int3 localPosition)
		{
			if (!this[localPosition])
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x06007CBC RID: 31932 RVA: 0x002C1284 File Offset: 0x002BF484
		public void Dispose()
		{
			if (this._hasDisposed)
			{
				return;
			}
			this._array.Dispose();
			this._hasDisposed = true;
		}

		// Token: 0x040077BB RID: 30651
		private readonly NativeBitArray _array;

		// Token: 0x040077BC RID: 30652
		private readonly int _width;

		// Token: 0x040077BD RID: 30653
		private readonly int _height;

		// Token: 0x040077BE RID: 30654
		private readonly int _depth;

		// Token: 0x040077BF RID: 30655
		private readonly int3 _bounds;

		// Token: 0x040077C0 RID: 30656
		private readonly int _widthHeight;

		// Token: 0x040077C1 RID: 30657
		private bool _hasDisposed;
	}
}
