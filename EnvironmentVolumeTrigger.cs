using System;
using UnityEngine;

// Token: 0x02000AA4 RID: 2724
public class EnvironmentVolumeTrigger : MonoBehaviour
{
	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x060054EE RID: 21742 RVA: 0x001E431C File Offset: 0x001E251C
	// (set) Token: 0x060054EF RID: 21743 RVA: 0x001E4324 File Offset: 0x001E2524
	public global::EnvironmentVolume volume { get; private set; }

	// Token: 0x060054F0 RID: 21744 RVA: 0x001E4330 File Offset: 0x001E2530
	public void Awake()
	{
		this.volume = base.gameObject.GetComponent<global::EnvironmentVolume>();
		if (this.volume == null)
		{
			this.volume = base.gameObject.AddComponent<global::EnvironmentVolume>();
			this.volume.Center = this.Center;
			this.volume.Size = this.Size;
		}
		this.volume.UpdateTrigger();
		this.OnVolumeTriggerUpdate();
	}

	// Token: 0x060054F1 RID: 21745 RVA: 0x001E43A0 File Offset: 0x001E25A0
	protected virtual void OnVolumeTriggerUpdate()
	{
	}

	// Token: 0x04004290 RID: 17040
	[HideInInspector]
	public Vector3 Center = Vector3.zero;

	// Token: 0x04004291 RID: 17041
	[HideInInspector]
	public Vector3 Size = Vector3.one;
}
