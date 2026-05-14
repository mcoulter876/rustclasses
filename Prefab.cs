using System;
using UnityEngine;

// Token: 0x02000B13 RID: 2835
public class Prefab<T> : global::Prefab, IComparable<global::Prefab<T>> where T : Component
{
	// Token: 0x06005606 RID: 22022 RVA: 0x001E8DF4 File Offset: 0x001E6FF4
	public Prefab(string name, GameObject prefab, T component, global::GameManager manager, global::PrefabAttribute.Library attribute) : base(name, prefab, manager, attribute)
	{
		this.Component = component;
	}

	// Token: 0x06005607 RID: 22023 RVA: 0x001E8E0C File Offset: 0x001E700C
	public int CompareTo(global::Prefab<T> that)
	{
		return base.CompareTo(that);
	}

	// Token: 0x0400444D RID: 17485
	public T Component;
}
