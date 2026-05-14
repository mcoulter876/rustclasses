using System;
using UnityEngine;

// Token: 0x02000E05 RID: 3589
public abstract class ProceduralComponent : MonoBehaviour
{
	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x06006331 RID: 25393 RVA: 0x002322DC File Offset: 0x002304DC
	public virtual bool RunOnCache
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06006332 RID: 25394 RVA: 0x002322E0 File Offset: 0x002304E0
	public bool ShouldRun()
	{
		return (!global::World.Cached || this.RunOnCache) && (this.Mode & global::ProceduralComponent.Realm.Server) != (global::ProceduralComponent.Realm)0;
	}

	// Token: 0x06006333 RID: 25395
	public abstract void Process(uint seed);

	// Token: 0x04005191 RID: 20881
	[InspectorFlags]
	public global::ProceduralComponent.Realm Mode = (global::ProceduralComponent.Realm)(-1);

	// Token: 0x04005192 RID: 20882
	public string Description = "Procedural Component";

	// Token: 0x02000E06 RID: 3590
	public enum Realm
	{
		// Token: 0x04005194 RID: 20884
		Client = 1,
		// Token: 0x04005195 RID: 20885
		Server
	}
}
