using System;
using ConVar;
using UnityEngine;

// Token: 0x02000B28 RID: 2856
public class RealmedCollider : global::BasePrefab
{
	// Token: 0x06005669 RID: 22121 RVA: 0x001EABDC File Offset: 0x001E8DDC
	public override void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(process, rootObj, name, serverside, clientside, bundling);
		if (serverside && this.ServerCollider != this.ClientCollider)
		{
			if (ConVar.Tree.simplified_collider)
			{
				if (this.ClientCollider)
				{
					process.RemoveComponent(this.ClientCollider);
					this.ClientCollider = this.ServerCollider;
				}
			}
			else if (this.ServerCollider)
			{
				process.RemoveComponent(this.ServerCollider);
				this.ServerCollider = this.ClientCollider;
			}
		}
		process.RemoveComponent(this);
	}

	// Token: 0x0400449F RID: 17567
	public Collider ServerCollider;

	// Token: 0x040044A0 RID: 17568
	public Collider ClientCollider;
}
