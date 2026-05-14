using System;

// Token: 0x02000FE0 RID: 4064
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class SoftRequireComponent : Attribute
{
	// Token: 0x060069D7 RID: 27095 RVA: 0x002687F0 File Offset: 0x002669F0
	public SoftRequireComponent(Type requiredComponent)
	{
		this.m_Type0 = requiredComponent;
	}

	// Token: 0x060069D8 RID: 27096 RVA: 0x00268800 File Offset: 0x00266A00
	public SoftRequireComponent(Type requiredComponent, Type requiredComponent2)
	{
		this.m_Type0 = requiredComponent;
		this.m_Type1 = requiredComponent2;
	}

	// Token: 0x060069D9 RID: 27097 RVA: 0x00268818 File Offset: 0x00266A18
	public SoftRequireComponent(Type requiredComponent, Type requiredComponent2, Type requiredComponent3)
	{
		this.m_Type0 = requiredComponent;
		this.m_Type1 = requiredComponent2;
		this.m_Type2 = requiredComponent3;
	}

	// Token: 0x04005A23 RID: 23075
	public Type m_Type0;

	// Token: 0x04005A24 RID: 23076
	public Type m_Type1;

	// Token: 0x04005A25 RID: 23077
	public Type m_Type2;
}
