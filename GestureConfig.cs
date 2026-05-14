using System;
using ConVar;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02000BE2 RID: 3042
[CreateAssetMenu(menuName = "Rust/Gestures/Gesture Config")]
public class GestureConfig : ScriptableObject
{
	// Token: 0x060059D3 RID: 22995 RVA: 0x001FDBE8 File Offset: 0x001FBDE8
	public int GetItemId()
	{
		if (this.dlcItem != null)
		{
			return this.dlcItem.dlcAppID;
		}
		if (this.inventoryItem != null)
		{
			return this.inventoryItem.id;
		}
		return 0;
	}

	// Token: 0x060059D4 RID: 22996 RVA: 0x001FDC20 File Offset: 0x001FBE20
	public Translate.Phrase GetSteamItemName()
	{
		if (this.dlcItem != null)
		{
			return this.dlcItem.dlcName;
		}
		if (this.inventoryItem != null)
		{
			return this.inventoryItem.displayName;
		}
		return null;
	}

	// Token: 0x060059D5 RID: 22997 RVA: 0x001FDC58 File Offset: 0x001FBE58
	public bool IsOwnedBy(global::BasePlayer player, bool allowCinematic = false)
	{
		object obj = Interface.CallHook("CanUseGesture", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (this.forceUnlock)
		{
			return true;
		}
		if (this.gestureType == global::GestureConfig.GestureType.NPC)
		{
			return player != null && player.IsNpc;
		}
		if (this.gestureType == global::GestureConfig.GestureType.Cinematic)
		{
			return allowCinematic || (player != null && player.IsAdmin) || ConVar.Server.cinematic;
		}
		return this.IsUnlockedBy(player);
	}

	// Token: 0x060059D6 RID: 22998 RVA: 0x001FDCD4 File Offset: 0x001FBED4
	public bool IsUnlockedBy(global::BasePlayer player)
	{
		if (this.forceUnlock)
		{
			return true;
		}
		if (this.dlcItem != null && player != null)
		{
			return this.dlcItem.CanUse(player);
		}
		return this.inventoryItem != null && player != null && player.blueprints.steamInventory.HasItem(this.inventoryItem.id);
	}

	// Token: 0x060059D7 RID: 22999 RVA: 0x001FDD48 File Offset: 0x001FBF48
	public bool CanBeUsedBy(global::BasePlayer player)
	{
		if (player.isMounted)
		{
			if (this.playerModelLayer == global::GestureConfig.PlayerModelLayer.FullBody)
			{
				return false;
			}
			if (player.GetMounted().allowedGestures == global::BaseMountable.MountGestureType.None)
			{
				return false;
			}
		}
		return (!player.IsSwimming() || this.playerModelLayer != global::GestureConfig.PlayerModelLayer.FullBody) && (this.playerModelLayer != global::GestureConfig.PlayerModelLayer.FullBody || !player.modelState.ducked);
	}

	// Token: 0x040047C7 RID: 18375
	[ReadOnly]
	public uint gestureId;

	// Token: 0x040047C8 RID: 18376
	public string gestureCommand;

	// Token: 0x040047C9 RID: 18377
	public string convarName;

	// Token: 0x040047CA RID: 18378
	public Translate.Phrase gestureName;

	// Token: 0x040047CB RID: 18379
	public Translate.Phrase gestureDescription;

	// Token: 0x040047CC RID: 18380
	public Sprite icon;

	// Token: 0x040047CD RID: 18381
	public global::GestureConfig.AnimationType animationType;

	// Token: 0x040047CE RID: 18382
	public float duration = 1.5f;

	// Token: 0x040047CF RID: 18383
	public bool canCancel = true;

	// Token: 0x040047D0 RID: 18384
	public global::GestureConfig.MovementCapabilities movementMode;

	// Token: 0x040047D1 RID: 18385
	public global::BasePlayer.CameraMode viewMode;

	// Token: 0x040047D2 RID: 18386
	public bool hideInWheel;

	// Token: 0x040047D3 RID: 18387
	public VideoClip previewClip;

	// Token: 0x040047D4 RID: 18388
	[Header("Player model setup")]
	public global::GestureConfig.PlayerModelLayer playerModelLayer = global::GestureConfig.PlayerModelLayer.UpperBody;

	// Token: 0x040047D5 RID: 18389
	public global::GestureConfig.GestureType gestureType;

	// Token: 0x040047D6 RID: 18390
	public bool hideHeldEntity = true;

	// Token: 0x040047D7 RID: 18391
	public bool unequipHeldEntity;

	// Token: 0x040047D8 RID: 18392
	public bool canDuckDuringGesture;

	// Token: 0x040047D9 RID: 18393
	public bool hasViewmodelAnimation = true;

	// Token: 0x040047DA RID: 18394
	public float viewmodelHolsterDelay;

	// Token: 0x040047DB RID: 18395
	public bool useRootMotion;

	// Token: 0x040047DC RID: 18396
	public bool forceForwardRotation;

	// Token: 0x040047DD RID: 18397
	[Header("Interaction")]
	public bool hasMultiplayerInteraction;

	// Token: 0x040047DE RID: 18398
	public Translate.Phrase joinPlayerPhrase = new Translate.Phrase("", "");

	// Token: 0x040047DF RID: 18399
	public Translate.Phrase joinPlayerDescPhrase = new Translate.Phrase("", "");

	// Token: 0x040047E0 RID: 18400
	[Header("Ownership")]
	public global::GestureConfig.GestureActionType actionType;

	// Token: 0x040047E1 RID: 18401
	public bool forceUnlock;

	// Token: 0x040047E2 RID: 18402
	public global::SteamDLCItem dlcItem;

	// Token: 0x040047E3 RID: 18403
	public global::SteamInventoryItem inventoryItem;

	// Token: 0x02000BE3 RID: 3043
	public enum GestureType
	{
		// Token: 0x040047E5 RID: 18405
		Player,
		// Token: 0x040047E6 RID: 18406
		NPC,
		// Token: 0x040047E7 RID: 18407
		Cinematic
	}

	// Token: 0x02000BE4 RID: 3044
	public enum PlayerModelLayer
	{
		// Token: 0x040047E9 RID: 18409
		UpperBody = 3,
		// Token: 0x040047EA RID: 18410
		FullBody
	}

	// Token: 0x02000BE5 RID: 3045
	public enum MovementCapabilities
	{
		// Token: 0x040047EC RID: 18412
		FullMovement,
		// Token: 0x040047ED RID: 18413
		NoMovement
	}

	// Token: 0x02000BE6 RID: 3046
	public enum AnimationType
	{
		// Token: 0x040047EF RID: 18415
		OneShot,
		// Token: 0x040047F0 RID: 18416
		Loop
	}

	// Token: 0x02000BE7 RID: 3047
	public enum GestureActionType
	{
		// Token: 0x040047F2 RID: 18418
		None,
		// Token: 0x040047F3 RID: 18419
		ShowNameTag,
		// Token: 0x040047F4 RID: 18420
		DanceAchievement,
		// Token: 0x040047F5 RID: 18421
		Surrender,
		// Token: 0x040047F6 RID: 18422
		RockPaperScissors
	}
}
