using System;

// Token: 0x02000631 RID: 1585
public abstract class ComponentInfo<T> : global::ComponentInfo
{
	// Token: 0x0600406A RID: 16490 RVA: 0x00185F3C File Offset: 0x0018413C
	public void Initialize(T source)
	{
		this.component = source;
		this.Setup();
	}

	// Token: 0x04002D3A RID: 11578
	public T component;
}
