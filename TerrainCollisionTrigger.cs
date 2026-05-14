using System;
using Rust;
using UnityEngine;

// Token: 0x02000DB3 RID: 3507
public class TerrainCollisionTrigger : global::EnvironmentVolumeTrigger
{
	// Token: 0x06006105 RID: 24837 RVA: 0x002268AC File Offset: 0x00224AAC
	protected override void OnVolumeTriggerUpdate()
	{
		global::TerrainMeta.Collision.TerrainIgnoreGrid.AddTrigger(this);
	}

	// Token: 0x06006106 RID: 24838 RVA: 0x002268C0 File Offset: 0x00224AC0
	private void OnDisable()
	{
		if (Rust.Application.isUnloadingWorld)
		{
			return;
		}
		global::TerrainMeta.Collision.TerrainIgnoreGrid.RemoveTrigger(this);
	}

	// Token: 0x06006107 RID: 24839 RVA: 0x002268DC File Offset: 0x00224ADC
	protected void OnTriggerEnter(Collider other)
	{
		if (!global::TerrainMeta.Collision || other.isTrigger)
		{
			return;
		}
		this.UpdateCollider(other, true);
	}

	// Token: 0x06006108 RID: 24840 RVA: 0x002268FC File Offset: 0x00224AFC
	protected void OnTriggerExit(Collider other)
	{
		if (!global::TerrainMeta.Collision || other.isTrigger)
		{
			return;
		}
		this.UpdateCollider(other, false);
	}

	// Token: 0x06006109 RID: 24841 RVA: 0x0022691C File Offset: 0x00224B1C
	private void UpdateCollider(Collider other, bool state)
	{
		global::TerrainMeta.Collision.SetIgnore(other, base.volume.trigger, state);
		global::TerrainCollisionProxy component = other.GetComponent<global::TerrainCollisionProxy>();
		if (component)
		{
			for (int i = 0; i < component.colliders.Length; i++)
			{
				global::TerrainMeta.Collision.SetIgnore(component.colliders[i], base.volume.trigger, state);
			}
		}
	}
}
