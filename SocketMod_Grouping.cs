using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005EB RID: 1515
public class SocketMod_Grouping : global::SocketMod
{
	// Token: 0x06003FBA RID: 16314 RVA: 0x001817CC File Offset: 0x0017F9CC
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.SocketMods = new List<global::SocketMod>();
		foreach (Transform transform in base.transform.GetChildren())
		{
			this.SocketMods.AddRange(transform.GetComponents<global::SocketMod>());
		}
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
	}

	// Token: 0x06003FBB RID: 16315 RVA: 0x00181848 File Offset: 0x0017FA48
	public override bool DoCheck(global::Construction.Placement place)
	{
		if (this.SocketMods == null || this.SocketMods.Count == 0)
		{
			return true;
		}
		using (List<global::SocketMod>.Enumerator enumerator = this.SocketMods.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.DoCheck(place))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04002C27 RID: 11303
	private List<global::SocketMod> SocketMods;
}
