using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000DCD RID: 3533
public abstract class TerrainMap<[IsUnmanaged] T> : global::TerrainMap, IDisposable where T : struct, ValueType
{
	// Token: 0x060061BF RID: 25023 RVA: 0x0022A724 File Offset: 0x00228924
	public void InitArrays(int size)
	{
		this.src = (this.dst = new NativeArray<T>(size, Allocator.Persistent, NativeArrayOptions.ClearMemory));
	}

	// Token: 0x060061C0 RID: 25024 RVA: 0x0022A748 File Offset: 0x00228948
	public void Push()
	{
		if (this.src != this.dst)
		{
			return;
		}
		Debug.Assert(this.src == this.dst);
		this.dst = new NativeArray<T>(this.src, Allocator.Persistent);
	}

	// Token: 0x060061C1 RID: 25025 RVA: 0x0022A788 File Offset: 0x00228988
	public void Pop()
	{
		if (this.src == this.dst)
		{
			return;
		}
		Debug.Assert(this.src.IsCreated);
		Debug.Assert(this.dst.IsCreated);
		this.src.CopyFrom(this.dst);
		Debug.Assert(this.src != this.dst);
		this.dst.Dispose();
		this.dst = this.src;
	}

	// Token: 0x060061C2 RID: 25026 RVA: 0x0022A808 File Offset: 0x00228A08
	public IEnumerable<T> ToEnumerable()
	{
		return this.src;
	}

	// Token: 0x060061C3 RID: 25027 RVA: 0x0022A818 File Offset: 0x00228A18
	public int BytesPerElement()
	{
		return UnsafeUtility.SizeOf<T>();
	}

	// Token: 0x060061C4 RID: 25028 RVA: 0x0022A820 File Offset: 0x00228A20
	public long GetMemoryUsage()
	{
		return (long)this.BytesPerElement() * (long)this.src.Length;
	}

	// Token: 0x060061C5 RID: 25029 RVA: 0x0022A838 File Offset: 0x00228A38
	public byte[] ToByteArray()
	{
		return this.src.Reinterpret<byte>(UnsafeUtility.SizeOf<T>()).ToArray();
	}

	// Token: 0x060061C6 RID: 25030 RVA: 0x0022A860 File Offset: 0x00228A60
	public void FromByteArray(byte[] dat)
	{
		if (dat == null)
		{
			throw new ArgumentNullException("dat");
		}
		if (!this.dst.IsCreated)
		{
			throw new InvalidOperationException("Destination NativeArray is not created");
		}
		int expectedTypeSize = UnsafeUtility.SizeOf<T>();
		NativeSlice<byte> nativeSlice = new NativeSlice<byte>(this.dst.Reinterpret<byte>(expectedTypeSize), 0, dat.Length);
		nativeSlice.CopyFrom(dat);
	}

	// Token: 0x060061C7 RID: 25031 RVA: 0x0022A8B8 File Offset: 0x00228AB8
	public void OnDestroy()
	{
		this.Dispose();
	}

	// Token: 0x060061C8 RID: 25032 RVA: 0x0022A8C0 File Offset: 0x00228AC0
	public virtual void Dispose()
	{
		if (this.src != this.dst)
		{
			if (this.src.IsCreated)
			{
				this.src.Dispose();
			}
			if (this.dst.IsCreated)
			{
				this.dst.Dispose();
				return;
			}
		}
		else if (this.src.IsCreated)
		{
			this.src.Dispose();
		}
	}

	// Token: 0x04005098 RID: 20632
	internal NativeArray<T> src;

	// Token: 0x04005099 RID: 20633
	internal NativeArray<T> dst;
}
