using System;
using Network;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class OreResourceEntity : global::StagedResourceEntity
{
	// Token: 0x0600275A RID: 10074 RVA: 0x000F8C38 File Offset: 0x000F6E38
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("OreResourceEntity.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x000F8C78 File Offset: 0x000F6E78
	public override void OnAttacked(global::HitInfo info)
	{
		if (!info.DidGather && info.gatherScale > 0f)
		{
			if (this.useHotspotMinigame)
			{
				global::Jackhammer jackhammer = info.Weapon as global::Jackhammer;
				bool flag = this._hotSpot == null;
				if (this._hotSpot == null)
				{
					this._hotSpot = this.SpawnBonusSpotOnRay(new Ray(info.PointStart, info.attackNormal));
				}
				float num = (this._hotSpot != null) ? Vector3.Distance(info.HitPositionWorld, this._hotSpot.transform.position) : float.MaxValue;
				if (flag || num <= this._hotSpot.GetComponent<SphereCollider>().radius * 1.5f || jackhammer != null)
				{
					float num2 = (jackhammer == null) ? 1f : jackhammer.HotspotBonusScale;
					this.bonusesKilled++;
					info.gatherScale = 1f + Mathf.Clamp((float)this.bonusesKilled * 0.5f, 0f, 2f * num2);
					if (this._hotSpot != null)
					{
						this._hotSpot.FireFinishEffect();
						base.ClientRPC<int, Vector3>(null, "PlayBonusLevelSound", this.bonusesKilled, this._hotSpot.transform.position);
					}
				}
				else if (this.bonusesKilled > 0)
				{
					this.bonusesKilled = 0;
					global::Effect.server.Run(this.bonusFailEffect.resourcePath, base.transform.position, base.transform.up, null, false, null, 0, global::Effect.Type.Generic);
				}
				if (this.bonusesKilled > 0)
				{
					this.CleanupBonus();
				}
				if (this._hotSpot == null)
				{
					if (flag)
					{
						this.spawnBonusHitRay = new Ray?(new Ray(info.PointStart, info.attackNormal));
						this.lastNodeDir = (info.PointStart - (base.transform.position + new Vector3(0f, 0.5f, 0f))).normalized;
						float num3 = 0.5f;
						if (this.lastNodeDir.y > num3)
						{
							float num4 = this.lastNodeDir.y - num3;
							this.lastNodeDir.y = num4;
							this.lastNodeDir.x = this.lastNodeDir.x + num4;
							this.lastNodeDir.z = this.lastNodeDir.z + num4;
						}
						this.lastNodeDir = base.transform.InverseTransformDirection(this.lastNodeDir);
					}
					this.DelayedBonusSpawn();
				}
			}
			else
			{
				info.gatherScale = 1f;
			}
		}
		base.OnAttacked(info);
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x000F8F18 File Offset: 0x000F7118
	public global::OreHotSpot GetHotSpot()
	{
		return this._hotSpot;
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x000F8F20 File Offset: 0x000F7120
	public override void UpdateNetworkStage()
	{
		int stage = this.stage;
		base.UpdateNetworkStage();
		if (this.stage != stage && this._hotSpot && this.useHotspotMinigame)
		{
			this.DelayedBonusSpawn();
		}
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x000F8F60 File Offset: 0x000F7160
	public void CleanupBonus()
	{
		if (this._hotSpot)
		{
			this._hotSpot.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		this._hotSpot = null;
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x000F8F84 File Offset: 0x000F7184
	public override void DestroyShared()
	{
		base.DestroyShared();
		this.CleanupBonus();
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x000F8F94 File Offset: 0x000F7194
	public override void OnDied(global::HitInfo info)
	{
		this.CleanupBonus();
		base.OnDied(info);
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x000F8FA4 File Offset: 0x000F71A4
	public void FinishBonusAssigned()
	{
		global::Effect.server.Run(this.finishEffect.resourcePath, base.transform.position, base.transform.up, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x000F8FD4 File Offset: 0x000F71D4
	public void DelayedBonusSpawn()
	{
		base.CancelInvoke(new Action(this.RespawnBonus));
		base.Invoke(new Action(this.RespawnBonus), 0.25f);
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x000F9000 File Offset: 0x000F7200
	public void RespawnBonus()
	{
		this.CleanupBonus();
		if (this.spawnBonusHitRay != null)
		{
			this._hotSpot = this.SpawnBonusSpotOnRay(this.spawnBonusHitRay.Value);
			this.spawnBonusHitRay = null;
			return;
		}
		this._hotSpot = this.SpawnBonusSpot(this.lastNodeDir);
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x000F9058 File Offset: 0x000F7258
	private global::OreHotSpot SpawnBonusSpotOnRay(Ray r)
	{
		if (base.isClient)
		{
			return null;
		}
		if (!this.useHotspotMinigame)
		{
			return null;
		}
		if (!this.bonusPrefab.isValid)
		{
			return null;
		}
		RaycastHit raycastHit;
		if (this.ResourceMeshCollider.Raycast(r, out raycastHit, 15f))
		{
			global::OreHotSpot oreHotSpot = global::GameManager.server.CreateEntity(this.bonusPrefab.resourcePath, raycastHit.point - r.direction * 0.025f, Quaternion.LookRotation(raycastHit.normal, Vector3.up), true) as global::OreHotSpot;
			oreHotSpot.Spawn();
			oreHotSpot.OreOwner(this);
			return oreHotSpot;
		}
		return this.SpawnBonusSpot(this.lastNodeDir);
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x000F9100 File Offset: 0x000F7300
	public global::OreHotSpot SpawnBonusSpot(Vector3 lastDirection)
	{
		if (base.isClient)
		{
			return null;
		}
		if (!this.useHotspotMinigame)
		{
			return null;
		}
		if (!this.bonusPrefab.isValid)
		{
			return null;
		}
		Vector3 vector = Vector3.zero;
		MeshCollider resourceMeshCollider = this.ResourceMeshCollider;
		Vector3 vector2 = base.transform.InverseTransformPoint(resourceMeshCollider.bounds.center);
		if (lastDirection == Vector3.zero)
		{
			float num = 0.5f;
			if (this.heightOffset != 0f)
			{
				num = this.heightOffset;
			}
			Vector3 vector3 = this.RandomCircle(1f, false);
			Vector3 vector4 = base.transform.TransformDirection(vector3.normalized);
			this.lastNodeDir = vector4;
			vector3 = base.transform.position + base.transform.up * (vector2.y + num) + vector4.normalized * 5f;
			vector = vector3;
		}
		else
		{
			Vector3 a = Vector3.Cross(this.lastNodeDir, Vector3.up);
			float num2 = UnityEngine.Random.Range(0.25f, 0.5f) + (float)this.stage * 0.25f;
			float num3 = (UnityEngine.Random.Range(0, 2) == 0) ? -1f : 1f;
			Vector3 normalized = (this.lastNodeDir + a * (num2 * num3)).normalized;
			this.lastNodeDir = normalized;
			vector = base.transform.position + base.transform.TransformDirection(normalized) * 2f;
			float num4 = UnityEngine.Random.Range(1f, 1.5f);
			vector += base.transform.up * (vector2.y + num4);
		}
		this.bonusesSpawned++;
		Vector3 normalized2 = (resourceMeshCollider.bounds.center - vector).normalized;
		RaycastHit raycastHit;
		if (resourceMeshCollider.Raycast(new Ray(vector, normalized2), out raycastHit, 15f))
		{
			global::OreHotSpot oreHotSpot = global::GameManager.server.CreateEntity(this.bonusPrefab.resourcePath, raycastHit.point - normalized2 * 0.025f, Quaternion.LookRotation(raycastHit.normal, Vector3.up), true) as global::OreHotSpot;
			oreHotSpot.Spawn();
			oreHotSpot.OreOwner(this);
			return oreHotSpot;
		}
		return null;
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x000F9358 File Offset: 0x000F7558
	public Vector3 RandomCircle(float distance = 1f, bool allowInside = false)
	{
		Vector2 vector = allowInside ? UnityEngine.Random.insideUnitCircle : UnityEngine.Random.insideUnitCircle.normalized;
		return new Vector3(vector.x, 0f, vector.y);
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x000F9394 File Offset: 0x000F7594
	public Vector3 RandomHemisphereDirection(Vector3 input, float degreesOffset, bool allowInside = true, bool changeHeight = true)
	{
		degreesOffset = Mathf.Clamp(degreesOffset / 180f, -180f, 180f);
		Vector2 vector = allowInside ? UnityEngine.Random.insideUnitCircle : UnityEngine.Random.insideUnitCircle.normalized;
		Vector3 b = new Vector3(vector.x * degreesOffset, changeHeight ? (UnityEngine.Random.Range(-1f, 1f) * degreesOffset) : 0f, vector.y * degreesOffset);
		return (input + b).normalized;
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x000F9414 File Offset: 0x000F7614
	public Vector3 ClampToHemisphere(Vector3 hemiInput, float degreesOffset, Vector3 inputVec)
	{
		degreesOffset = Mathf.Clamp(degreesOffset / 180f, -180f, 180f);
		Vector3 normalized = (hemiInput + Vector3.one * degreesOffset).normalized;
		Vector3 normalized2 = (hemiInput + Vector3.one * -degreesOffset).normalized;
		for (int i = 0; i < 3; i++)
		{
			inputVec[i] = Mathf.Clamp(inputVec[i], normalized2[i], normalized[i]);
		}
		return inputVec;
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x000F94A0 File Offset: 0x000F76A0
	public static Vector3 RandomCylinderPointAroundVector(Vector3 input, float distance, float minHeight = 0f, float maxHeight = 0f, bool allowInside = false)
	{
		Vector2 vector = allowInside ? UnityEngine.Random.insideUnitCircle : UnityEngine.Random.insideUnitCircle.normalized;
		Vector3 result = new Vector3(vector.x, 0f, vector.y).normalized * distance;
		result.y = UnityEngine.Random.Range(minHeight, maxHeight);
		return result;
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x000F94FC File Offset: 0x000F76FC
	public Vector3 ClampToCylinder(Vector3 localPos, Vector3 cylinderAxis, float cylinderDistance, float minHeight = 0f, float maxHeight = 0f)
	{
		return Vector3.zero;
	}

	// Token: 0x04001569 RID: 5481
	public global::GameObjectRef bonusPrefab;

	// Token: 0x0400156A RID: 5482
	public global::GameObjectRef finishEffect;

	// Token: 0x0400156B RID: 5483
	public global::GameObjectRef bonusFailEffect;

	// Token: 0x0400156C RID: 5484
	public bool useHotspotMinigame = true;

	// Token: 0x0400156D RID: 5485
	public global::SoundPlayer bonusSound;

	// Token: 0x0400156E RID: 5486
	public float heightOffset;

	// Token: 0x0400156F RID: 5487
	private int bonusesKilled;

	// Token: 0x04001570 RID: 5488
	public int bonusesSpawned;

	// Token: 0x04001571 RID: 5489
	public global::OreHotSpot _hotSpot;

	// Token: 0x04001572 RID: 5490
	public Vector3 lastNodeDir = Vector3.zero;

	// Token: 0x04001573 RID: 5491
	private Ray? spawnBonusHitRay;
}
