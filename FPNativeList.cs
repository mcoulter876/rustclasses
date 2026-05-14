using System;
using Unity.Collections;
using UnityEngine;

namespace Facepunch
{
	// Token: 0x020015D8 RID: 5592
	public class FPNativeList<T> : Pool.IPooled where T : struct
	{
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06007C51 RID: 31825 RVA: 0x002BE0F8 File Offset: 0x002BC2F8
		public NativeArray<T> Array
		{
			get
			{
				return this._array;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06007C52 RID: 31826 RVA: 0x002BE100 File Offset: 0x002BC300
		public int Count
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06007C53 RID: 31827 RVA: 0x002BE108 File Offset: 0x002BC308
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x17000A44 RID: 2628
		public T this[int index]
		{
			get
			{
				return this._array[index];
			}
			set
			{
				this._array[index] = value;
			}
		}

		// Token: 0x06007C56 RID: 31830 RVA: 0x002BE130 File Offset: 0x002BC330
		public void Add(T item)
		{
			this.EnsureCapacity(this._length + 1);
			int length = this._length;
			this._length = length + 1;
			this._array[length] = item;
		}

		// Token: 0x06007C57 RID: 31831 RVA: 0x002BE168 File Offset: 0x002BC368
		public void RemoveLast()
		{
			this._length--;
			this._array[this._length] = default(T);
		}

		// Token: 0x06007C58 RID: 31832 RVA: 0x002BE1A0 File Offset: 0x002BC3A0
		public void SetLength(int newLength)
		{
			if (newLength > this._length)
			{
				this.EnsureCapacity(newLength);
				return;
			}
			this._length = newLength;
		}

		// Token: 0x06007C59 RID: 31833 RVA: 0x002BE1BC File Offset: 0x002BC3BC
		public void Clear()
		{
			for (int i = 0; i < this._array.Length; i++)
			{
				this._array[i] = default(T);
			}
			this._length = 0;
		}

		// Token: 0x06007C5A RID: 31834 RVA: 0x002BE1FC File Offset: 0x002BC3FC
		public void Resize(int count)
		{
			if (this._array.IsCreated)
			{
				this._array.Dispose();
			}
			this._array = new NativeArray<T>(count, Allocator.Persistent, NativeArrayOptions.ClearMemory);
			this._length = count;
		}

		// Token: 0x06007C5B RID: 31835 RVA: 0x002BE22C File Offset: 0x002BC42C
		public void EnsureCapacity(int requiredCapacity)
		{
			if (!this._array.IsCreated || this._array.Length < requiredCapacity)
			{
				this._capacity = Mathf.Max(this._array.Length * 2, requiredCapacity);
				NativeArray<T> array = new NativeArray<T>(this._capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
				if (this._array.IsCreated)
				{
					this._array.CopyTo(array.GetSubArray(0, this._array.Length));
					this._array.Dispose();
				}
				this._array = array;
			}
		}

		// Token: 0x06007C5C RID: 31836 RVA: 0x002BE2BC File Offset: 0x002BC4BC
		public void EnterPool()
		{
			if (this._array.IsCreated)
			{
				this._array.Dispose();
			}
			this._array = default(NativeArray<T>);
			this._length = 0;
			this._capacity = 0;
		}

		// Token: 0x06007C5D RID: 31837 RVA: 0x002BE2F0 File Offset: 0x002BC4F0
		public void LeavePool()
		{
		}

		// Token: 0x0400773E RID: 30526
		private NativeArray<T> _array;

		// Token: 0x0400773F RID: 30527
		private int _length;

		// Token: 0x04007740 RID: 30528
		private int _capacity;
	}
}
