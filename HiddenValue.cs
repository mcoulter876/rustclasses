using System;
using System.Runtime.CompilerServices;
using Facepunch;

// Token: 0x02000657 RID: 1623
public sealed class HiddenValue<T> : IDisposable where T : class
{
	// Token: 0x060040BC RID: 16572 RVA: 0x0018780C File Offset: 0x00185A0C
	public HiddenValue() : this(default(T))
	{
	}

	// Token: 0x060040BD RID: 16573 RVA: 0x00187828 File Offset: 0x00185A28
	public HiddenValue(T value)
	{
		this._value = value;
	}

	// Token: 0x060040BE RID: 16574 RVA: 0x00187838 File Offset: 0x00185A38
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T Get()
	{
		return this._value;
	}

	// Token: 0x060040BF RID: 16575 RVA: 0x00187840 File Offset: 0x00185A40
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public global::HiddenValue<T> Set(T value)
	{
		this._value = value;
		return this;
	}

	// Token: 0x060040C0 RID: 16576 RVA: 0x0018784C File Offset: 0x00185A4C
	public void Dispose()
	{
		this._value = default(T);
		global::HiddenValue<T> hiddenValue = this;
		Pool.FreeUnsafe<global::HiddenValue<T>>(ref hiddenValue);
	}

	// Token: 0x04002D8F RID: 11663
	private T _value;
}
