using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200092F RID: 2351
public class ConstructableEntity : global::StorageContainer
{
	// Token: 0x06004D94 RID: 19860 RVA: 0x001C2048 File Offset: 0x001C0248
	private void SetState(int index)
	{
		if (index < 0 || index >= this.states.Length)
		{
			return;
		}
		if (this.additiveMode)
		{
			for (int i = 0; i < this.states.Length; i++)
			{
				this.states[i].SetActive(i <= index);
			}
		}
		else
		{
			GameObject[] array = this.states;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].SetActive(false);
			}
			this.states[index].SetActive(true);
		}
		this.currentState = index;
	}

	// Token: 0x06004D95 RID: 19861 RVA: 0x001C20CC File Offset: 0x001C02CC
	private void UpdateState()
	{
		int num = Mathf.FloorToInt(this.GetTotalMaterialFraction() * (float)this.states.Length);
		num = Mathf.Clamp(num, 0, this.states.Length - 1);
		if (num == this.currentState)
		{
			return;
		}
		if (base.isServer)
		{
			this.timePlaced = this.GetNetworkTime();
		}
		this.SetState(num);
	}

	// Token: 0x06004D96 RID: 19862 RVA: 0x001C2128 File Offset: 0x001C0328
	private float GetTotalMaterialFraction()
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < this.ingredients.Count; i++)
		{
			num += Mathf.Min((float)this.currentMaterials[i], this.ingredients[i].amount);
			num2 += this.ingredients[i].amount;
		}
		if (num2 <= 0f)
		{
			return 0f;
		}
		return num / num2;
	}

	// Token: 0x06004D97 RID: 19863 RVA: 0x001C21A0 File Offset: 0x001C03A0
	public bool IsNearlyBuilt()
	{
		for (int i = 0; i < this.ingredients.Count; i++)
		{
			float num = Mathf.Max(0f, this.ingredients[i].amount - (float)this.currentMaterials[i]);
			if (num > 0f)
			{
				int num2 = Mathf.CeilToInt(this.ingredients[i].amount / 10f);
				if (num > (float)num2)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x001C2218 File Offset: 0x001C0418
	public override void ServerInit()
	{
		this.SetState(0);
		base.ServerInit();
	}

	// Token: 0x06004D99 RID: 19865 RVA: 0x001C2228 File Offset: 0x001C0428
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		ulong ownerID = base.OwnerID;
		base.Kill(global::BaseNetworkable.DestroyMode.None);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityToSpawn.resourcePath, base.transform.position, base.transform.rotation, true);
		baseEntity.OwnerID = ownerID;
		baseEntity.Spawn();
		if (this.spawnEffect.isValid)
		{
			global::Effect.server.Run(this.spawnEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06004D9A RID: 19866 RVA: 0x001C22B4 File Offset: 0x001C04B4
	public override float GetDamageRepairCooldown()
	{
		return 5f;
	}

	// Token: 0x06004D9B RID: 19867 RVA: 0x001C22BC File Offset: 0x001C04BC
	public override void DoRepair(global::BasePlayer player)
	{
		if (!this.CanRepair(player))
		{
			return;
		}
		bool flag = false;
		float num = 0f;
		for (int i = 0; i < this.ingredients.Count; i++)
		{
			global::ItemAmount itemAmount = this.ingredients[i];
			float num2 = Mathf.Max(0f, itemAmount.amount - (float)this.currentMaterials[i]);
			if (num2 != 0f)
			{
				int num3 = Mathf.CeilToInt(itemAmount.amount / 10f);
				int num4 = player.inventory.GetAmount(itemAmount.itemid, false);
				if (player.IsInCreativeMode && ConVar.Creative.freeRepair)
				{
					num4 = int.MaxValue;
				}
				int num5 = Mathf.Min(new int[]
				{
					num3,
					num4,
					Mathf.FloorToInt(num2)
				});
				if (num5 > 0)
				{
					this.currentMaterials[i] += num5;
					player.inventory.Take(null, itemAmount.itemid, num5);
					player.Command("note.inv", new object[]
					{
						itemAmount.itemid,
						num5 * -1
					});
					flag = true;
					float num6 = this.MaxHealth() * (itemAmount.amount / this.GetTotalRequiredMaterials());
					num += num6 * ((float)num5 / itemAmount.amount);
				}
				else
				{
					this.OnBuildFailedResources(player, itemAmount.itemDef.itemid);
				}
			}
		}
		if (num != 0f)
		{
			base.SetHealth(Mathf.Min(this.Health() + num, this.MaxHealth()));
		}
		if (!flag)
		{
			return;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.UpdateState();
		if (this.IsFullyBuilt())
		{
			this.OnRepairFinished(player);
			return;
		}
		this.OnRepair();
	}

	// Token: 0x06004D9C RID: 19868 RVA: 0x001C2468 File Offset: 0x001C0668
	public void OnBuildFailedResources(global::BasePlayer player, int itemID)
	{
		if (player != null)
		{
			player.ClientRPC(global::RpcTarget.Player("Client_OnConstructableBuildFailed", player), itemID);
		}
	}

	// Token: 0x06004D9D RID: 19869 RVA: 0x001C2488 File Offset: 0x001C0688
	private bool IsFullyBuilt()
	{
		for (int i = 0; i < this.ingredients.Count; i++)
		{
			if ((float)this.currentMaterials[i] < this.ingredients[i].amount)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004D9E RID: 19870 RVA: 0x001C24CC File Offset: 0x001C06CC
	private float GetTotalRequiredMaterials()
	{
		float num = 0f;
		for (int i = 0; i < this.ingredients.Count; i++)
		{
			num += this.ingredients[i].amount;
		}
		return num;
	}

	// Token: 0x06004D9F RID: 19871 RVA: 0x001C250C File Offset: 0x001C070C
	protected virtual bool CanRepair(global::BasePlayer player)
	{
		if (this.trigger != null && this.trigger.entityContents != null)
		{
			if (this.onlyRunTriggerCheckOnLastHit && !this.IsNearlyBuilt())
			{
				return true;
			}
			foreach (global::BaseEntity baseEntity in this.trigger.entityContents)
			{
				global::BaseVehicle baseVehicle = baseEntity as global::BaseVehicle;
				if (baseVehicle != null)
				{
					if (!baseVehicle.IsDead() && !baseVehicle.isClient && !(baseVehicle.transform.root == base.transform))
					{
						player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.BlockedByVehicle, false, Array.Empty<string>());
						return false;
					}
				}
				else
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null && !basePlayer.isClient && !basePlayer.IsDead() && (!this.onlyBlockWhenStanding || basePlayer.IsStandingOnEntity(this, 134226176)))
					{
						player.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.BlockedByPlayer, false, null);
						return false;
					}
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x06004DA0 RID: 19872 RVA: 0x001C2628 File Offset: 0x001C0828
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.constructableEntity = Facepunch.Pool.Get<ProtoBuf.ConstructableEntity>();
		if (this.currentMaterials == null || this.currentMaterials.IsEmpty<int>())
		{
			this.currentMaterials = new int[this.ingredients.Count];
			for (int i = 0; i < this.ingredients.Count; i++)
			{
				this.currentMaterials[i] = 0;
			}
		}
		info.msg.constructableEntity.addedResources = this.currentMaterials.ToList<int>();
	}

	// Token: 0x06004DA1 RID: 19873 RVA: 0x001C26B4 File Offset: 0x001C08B4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.constructableEntity != null)
		{
			this.currentMaterials = info.msg.constructableEntity.addedResources.ToArray();
		}
		this.UpdateState();
	}

	// Token: 0x04003ADF RID: 15071
	[Header("Constructable Entity")]
	public List<global::ItemAmount> ingredients = new List<global::ItemAmount>();

	// Token: 0x04003AE0 RID: 15072
	private int[] currentMaterials;

	// Token: 0x04003AE1 RID: 15073
	public global::GameObjectRef entityToSpawn;

	// Token: 0x04003AE2 RID: 15074
	public global::PlayerDetectionTrigger trigger;

	// Token: 0x04003AE3 RID: 15075
	public bool onlyRunTriggerCheckOnLastHit;

	// Token: 0x04003AE4 RID: 15076
	public bool onlyBlockWhenStanding;

	// Token: 0x04003AE5 RID: 15077
	public GameObject[] states;

	// Token: 0x04003AE6 RID: 15078
	public global::SoundDefinition[] stateSounds;

	// Token: 0x04003AE7 RID: 15079
	public global::GameObjectRef spawnEffect;

	// Token: 0x04003AE8 RID: 15080
	public bool additiveMode;

	// Token: 0x04003AE9 RID: 15081
	private int currentState;
}
