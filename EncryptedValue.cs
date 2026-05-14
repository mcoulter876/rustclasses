using System;
using System.Runtime.CompilerServices;

// Token: 0x02000654 RID: 1620
public struct EncryptedValue<[IsUnmanaged] TInner> where TInner : struct, ValueType
{
	// Token: 0x060040B3 RID: 16563 RVA: 0x001876FC File Offset: 0x001858FC
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TInner Get()
	{
		return this._value;
	}

	// Token: 0x060040B4 RID: 16564 RVA: 0x00187704 File Offset: 0x00185904
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Set(TInner value)
	{
		this._value = value;
	}

	// Token: 0x060040B5 RID: 16565 RVA: 0x00187710 File Offset: 0x00185910
	public override string ToString()
	{
		TInner tinner = this.Get();
		return tinner.ToString();
	}

	// Token: 0x060040B6 RID: 16566 RVA: 0x00187734 File Offset: 0x00185934
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator global::EncryptedValue<TInner>(TInner value)
	{
		global::EncryptedValue<TInner> result = default(global::EncryptedValue<TInner>);
		result.Set(value);
		return result;
	}

	// Token: 0x060040B7 RID: 16567 RVA: 0x00187754 File Offset: 0x00185954
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator TInner(global::EncryptedValue<TInner> encrypted)
	{
		return encrypted.Get();
	}

	// Token: 0x04002D85 RID: 11653
	private TInner _value;

	// Token: 0x04002D86 RID: 11654
	private int _padding;
}
