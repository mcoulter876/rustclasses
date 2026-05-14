using System;
using UnityEngine;

// Token: 0x02000B82 RID: 2946
public class TriggerNotify : global::TriggerBase, IPrefabPreProcess
{
	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x06005863 RID: 22627 RVA: 0x001F3F38 File Offset: 0x001F2138
	public bool HasContents
	{
		get
		{
			return this.contents != null && this.contents.Count > 0;
		}
	}

	// Token: 0x06005864 RID: 22628 RVA: 0x001F3F54 File Offset: 0x001F2154
	internal override void OnObjects()
	{
		base.OnObjects();
		if (this.toNotify != null || (this.notifyTarget != null && this.notifyTarget.TryGetComponent<global::INotifyTrigger>(out this.toNotify)))
		{
			this.toNotify.OnObjects(this);
		}
	}

	// Token: 0x06005865 RID: 22629 RVA: 0x001F3F94 File Offset: 0x001F2194
	internal override void OnEmpty()
	{
		base.OnEmpty();
		if (this.toNotify != null || (this.notifyTarget != null && this.notifyTarget.TryGetComponent<global::INotifyTrigger>(out this.toNotify)))
		{
			this.toNotify.OnEmpty();
		}
	}

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x06005866 RID: 22630 RVA: 0x001F3FD0 File Offset: 0x001F21D0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005867 RID: 22631 RVA: 0x001F3FD4 File Offset: 0x001F21D4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if ((!clientside || !this.runClientside) && (!serverside || !this.runServerside))
		{
			preProcess.RemoveComponent(this);
		}
	}

	// Token: 0x04004624 RID: 17956
	public GameObject notifyTarget;

	// Token: 0x04004625 RID: 17957
	private global::INotifyTrigger toNotify;

	// Token: 0x04004626 RID: 17958
	public bool runClientside = true;

	// Token: 0x04004627 RID: 17959
	public bool runServerside = true;
}
