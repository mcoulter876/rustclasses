using System;
using UnityEngine;

// Token: 0x02000B84 RID: 2948
public class TriggerNotifyEntity : global::TriggerBase, IPrefabPreProcess
{
	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x0600586B RID: 22635 RVA: 0x001F4014 File Offset: 0x001F2214
	public bool HasContents
	{
		get
		{
			return this.contents != null && this.contents.Count > 0;
		}
	}

	// Token: 0x0600586C RID: 22636 RVA: 0x001F4030 File Offset: 0x001F2230
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (this.toNotify != null || (this.notifyTarget != null && this.notifyTarget.TryGetComponent<global::INotifyEntityTrigger>(out this.toNotify)))
		{
			this.toNotify.OnEntityEnter(ent);
		}
	}

	// Token: 0x0600586D RID: 22637 RVA: 0x001F4070 File Offset: 0x001F2270
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		base.OnEntityLeave(ent);
		if (this.toNotify != null || (this.notifyTarget != null && this.notifyTarget.TryGetComponent<global::INotifyEntityTrigger>(out this.toNotify)))
		{
			this.toNotify.OnEntityLeave(ent);
		}
	}

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x0600586E RID: 22638 RVA: 0x001F40B0 File Offset: 0x001F22B0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600586F RID: 22639 RVA: 0x001F40B4 File Offset: 0x001F22B4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if ((!clientside || !this.runClientside) && (!serverside || !this.runServerside))
		{
			preProcess.RemoveComponent(this);
		}
	}

	// Token: 0x04004628 RID: 17960
	public GameObject notifyTarget;

	// Token: 0x04004629 RID: 17961
	private global::INotifyEntityTrigger toNotify;

	// Token: 0x0400462A RID: 17962
	public bool runClientside = true;

	// Token: 0x0400462B RID: 17963
	public bool runServerside = true;
}
