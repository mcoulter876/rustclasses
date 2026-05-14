using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000216 RID: 534
public class InstantCameraTool : global::HeldEntity
{
	// Token: 0x060023C7 RID: 9159 RVA: 0x000DE2BC File Offset: 0x000DC4BC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("InstantCameraTool.OnRpcMessage", 0))
		{
			if (rpc == 3122234259U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TakePhoto ");
				}
				using (TimeWarning.New("TakePhoto", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3122234259U, "TakePhoto", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3122234259U, "TakePhoto", this, player, false))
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
							this.TakePhoto(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in TakePhoto", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x000DE488 File Offset: 0x000DC688
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	private void TakePhoto(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		global::Item item = this.GetItem();
		if (player == null || item == null || item.condition <= 0f)
		{
			return;
		}
		byte[] array = msg.read.BytesWithSize(10485760U, false);
		if (array.Length > 102400 || !global::ImageProcessing.IsValidJPG(array, this.resolutionX, this.resolutionY))
		{
			return;
		}
		global::Item item2 = global::ItemManager.Create(this.photoItem, 1, 0UL, true);
		if (item2 == null)
		{
			Debug.LogError("Failed to create photo item");
			return;
		}
		item2.SetItemOwnership(msg.player, global::ItemOwnershipPhrases.Photographed);
		if (!item2.instanceData.subEntity.IsValid)
		{
			item2.Remove(0f);
			Debug.LogError("Photo has no sub-entity");
			return;
		}
		global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(item2.instanceData.subEntity);
		if (baseNetworkable == null)
		{
			item2.Remove(0f);
			Debug.LogError("Sub-entity was not found");
			return;
		}
		global::PhotoEntity photoEntity = baseNetworkable as global::PhotoEntity;
		if (photoEntity == null)
		{
			item2.Remove(0f);
			Debug.LogError("Sub-entity is not a photo");
			return;
		}
		if (Interface.CallHook("OnPhotoCapture", photoEntity, item, player, array) != null)
		{
			return;
		}
		photoEntity.SetImageData(player.userID, array);
		if (!player.inventory.GiveItem(item2, null, global::GiveItemOptions.None))
		{
			item2.Drop(player.GetDropPosition(), player.GetDropVelocity(), default(Quaternion));
		}
		global::EffectNetwork.Send(new global::Effect(this.screenshotEffect.resourcePath, base.transform.position, base.transform.forward, msg.connection));
		if (base.HasFlag(global::BaseEntity.Flags.Reserved5))
		{
			global::EffectNetwork.Send(new global::Effect(this.flashEffect.resourcePath, this.localFlash.transform.position, this.localFlash.transform.forward, msg.connection));
		}
		if (!this.hasSentAchievement && !string.IsNullOrEmpty("SUMMER_PAPARAZZI"))
		{
			Vector3 position = base.GetOwnerPlayer().eyes.position;
			Vector3 a = base.GetOwnerPlayer().eyes.HeadForward();
			List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
			global::Vis.Entities<global::BasePlayer>(position + a * 5f, 5f, list, 131072, QueryTriggerInteraction.Collide);
			foreach (global::BasePlayer basePlayer in list)
			{
				if (basePlayer.isServer && basePlayer != base.GetOwnerPlayer() && basePlayer.IsVisible(base.GetOwnerPlayer().eyes.position, float.PositiveInfinity))
				{
					this.hasSentAchievement = true;
					base.GetOwnerPlayer().GiveAchievement("SUMMER_PAPARAZZI", false);
					break;
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		}
		item.LoseCondition(1f);
		Interface.CallHook("OnPhotoCaptured", photoEntity, item, player, array);
	}

	// Token: 0x060023C9 RID: 9161 RVA: 0x000DE784 File Offset: 0x000DC984
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.hasSentAchievement = false;
	}

	// Token: 0x04001267 RID: 4711
	public global::ItemDefinition photoItem;

	// Token: 0x04001268 RID: 4712
	public global::GameObjectRef screenshotEffect;

	// Token: 0x04001269 RID: 4713
	public global::SoundDefinition startPhotoSoundDef;

	// Token: 0x0400126A RID: 4714
	public global::SoundDefinition finishPhotoSoundDef;

	// Token: 0x0400126B RID: 4715
	[Range(640f, 1920f)]
	public int resolutionX = 640;

	// Token: 0x0400126C RID: 4716
	[Range(480f, 1080f)]
	public int resolutionY = 480;

	// Token: 0x0400126D RID: 4717
	[Range(10f, 100f)]
	public int quality = 75;

	// Token: 0x0400126E RID: 4718
	[Range(0f, 5f)]
	public float cooldownSeconds = 3f;

	// Token: 0x0400126F RID: 4719
	[Header("Flash")]
	public global::GameObjectRef flashEffect;

	// Token: 0x04001270 RID: 4720
	public global::InstantCameraFlashController localFlash;

	// Token: 0x04001271 RID: 4721
	public float flashDuration = 0.2f;

	// Token: 0x04001272 RID: 4722
	public TimeSince _sinceLastPhoto;

	// Token: 0x04001273 RID: 4723
	private bool hasSentAchievement;

	// Token: 0x04001274 RID: 4724
	public const string PhotographPlayerAchievement = "SUMMER_PAPARAZZI";
}
