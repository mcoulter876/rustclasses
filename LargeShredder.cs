using System;
using System.Collections.Generic;
using Facepunch;
using Facepunch.Rust;
using Rust;
using UnityEngine;

// Token: 0x020008DA RID: 2266
public class LargeShredder : global::BaseEntity
{
	// Token: 0x06004C46 RID: 19526 RVA: 0x001BBE88 File Offset: 0x001BA088
	public virtual void OnEntityEnteredTrigger(global::BaseEntity ent)
	{
		if (ent.IsDestroyed)
		{
			return;
		}
		Rigidbody component = ent.GetComponent<Rigidbody>();
		if (this.isShredding || this.currentlyShredding != null)
		{
			if (!component.isKinematic)
			{
				component.velocity = -component.velocity * 3f;
			}
			return;
		}
		this.shreddingEntityNormalizedHealth = 1f;
		global::MagnetLiftable magnetLiftable;
		if (ent.TryGetComponent<global::MagnetLiftable>(out magnetLiftable))
		{
			if (magnetLiftable.requireObjectOff && ent.IsOn())
			{
				return;
			}
			if (magnetLiftable.scaleScrapResourcesByHealth)
			{
				global::BaseCombatEntity baseCombatEntity = ent as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					this.shreddingEntityNormalizedHealth = baseCombatEntity.healthFraction;
				}
			}
		}
		this.shredRail.transform.position = this.shredRailStartPos.position;
		this.shredRail.transform.rotation = Quaternion.LookRotation(this.shredRailStartRotation);
		this.entryRotation = ent.transform.rotation;
		Quaternion rotation = ent.transform.rotation;
		using (PooledList<Collider> pooledList = Pool.Get<PooledList<Collider>>())
		{
			ent.GetComponentsInChildren<Collider>(pooledList);
			foreach (Collider collider in pooledList)
			{
				collider.enabled = false;
			}
		}
		component.isKinematic = true;
		this.currentlyShredding = ent;
		ent.transform.rotation = rotation;
		this.isShredding = true;
		this.SetShredding(true);
		this.prevDelta = 0f;
		this.shredStartTime = Time.realtimeSinceStartup;
	}

	// Token: 0x06004C47 RID: 19527 RVA: 0x001BC01C File Offset: 0x001BA21C
	public void CreateShredResources()
	{
		if (this.currentlyShredding == null)
		{
			return;
		}
		global::MagnetLiftable component = this.currentlyShredding.GetComponent<global::MagnetLiftable>();
		if (component == null)
		{
			return;
		}
		if (component.associatedPlayer != null && GameInfo.HasAchievements)
		{
			component.associatedPlayer.stats.Add("cars_shredded", 1, global::Stats.Steam);
			component.associatedPlayer.stats.Save(true);
		}
		List<global::Item> list = Pool.Get<List<global::Item>>();
		if (component.shredResources.Length > list.Capacity)
		{
			list.Capacity = component.shredResources.Length;
		}
		foreach (global::ItemAmount itemAmount in component.shredResources)
		{
			int num = Mathf.RoundToInt(itemAmount.amount * this.shreddingEntityNormalizedHealth);
			if (num > 0)
			{
				global::Item item = global::ItemManager.Create(itemAmount.itemDef, num, 0UL, true);
				if (component.associatedPlayer != null)
				{
					item.SetItemOwnership(component.associatedPlayer, global::ItemOwnershipPhrases.Shredded);
				}
				float num2 = 0.5f;
				if (item.CreateWorldObject(this.resourceSpawnPoint.transform.position + new Vector3(UnityEngine.Random.Range(-num2, num2), 1f, UnityEngine.Random.Range(-num2, num2)), default(Quaternion), null, 0U) == null)
				{
					item.Remove(0f);
				}
				else
				{
					list.Add(item);
					Facepunch.Rust.Analytics.Azure.AddPendingItems(this.currentlyShredding, item.info.shortname, item.amount, "car_shred", false, false);
				}
			}
		}
		Facepunch.Rust.Analytics.Azure.OnCarShredded(component, list);
		Pool.Free<global::Item>(ref list, false);
		global::BaseModularVehicle component2 = this.currentlyShredding.GetComponent<global::BaseModularVehicle>();
		if (component2)
		{
			foreach (global::BaseVehicleModule baseVehicleModule in component2.AttachedModuleEntities)
			{
				if (baseVehicleModule.AssociatedItemDef && baseVehicleModule.AssociatedItemDef.Blueprint)
				{
					foreach (global::ItemAmount itemAmount2 in baseVehicleModule.AssociatedItemDef.Blueprint.GetIngredients())
					{
						int num3 = Mathf.FloorToInt(itemAmount2.amount * 0.5f);
						if (num3 != 0)
						{
							global::Item item2 = global::ItemManager.Create(itemAmount2.itemDef, num3, 0UL, true);
							float num4 = 0.5f;
							if (item2.CreateWorldObject(this.resourceSpawnPoint.transform.position + new Vector3(UnityEngine.Random.Range(-num4, num4), 1f, UnityEngine.Random.Range(-num4, num4)), default(Quaternion), null, 0U) == null)
							{
								item2.Remove(0f);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004C48 RID: 19528 RVA: 0x001BC33C File Offset: 0x001BA53C
	public void UpdateBonePosition(float delta)
	{
		float t = delta / this.shredDurationPosition;
		float t2 = delta / this.shredDurationRotation;
		this.shredRail.transform.localPosition = Vector3.Lerp(this.shredRailStartPos.localPosition, this.shredRailEndPos.localPosition, t);
		this.shredRail.transform.rotation = Quaternion.LookRotation(Vector3.Lerp(this.shredRailStartRotation, this.shredRailEndRotation, t2));
	}

	// Token: 0x06004C49 RID: 19529 RVA: 0x001BC3B0 File Offset: 0x001BA5B0
	public void SetShredding(bool isShredding)
	{
		if (isShredding)
		{
			base.InvokeRandomized(new Action(this.FireShredEffect), 0.25f, 0.75f, 0.25f);
			return;
		}
		base.CancelInvoke(new Action(this.FireShredEffect));
	}

	// Token: 0x06004C4A RID: 19530 RVA: 0x001BC3EC File Offset: 0x001BA5EC
	public void FireShredEffect()
	{
		global::Effect.server.Run(this.shredSoundEffect.resourcePath, base.transform.position + Vector3.up * 3f, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06004C4B RID: 19531 RVA: 0x001BC428 File Offset: 0x001BA628
	public void ServerUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved10, this.isShredding, false, true);
		if (this.isShredding)
		{
			float num = Time.realtimeSinceStartup - this.shredStartTime;
			float t = num / this.shredDurationPosition;
			float t2 = num / this.shredDurationRotation;
			this.shredRail.transform.localPosition = Vector3.Lerp(this.shredRailStartPos.localPosition, this.shredRailEndPos.localPosition, t);
			this.shredRail.transform.rotation = Quaternion.LookRotation(Vector3.Lerp(this.shredRailStartRotation, this.shredRailEndRotation, t2));
			global::MagnetLiftable component = this.currentlyShredding.GetComponent<global::MagnetLiftable>();
			this.currentlyShredding.transform.position = this.shredRail.transform.position;
			Vector3 vector = base.transform.TransformDirection(component.shredDirection);
			if (Vector3.Dot(-vector, this.currentlyShredding.transform.forward) > Vector3.Dot(vector, this.currentlyShredding.transform.forward))
			{
				vector = base.transform.TransformDirection(-component.shredDirection);
			}
			bool flag = Vector3.Dot(component.transform.up, Vector3.up) >= -0.95f;
			Quaternion quaternion = UnityEngine.QuaternionEx.LookRotationForcedUp(vector, flag ? (-base.transform.right) : base.transform.right);
			float num2 = Time.time * this.shredSwaySpeed;
			float num3 = Mathf.PerlinNoise(num2, 0f);
			float num4 = Mathf.PerlinNoise(0f, num2 + 150f);
			quaternion *= Quaternion.Euler(num3 * this.shredSwayAmount, 0f, num4 * this.shredSwayAmount);
			this.currentlyShredding.transform.rotation = Quaternion.Lerp(this.entryRotation, quaternion, t2);
			if (this.prevDelta < 1.5f && num > 1.5f)
			{
				global::BaseVehicle baseVehicle = this.currentlyShredding as global::BaseVehicle;
				if (baseVehicle != null)
				{
					foreach (global::BaseVehicle.MountPointInfo mountPointInfo in baseVehicle.mountPoints)
					{
						if (mountPointInfo.mountable != null && mountPointInfo.mountable.GetMounted() != null)
						{
							mountPointInfo.mountable.GetMounted().Hurt(999f, Rust.DamageType.Blunt, this, false);
						}
					}
				}
				if (this.currentlyShredding is global::ScrapTransportHelicopter)
				{
					using (PooledList<global::BasePlayer> pooledList = Pool.Get<PooledList<global::BasePlayer>>())
					{
						foreach (global::BaseEntity baseEntity in this.currentlyShredding.children)
						{
							global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
							if (basePlayer != null && !basePlayer.isMounted)
							{
								pooledList.Add(basePlayer);
							}
						}
						foreach (global::BasePlayer basePlayer2 in pooledList)
						{
							basePlayer2.Hurt(999f, Rust.DamageType.Blunt, this, false);
						}
					}
				}
			}
			this.prevDelta = num;
			if (num > 5f)
			{
				this.CreateShredResources();
				this.currentlyShredding.Kill(global::BaseNetworkable.DestroyMode.None);
				this.currentlyShredding = null;
				this.isShredding = false;
				this.SetShredding(false);
			}
		}
	}

	// Token: 0x06004C4C RID: 19532 RVA: 0x001BC7CC File Offset: 0x001BA9CC
	private void Update()
	{
		this.ServerUpdate();
	}

	// Token: 0x040038EE RID: 14574
	public Transform shredRail;

	// Token: 0x040038EF RID: 14575
	public Transform shredRailStartPos;

	// Token: 0x040038F0 RID: 14576
	public Transform shredRailEndPos;

	// Token: 0x040038F1 RID: 14577
	public Vector3 shredRailStartRotation;

	// Token: 0x040038F2 RID: 14578
	public Vector3 shredRailEndRotation;

	// Token: 0x040038F3 RID: 14579
	public global::LargeShredderTrigger trigger;

	// Token: 0x040038F4 RID: 14580
	public float shredDurationRotation = 2f;

	// Token: 0x040038F5 RID: 14581
	public float shredDurationPosition = 5f;

	// Token: 0x040038F6 RID: 14582
	public float shredSwayAmount = 1f;

	// Token: 0x040038F7 RID: 14583
	public float shredSwaySpeed = 3f;

	// Token: 0x040038F8 RID: 14584
	public global::BaseEntity currentlyShredding;

	// Token: 0x040038F9 RID: 14585
	public GameObject[] shreddingWheels;

	// Token: 0x040038FA RID: 14586
	public float shredRotorSpeed = 1f;

	// Token: 0x040038FB RID: 14587
	public global::GameObjectRef shredSoundEffect;

	// Token: 0x040038FC RID: 14588
	public Transform resourceSpawnPoint;

	// Token: 0x040038FD RID: 14589
	private Quaternion entryRotation;

	// Token: 0x040038FE RID: 14590
	public const string SHRED_STAT = "cars_shredded";

	// Token: 0x040038FF RID: 14591
	public const global::BaseEntity.Flags IsShreddingFlag = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04003900 RID: 14592
	public bool isShredding;

	// Token: 0x04003901 RID: 14593
	private float shreddingEntityNormalizedHealth = 1f;

	// Token: 0x04003902 RID: 14594
	public float shredStartTime;

	// Token: 0x04003903 RID: 14595
	private float prevDelta;
}
