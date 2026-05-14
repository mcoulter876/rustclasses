using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D9 RID: 473
public class EasterBasket : global::AttackEntity
{
	// Token: 0x060020C3 RID: 8387 RVA: 0x000CB03C File Offset: 0x000C923C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("EasterBasket.OnRpcMessage", 0))
		{
			if (rpc == 3763591455U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ThrowEgg ");
				}
				using (TimeWarning.New("ThrowEgg", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3763591455U, "ThrowEgg", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ThrowEgg(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ThrowEgg", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020C4 RID: 8388 RVA: 0x000CB1E8 File Offset: 0x000C93E8
	public override Vector3 GetInheritedVelocity(global::BasePlayer player, Vector3 direction)
	{
		return player.GetInheritedProjectileVelocity(direction);
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x000CB1F4 File Offset: 0x000C93F4
	public global::Item GetAmmo()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return null;
		}
		global::Item item = ownerPlayer.inventory.containerMain.FindItemByItemID(this.ammoType.itemid);
		if (item == null)
		{
			item = ownerPlayer.inventory.containerBelt.FindItemByItemID(this.ammoType.itemid);
		}
		return item;
	}

	// Token: 0x060020C6 RID: 8390 RVA: 0x000CB250 File Offset: 0x000C9450
	public bool HasAmmo()
	{
		return this.GetAmmo() != null;
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x000CB25C File Offset: 0x000C945C
	public void UseAmmo()
	{
		global::Item ammo = this.GetAmmo();
		if (ammo != null)
		{
			ammo.UseItem(1);
		}
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x000CB27C File Offset: 0x000C947C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	public void ThrowEgg(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.VerifyClientAttack(player))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			return;
		}
		if (!this.HasAmmo())
		{
			return;
		}
		this.UseAmmo();
		Vector3 vector = msg.read.Vector3();
		Vector3 vector2 = msg.read.Vector3().normalized;
		bool flag = msg.read.Bit();
		global::BaseEntity baseEntity = player.GetParentEntity();
		if (baseEntity == null)
		{
			baseEntity = player.GetMounted();
		}
		if (flag)
		{
			if (baseEntity != null)
			{
				vector = baseEntity.transform.TransformPoint(vector);
				vector2 = baseEntity.transform.TransformDirection(vector2);
			}
			else
			{
				vector = player.eyes.position;
				vector2 = player.eyes.BodyForward();
			}
		}
		if (!base.ValidateEyePos(player, vector, true))
		{
			return;
		}
		float num = 2f;
		if (num > 0f)
		{
			vector2 = global::AimConeUtil.GetModifiedAimConeDirection(num, vector2, true);
		}
		float num2 = 1f;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(vector, vector2, out raycastHit, num2, 1237003025))
		{
			num2 = raycastHit.distance - 0.1f;
		}
		global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(this.eggProjectile.resourcePath, vector + vector2 * num2, default(Quaternion), true);
		if (baseEntity2 == null)
		{
			return;
		}
		baseEntity2.creatorEntity = player;
		global::ServerProjectile component = baseEntity2.GetComponent<global::ServerProjectile>();
		if (component)
		{
			component.InitializeVelocity(this.GetInheritedVelocity(player, vector2) + vector2 * component.speed);
		}
		baseEntity2.Spawn();
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		ownerItem.LoseCondition(UnityEngine.Random.Range(1f, 2f));
	}

	// Token: 0x04001052 RID: 4178
	public global::GameObjectRef eggProjectile;

	// Token: 0x04001053 RID: 4179
	public global::ItemDefinition ammoType;
}
