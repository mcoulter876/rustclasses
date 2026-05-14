using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200045E RID: 1118
public class TutorialNPC : global::NPCMissionProvider
{
	// Token: 0x060038B7 RID: 14519 RVA: 0x00162818 File Offset: 0x00160A18
	protected override bool CanTalkTo(global::BasePlayer bp)
	{
		return base.CanTalkTo(bp) && !bp.HasPendingFollowupMission;
	}

	// Token: 0x060038B8 RID: 14520 RVA: 0x00162830 File Offset: 0x00160A30
	public override global::ConversationData GetConversationFor(global::BasePlayer player)
	{
		if (player.HasActiveMission())
		{
			return this.MissionInProgressConversation;
		}
		if (player.HasCompletedMission(3197637569U))
		{
			return this.SetSailConversation;
		}
		if (player.HasCompletedMission(3396482113U))
		{
			return this.BuildKayakConversation;
		}
		if (player.HasCompletedMission(3156134108U))
		{
			return this.PostBearAttackConversation;
		}
		if (player.HasCompletedMission(3432877204U))
		{
			return this.PrepareForCombatConversation;
		}
		if (player.HasCompletedMission(1928576498U))
		{
			return this.SecondBuildCompleteConversation;
		}
		if (player.HasCompletedMission(1726435040U))
		{
			return this.FirstBuildCompleteConversation;
		}
		if (player.HasCompletedMission(2265941643U))
		{
			return this.ForageCompleteConversation;
		}
		return this.StartConversation;
	}

	// Token: 0x060038B9 RID: 14521 RVA: 0x001628E0 File Offset: 0x00160AE0
	public override void OnConversationAction(global::BasePlayer player, string action)
	{
		base.OnConversationAction(player, action);
		if (action == "playbearsfx")
		{
			global::Effect.server.Run(this.BearRoarSfx.resourcePath, this.BearRoarSpawnPos.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			this.playerToKill = player;
			base.Invoke(new Action(this.WaitAndKill), 2f);
			return;
		}
		if (action == "cleardeathmarker")
		{
			player.ClearDeathMarker(true);
		}
	}

	// Token: 0x060038BA RID: 14522 RVA: 0x00162960 File Offset: 0x00160B60
	private void WaitAndKill()
	{
		if (this.playerToKill != null)
		{
			PlayerLifeStory.DeathInfo deathInfo = Pool.Get<PlayerLifeStory.DeathInfo>();
			deathInfo.attackerName = "bear";
			if (this.playerToKill.IsGod())
			{
				this.playerToKill.net.connection.info.Set("global.god", "0");
			}
			this.playerToKill.SetOverrideDeathBlow(deathInfo);
			this.playerToKill.Hurt(9999f);
			if (this.PostBearAttackMission != null)
			{
				global::BaseMission.AssignMission(this.playerToKill, this, this.PostBearAttackMission);
			}
		}
	}

	// Token: 0x060038BB RID: 14523 RVA: 0x001629FC File Offset: 0x00160BFC
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.EndSleeping();
	}

	// Token: 0x060038BC RID: 14524 RVA: 0x00162A0C File Offset: 0x00160C0C
	public override void GreetPlayer(global::BasePlayer player)
	{
	}

	// Token: 0x060038BD RID: 14525 RVA: 0x00162A10 File Offset: 0x00160C10
	public override void Greeting()
	{
	}

	// Token: 0x060038BE RID: 14526 RVA: 0x00162A14 File Offset: 0x00160C14
	public override void Server_OnConversationStarted(global::BasePlayer speakingTo)
	{
		base.Server_OnConversationStarted(speakingTo);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
	}

	// Token: 0x060038BF RID: 14527 RVA: 0x00162A2C File Offset: 0x00160C2C
	public override void Server_OnConversationEnded(global::BasePlayer player)
	{
		base.Server_OnConversationEnded(player);
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x0400247F RID: 9343
	public global::ConversationData StartConversation;

	// Token: 0x04002480 RID: 9344
	public global::ConversationData MissionInProgressConversation;

	// Token: 0x04002481 RID: 9345
	public global::ConversationData ForageCompleteConversation;

	// Token: 0x04002482 RID: 9346
	public global::ConversationData FirstBuildCompleteConversation;

	// Token: 0x04002483 RID: 9347
	public global::ConversationData SecondBuildCompleteConversation;

	// Token: 0x04002484 RID: 9348
	public global::ConversationData PrepareForCombatConversation;

	// Token: 0x04002485 RID: 9349
	public global::ConversationData BuildKayakConversation;

	// Token: 0x04002486 RID: 9350
	public global::ConversationData SetSailConversation;

	// Token: 0x04002487 RID: 9351
	public global::ConversationData PostBearAttackConversation;

	// Token: 0x04002488 RID: 9352
	public global::BaseMission PostBearAttackMission;

	// Token: 0x04002489 RID: 9353
	public global::GameObjectRef BearRoarSfx;

	// Token: 0x0400248A RID: 9354
	public Transform BearRoarSpawnPos;

	// Token: 0x0400248B RID: 9355
	[Range(0f, 1f)]
	public float TalkingHeadIkWeight = 0.7f;

	// Token: 0x0400248C RID: 9356
	public RuntimeAnimatorController CustomAnimator;

	// Token: 0x0400248D RID: 9357
	private static readonly int IsTalking = Animator.StringToHash("IsTalking");

	// Token: 0x0400248E RID: 9358
	private static readonly int WasHit = Animator.StringToHash("WasHit");

	// Token: 0x0400248F RID: 9359
	private const uint FORAGE_MISSION = 2265941643U;

	// Token: 0x04002490 RID: 9360
	private const uint BUILD1_MISSION = 1726435040U;

	// Token: 0x04002491 RID: 9361
	private const uint BUILD2_MISSION = 1928576498U;

	// Token: 0x04002492 RID: 9362
	private const uint COOK_MISSION = 3432877204U;

	// Token: 0x04002493 RID: 9363
	private const uint KILL_BEAR_MISSION = 3396482113U;

	// Token: 0x04002494 RID: 9364
	private const uint CRAFT_KAYAK_MISSION = 3197637569U;

	// Token: 0x04002495 RID: 9365
	public const uint BEAR_ATTACK_RESPAWN_MISSION = 3156134108U;

	// Token: 0x04002496 RID: 9366
	private global::BasePlayer playerToKill;
}
