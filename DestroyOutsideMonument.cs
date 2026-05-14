using System;
using UnityEngine;

// Token: 0x02000847 RID: 2119
public class DestroyOutsideMonument : FacepunchBehaviour
{
	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x06004926 RID: 18726 RVA: 0x001AC95C File Offset: 0x001AAB5C
	private Vector3 OurPos
	{
		get
		{
			return this.baseCombatEntity.transform.position;
		}
	}

	// Token: 0x06004927 RID: 18727 RVA: 0x001AC970 File Offset: 0x001AAB70
	protected void OnEnable()
	{
		if (this.ourMonument == null)
		{
			this.ourMonument = this.GetOurMonument();
		}
		if (this.ourMonument == null)
		{
			base.Invoke(new Action(this.DoOutsideMonument), 0.5f);
			return;
		}
		base.InvokeRandomized(new Action(this.CheckPosition), this.checkEvery, this.checkEvery, this.checkEvery * 0.1f);
	}

	// Token: 0x06004928 RID: 18728 RVA: 0x001AC9E8 File Offset: 0x001AABE8
	protected void OnDisable()
	{
		base.CancelInvoke(new Action(this.CheckPosition));
	}

	// Token: 0x06004929 RID: 18729 RVA: 0x001AC9FC File Offset: 0x001AABFC
	private global::MonumentInfo GetOurMonument()
	{
		foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
		{
			if (monumentInfo.IsInBounds(this.OurPos))
			{
				return monumentInfo;
			}
		}
		return null;
	}

	// Token: 0x0600492A RID: 18730 RVA: 0x001ACA64 File Offset: 0x001AAC64
	private void CheckPosition()
	{
		if (this.ourMonument == null)
		{
			this.DoOutsideMonument();
		}
		if (!this.ourMonument.IsInBounds(this.OurPos))
		{
			this.DoOutsideMonument();
		}
	}

	// Token: 0x0600492B RID: 18731 RVA: 0x001ACA94 File Offset: 0x001AAC94
	private void DoOutsideMonument()
	{
		this.baseCombatEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x0400355F RID: 13663
	[SerializeField]
	private global::BaseCombatEntity baseCombatEntity;

	// Token: 0x04003560 RID: 13664
	[SerializeField]
	private float checkEvery = 10f;

	// Token: 0x04003561 RID: 13665
	private global::MonumentInfo ourMonument;
}
