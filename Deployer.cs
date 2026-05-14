using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001C9 RID: 457
public class Deployer : global::HeldEntity
{
	// Token: 0x06001FA8 RID: 8104 RVA: 0x000C3E58 File Offset: 0x000C2058
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Deployer.OnRpcMessage", 0))
		{
			if (rpc == 3001117906U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoDeploy ");
				}
				using (TimeWarning.New("DoDeploy", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3001117906U, "DoDeploy", this, player))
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
							this.DoDeploy(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoDeploy", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x000C4004 File Offset: 0x000C2204
	public global::ItemModDeployable GetModDeployable()
	{
		global::ItemDefinition ownerItemDefinition = base.GetOwnerItemDefinition();
		if (ownerItemDefinition == null)
		{
			return null;
		}
		return ownerItemDefinition.GetComponent<global::ItemModDeployable>();
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x000C402C File Offset: 0x000C222C
	public global::Deployable GetDeployable()
	{
		global::ItemModDeployable modDeployable = this.GetModDeployable();
		if (modDeployable == null)
		{
			return null;
		}
		return modDeployable.GetDeployable(this);
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x000C4054 File Offset: 0x000C2254
	public Quaternion GetDeployedRotation(Vector3 normal, Vector3 placeDir)
	{
		return Quaternion.LookRotation(normal, placeDir) * Quaternion.Euler(90f, 0f, 0f);
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x000C4078 File Offset: 0x000C2278
	public bool IsPlacementAngleAcceptable(Vector3 pos, Quaternion rot)
	{
		Vector3 lhs = rot * Vector3.up;
		return Mathf.Acos(Vector3.Dot(lhs, Vector3.up)) <= 0.61086524f;
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x000C40AC File Offset: 0x000C22AC
	public bool CheckPlacement(global::Deployable deployable, Ray ray, float fDistance)
	{
		using (TimeWarning.New("Deploy.CheckPlacement", 0))
		{
			RaycastHit raycastHit;
			if (!UnityEngine.Physics.Raycast(ray, out raycastHit, fDistance, 1235288065))
			{
				return false;
			}
			global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(deployable.prefabID);
			Vector3 point = raycastHit.point;
			Quaternion deployedRotation = this.GetDeployedRotation(raycastHit.normal, ray.direction);
			if (global::DeployVolume.Check(point, deployedRotation, volumes, -1))
			{
				return false;
			}
			if (!this.IsPlacementAngleAcceptable(raycastHit.point, deployedRotation))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x000C414C File Offset: 0x000C234C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void DoDeploy(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		global::Deployable deployable = this.GetDeployable();
		if (deployable == null)
		{
			return;
		}
		Ray ray = msg.read.Ray();
		NetworkableId networkableId = msg.read.EntityID();
		if (Interface.CallHook("CanDeployItem", msg.player, this, networkableId) != null)
		{
			return;
		}
		if (deployable.toSlot)
		{
			this.DoDeploy_Slot(deployable, ray, networkableId);
			return;
		}
		this.DoDeploy_Regular(deployable, ray);
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x000C41C8 File Offset: 0x000C23C8
	public void DoDeploy_Slot(global::Deployable deployable, Ray ray, NetworkableId entityID)
	{
		if (!base.HasItemAmount())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		if (!ownerPlayer.CanBuild())
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.NoPermission, false, Array.Empty<string>());
			return;
		}
		global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(entityID) as global::BaseEntity;
		if (baseEntity == null)
		{
			return;
		}
		if (!baseEntity.HasSlot(deployable.slot))
		{
			return;
		}
		if (baseEntity.GetSlot(deployable.slot) != null)
		{
			return;
		}
		if (ownerPlayer.Distance(baseEntity) > 3f)
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.TooFarAway, false, Array.Empty<string>());
			return;
		}
		if (!ownerPlayer.CanBuild(baseEntity.WorldSpaceBounds()))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.NoPermission, false, Array.Empty<string>());
			return;
		}
		if (ownerPlayer.IsInTutorial)
		{
			global::TutorialIsland currentTutorialIsland = ownerPlayer.GetCurrentTutorialIsland();
			if (currentTutorialIsland != null && !currentTutorialIsland.CheckPlacement(ownerPlayer, deployable, baseEntity.transform.position, baseEntity.transform.rotation))
			{
				return;
			}
		}
		global::Item ownerItem = base.GetOwnerItem();
		global::ItemModDeployable modDeployable = this.GetModDeployable();
		global::BaseEntity baseEntity2 = global::GameManager.server.CreateEntity(modDeployable.entityPrefab.resourcePath, default(Vector3), default(Quaternion), true);
		if (baseEntity2 != null)
		{
			baseEntity2.skinID = ownerItem.skin;
			baseEntity2.SetParent(baseEntity, baseEntity.GetSlotAnchorName(deployable.slot), false, false);
			baseEntity2.OwnerID = ownerPlayer.userID;
			baseEntity2.OnDeployed(baseEntity, ownerPlayer, ownerItem);
			baseEntity2.Spawn();
			baseEntity.SetSlot(deployable.slot, baseEntity2);
			if (deployable.placeEffect.isValid)
			{
				global::Effect.server.Run(deployable.placeEffect.resourcePath, baseEntity.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			}
			if (ownerPlayer.IsInTutorial)
			{
				global::TutorialIsland currentTutorialIsland2 = ownerPlayer.GetCurrentTutorialIsland();
				if (currentTutorialIsland2 != null)
				{
					currentTutorialIsland2.OnPlayerBuiltConstruction(ownerPlayer);
				}
			}
			if (base.GetOwnerItemDefinition() != null)
			{
				ownerPlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.DEPLOY, new global::BaseMission.MissionEventPayload
				{
					WorldPosition = baseEntity2.transform.position,
					UintIdentifier = baseEntity2.prefabID,
					IntIdentifier = base.GetOwnerItemDefinition().itemid
				}, 1f);
			}
		}
		modDeployable.OnDeployed(baseEntity2, ownerPlayer);
		Interface.CallHook("OnItemDeployed", this, baseEntity, baseEntity2);
		Facepunch.Rust.Analytics.Azure.OnEntityBuilt(baseEntity2, ownerPlayer);
		if (!ownerPlayer.IsInCreativeMode || !ConVar.Creative.freeBuild)
		{
			base.UseItemAmount(1, true);
		}
	}

	// Token: 0x06001FB0 RID: 8112 RVA: 0x000C4448 File Offset: 0x000C2648
	public void DoDeploy_Regular(global::Deployable deployable, Ray ray)
	{
		if (!base.HasItemAmount())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		if (!ownerPlayer.CanBuild())
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.NoPermission, false, Array.Empty<string>());
			return;
		}
		if (ConVar.AntiHack.objectplacement && ownerPlayer.TriggeredMovementAntiHack(1f))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.AntihackWithReason, false, new string[]
			{
				ownerPlayer.lastViolationType.ToString()
			});
			return;
		}
		if (!this.CheckPlacement(deployable, ray, 8f))
		{
			return;
		}
		RaycastHit raycastHit;
		if (!UnityEngine.Physics.Raycast(ray, out raycastHit, 8f, 1235288065))
		{
			return;
		}
		Vector3 point = raycastHit.point;
		Quaternion deployedRotation = this.GetDeployedRotation(raycastHit.normal, ray.direction);
		global::Item ownerItem = base.GetOwnerItem();
		global::ItemModDeployable modDeployable = this.GetModDeployable();
		if (ownerPlayer.Distance(point) > 3f)
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.TooFarAway, false, Array.Empty<string>());
			return;
		}
		if (!ownerPlayer.CanBuild(point, deployedRotation, deployable.bounds))
		{
			ownerPlayer.ShowToast(global::GameTip.Styles.Error, global::ConstructionErrors.NoPermission, false, Array.Empty<string>());
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(modDeployable.entityPrefab.resourcePath, point, deployedRotation, true);
		if (!baseEntity)
		{
			Debug.LogWarning("Couldn't create prefab:" + modDeployable.entityPrefab.resourcePath);
			return;
		}
		baseEntity.skinID = ownerItem.skin;
		baseEntity.SendMessage("SetDeployedBy", ownerPlayer, SendMessageOptions.DontRequireReceiver);
		baseEntity.OwnerID = ownerPlayer.userID;
		baseEntity.Spawn();
		modDeployable.OnDeployed(baseEntity, ownerPlayer);
		Interface.CallHook("OnItemDeployed", this, modDeployable, baseEntity);
		Facepunch.Rust.Analytics.Azure.OnEntityBuilt(baseEntity, ownerPlayer);
		base.UseItemAmount(1, true);
	}
}
