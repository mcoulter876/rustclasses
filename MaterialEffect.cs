using System;
using UnityEngine;

// Token: 0x02000C78 RID: 3192
[CreateAssetMenu(menuName = "Rust/MaterialEffect")]
public class MaterialEffect : ScriptableObject
{
	// Token: 0x06005C72 RID: 23666 RVA: 0x0020B2CC File Offset: 0x002094CC
	public global::MaterialEffect.Entry GetEntryFromMaterial(PhysicMaterial mat)
	{
		foreach (global::MaterialEffect.Entry entry in this.Entries)
		{
			if (entry.Material == mat)
			{
				return entry;
			}
		}
		return null;
	}

	// Token: 0x06005C73 RID: 23667 RVA: 0x0020B304 File Offset: 0x00209504
	public global::MaterialEffect.Entry GetWaterEntry()
	{
		if (this.waterFootstepIndex == -1)
		{
			for (int i = 0; i < this.Entries.Length; i++)
			{
				if (this.Entries[i].Material.name == "Water")
				{
					this.waterFootstepIndex = i;
					break;
				}
			}
		}
		if (this.waterFootstepIndex != -1)
		{
			return this.Entries[this.waterFootstepIndex];
		}
		Debug.LogWarning("Unable to find water effect for :" + base.name);
		return null;
	}

	// Token: 0x06005C74 RID: 23668 RVA: 0x0020B384 File Offset: 0x00209584
	public void SpawnOnRay(Ray ray, int mask, float length = 0.5f, Vector3 forward = default(Vector3), float speed = 0f)
	{
		RaycastHit raycastHit;
		if (!global::GamePhysics.Trace(ray, 0f, out raycastHit, length, mask, QueryTriggerInteraction.UseGlobal, null))
		{
			global::Effect.client.Run(this.DefaultEffect.resourcePath, ray.origin, ray.direction * -1f, forward, global::Effect.Type.Generic, 0);
			if (this.DefaultSoundDefinition != null)
			{
				this.PlaySound(this.DefaultSoundDefinition, raycastHit.point, speed);
			}
			return;
		}
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(ray.origin, true, false, null);
		if (!waterInfo.isValid)
		{
			PhysicMaterial materialAt = raycastHit.collider.GetMaterialAt(raycastHit.point);
			global::MaterialEffect.Entry entryFromMaterial = this.GetEntryFromMaterial(materialAt);
			if (entryFromMaterial == null)
			{
				global::Effect.client.Run(this.DefaultEffect.resourcePath, raycastHit.point, raycastHit.normal, forward, global::Effect.Type.Generic, 0);
				if (this.DefaultSoundDefinition != null)
				{
					this.PlaySound(this.DefaultSoundDefinition, raycastHit.point, speed);
					return;
				}
			}
			else
			{
				global::Effect.client.Run(entryFromMaterial.Effect.resourcePath, raycastHit.point, raycastHit.normal, forward, global::Effect.Type.Generic, 0);
				if (entryFromMaterial.SoundDefinition != null)
				{
					this.PlaySound(entryFromMaterial.SoundDefinition, raycastHit.point, speed);
				}
			}
			return;
		}
		Vector3 vector = new Vector3(ray.origin.x, waterInfo.surfaceLevel, ray.origin.z);
		global::MaterialEffect.Entry waterEntry = this.GetWaterEntry();
		if (this.submergedWaterDepth > 0f && waterInfo.currentDepth >= this.submergedWaterDepth)
		{
			waterEntry = this.submergedWaterEntry;
		}
		else if (this.deepWaterDepth > 0f && waterInfo.currentDepth >= this.deepWaterDepth)
		{
			waterEntry = this.deepWaterEntry;
		}
		if (waterEntry == null)
		{
			return;
		}
		global::Effect.client.Run(waterEntry.Effect.resourcePath, vector, Vector3.up, default(Vector3), global::Effect.Type.Generic, 0);
		if (waterEntry.SoundDefinition != null)
		{
			this.PlaySound(waterEntry.SoundDefinition, vector, speed);
		}
	}

	// Token: 0x06005C75 RID: 23669 RVA: 0x0020B578 File Offset: 0x00209778
	public void PlaySound(global::SoundDefinition definition, Vector3 position, float velocity = 0f)
	{
	}

	// Token: 0x04004AC5 RID: 19141
	public global::GameObjectRef DefaultEffect;

	// Token: 0x04004AC6 RID: 19142
	public global::SoundDefinition DefaultSoundDefinition;

	// Token: 0x04004AC7 RID: 19143
	public global::MaterialEffect.Entry[] Entries;

	// Token: 0x04004AC8 RID: 19144
	public int waterFootstepIndex = -1;

	// Token: 0x04004AC9 RID: 19145
	public global::MaterialEffect.Entry deepWaterEntry;

	// Token: 0x04004ACA RID: 19146
	public float deepWaterDepth = -1f;

	// Token: 0x04004ACB RID: 19147
	public global::MaterialEffect.Entry submergedWaterEntry;

	// Token: 0x04004ACC RID: 19148
	public float submergedWaterDepth = -1f;

	// Token: 0x04004ACD RID: 19149
	public bool ScaleVolumeWithSpeed;

	// Token: 0x04004ACE RID: 19150
	public AnimationCurve SpeedGainCurve;

	// Token: 0x02000C79 RID: 3193
	[Serializable]
	public class Entry
	{
		// Token: 0x04004ACF RID: 19151
		public PhysicMaterial Material;

		// Token: 0x04004AD0 RID: 19152
		public global::GameObjectRef Effect;

		// Token: 0x04004AD1 RID: 19153
		public global::SoundDefinition SoundDefinition;
	}
}
