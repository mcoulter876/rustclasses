using System;
using System.Linq;
using ConVar;
using Network;
using Rust;
using UnityEngine;

// Token: 0x02000316 RID: 790
public class WildlifeHazard : global::BaseCombatEntity, global::IReceivePlayerTickListener
{
	// Token: 0x0600329E RID: 12958 RVA: 0x00145708 File Offset: 0x00143908
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WildlifeHazard.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x00145748 File Offset: 0x00143948
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x060032A0 RID: 12960 RVA: 0x00145754 File Offset: 0x00143954
	public override bool IsNpc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x060032A1 RID: 12961 RVA: 0x00145758 File Offset: 0x00143958
	public bool IsCorpse
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8);
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x060032A2 RID: 12962 RVA: 0x00145768 File Offset: 0x00143968
	// (set) Token: 0x060032A3 RID: 12963 RVA: 0x00145770 File Offset: 0x00143970
	public global::BasePlayer SingularInteractionPlayer { get; private set; }

	// Token: 0x060032A4 RID: 12964 RVA: 0x0014577C File Offset: 0x0014397C
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		this.DeadResourceDispenser.enabled = false;
		this.failedRepositionAttempts = 0;
	}

	// Token: 0x060032A5 RID: 12965 RVA: 0x001457A8 File Offset: 0x001439A8
	public virtual void TriggeredByPlayer(global::BasePlayer player)
	{
		if (this.ShouldStartHazard(player))
		{
			this.StartHazard(player);
		}
	}

	// Token: 0x060032A6 RID: 12966 RVA: 0x001457BC File Offset: 0x001439BC
	protected virtual bool ShouldStartHazard(global::BasePlayer player)
	{
		return !(player == null) && !this.IsCorpse && this.IsAlive() && !base.IsInvoking(new Action(this.StartReposition)) && !base.IsInvoking(new Action(this.ReAttackCheck)) && !base.IsInvoking(new Action(this.FailHazardDelayed)) && (!this.SingularInteraction || !(this.SingularInteractionPlayer != null)) && this.CanSeeTarget(player.transform);
	}

	// Token: 0x060032A7 RID: 12967 RVA: 0x00145854 File Offset: 0x00143A54
	private void StartHazard(global::BasePlayer player)
	{
		this.OnHazardStarted(player);
	}

	// Token: 0x060032A8 RID: 12968 RVA: 0x00145860 File Offset: 0x00143A60
	protected virtual void OnHazardStarted(global::BasePlayer player)
	{
		player.AddReceiveTickListener(this);
		if (this.SingularInteraction)
		{
			this.SingularInteractionPlayer = player;
		}
		base.CancelInvoke(new Action(this.ReAttackCheck));
		base.CancelInvoke(new Action(this.FailHazardDelayed));
		float reactionTime = this.GetReactionTime(player);
		base.Invoke(new Action(this.FailHazardDelayed), reactionTime);
		base.ClientRPC(global::RpcTarget.Player("Client_StartHazard", player), reactionTime);
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x001458D4 File Offset: 0x00143AD4
	protected void FailHazardDelayed()
	{
		this.EndHazard(this.SingularInteractionPlayer, false);
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x001458E4 File Offset: 0x00143AE4
	protected void EndHazard(global::BasePlayer player, bool success)
	{
		if (success)
		{
			this.OnHazardCompleted(player);
		}
		else
		{
			this.OnHazardFailed(player);
		}
		this.OnHazardEnded(player);
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x00145900 File Offset: 0x00143B00
	protected virtual void OnHazardCompleted(global::BasePlayer player)
	{
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x00145904 File Offset: 0x00143B04
	protected virtual void OnHazardFailed(global::BasePlayer player)
	{
	}

	// Token: 0x060032AD RID: 12973 RVA: 0x00145908 File Offset: 0x00143B08
	protected virtual void OnHazardEnded(global::BasePlayer player)
	{
		base.ClientRPC(global::RpcTarget.Player("Client_EndHazard", player));
		base.CancelInvoke(new Action(this.FailHazardDelayed));
		base.CancelInvoke(new Action(this.ReAttackCheck));
		if (player != null)
		{
			player.RemoveReceiveTickListener(this);
		}
		this.SingularInteractionPlayer = null;
		if (!this.ShouldReposition())
		{
			base.Invoke(new Action(this.ReAttackCheck), this.HazardInterval);
			return;
		}
		Vector3 vector;
		if (this.FindSuitableReposition(out vector))
		{
			this.failedRepositionAttempts = 0;
			this.repositionTo = vector;
			this.repositionLookAtPos = ((player != null) ? player.transform.position : (base.transform.position + Vector3.forward));
			base.Invoke(new Action(this.StartReposition), this.RepositionDelay);
			return;
		}
		this.failedRepositionAttempts++;
		if (this.failedRepositionAttempts <= 3)
		{
			base.Invoke(new Action(this.ReAttackCheck), this.HazardInterval);
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060032AE RID: 12974 RVA: 0x00145A20 File Offset: 0x00143C20
	private bool ShouldReposition()
	{
		if (this.IsCorpse)
		{
			return false;
		}
		float num = this.ChanceToReposition * global::WildlifeHazard.ChanceToRepositionMultiplier;
		return num > 0f && UnityEngine.Random.Range(0f, 1f) <= num;
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x00145A64 File Offset: 0x00143C64
	public virtual void StartReposition()
	{
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x00145A68 File Offset: 0x00143C68
	private bool FindSuitableReposition(out Vector3 pos)
	{
		bool flag = true;
		int num = 0;
		while (flag)
		{
			float d = UnityEngine.Random.Range(this.RepositionRadiusMin, this.RepositionRadiusMax) * global::WildlifeHazard.RepositionRadiusMultiplier;
			float f = UnityEngine.Random.value * 6.2831855f;
			Vector3 a = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
			pos = base.transform.position + a * d;
			bool flag2 = this.ValidatePosition(ref pos);
			if (flag2)
			{
				return true;
			}
			flag = (!flag2 && ++num < global::WildlifeHazard.RepositionAttempts);
		}
		pos = base.transform.position;
		return false;
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x00145B10 File Offset: 0x00143D10
	private bool ValidatePosition(ref Vector3 pos)
	{
		RaycastHit raycastHit;
		if (!UnityEngine.Physics.Raycast(pos + Vector3.up * 3f, Vector3.down, out raycastHit, 6f, 8388608))
		{
			return false;
		}
		if (global::WaterLevel.GetOverallWaterDepth(raycastHit.point, true, false, null) > this.MaxWaterDepth)
		{
			return false;
		}
		if (!global::GamePhysics.LineOfSight(raycastHit.point, raycastHit.point + Vector3.up * 4f, 1075904769, null))
		{
			return false;
		}
		if (!global::GamePhysics.LineOfSight(base.transform.position + Vector3.up * 0.25f, raycastHit.point + Vector3.up * 0.25f, 1075904769, null))
		{
			return false;
		}
		pos = raycastHit.point;
		return true;
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x00145BF8 File Offset: 0x00143DF8
	private void ReAttackCheck()
	{
		if (this.IsCorpse || this.QTETrigger.contents == null || this.QTETrigger.contents.Count == 0)
		{
			base.CancelInvoke(new Action(this.ReAttackCheck));
			return;
		}
		GameObject gameObject = this.QTETrigger.contents.Single<GameObject>();
		if (gameObject == null)
		{
			return;
		}
		global::BaseEntity baseEntity = gameObject.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return;
		}
		this.TriggeredByPlayer(baseEntity as global::BasePlayer);
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x00145C78 File Offset: 0x00143E78
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer)
		{
			if (this.IsCorpse)
			{
				this.OnCorpseAttacked(info);
				return;
			}
			this.OnAliveAttacked(info);
		}
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x00145C9C File Offset: 0x00143E9C
	private void OnCorpseAttacked(global::HitInfo info)
	{
		this.ResetCorpseRemovalTime();
		global::BaseMelee baseMelee = info.Weapon as global::BaseMelee;
		if (baseMelee != null && baseMelee.GetGatherInfoFromIndex(global::ResourceDispenser.GatherType.Flesh).gatherDamage == 0f)
		{
			return;
		}
		this.DeadResourceDispenser.DoGather(info, null);
		if (!info.DidGather)
		{
			base.OnAttacked(info);
		}
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x00145CF0 File Offset: 0x00143EF0
	private void OnAliveAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isServer && info.InitiatorPlayer && !info.damageTypes.IsMeleeType())
		{
			info.InitiatorPlayer.LifeStoryShotHit(info.Weapon);
		}
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x00145D2C File Offset: 0x00143F2C
	public override void OnKilled()
	{
		base.OnKilled();
		if (this.SingularInteractionPlayer != null)
		{
			this.SingularInteractionPlayer.RemoveReceiveTickListener(this);
		}
		this.CancelHazardInvokes();
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x00145D54 File Offset: 0x00143F54
	public override void OnDied(global::HitInfo info)
	{
		if (!base.isServer)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_Died"));
		base.CancelInvoke(new Action(this.ReAttackCheck));
		base.CancelInvoke(new Action(this.FailHazardDelayed));
		if (this.SingularInteractionPlayer != null)
		{
			this.SingularInteractionPlayer.RemoveReceiveTickListener(this);
		}
		if (this.IsCorpse)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		if (info != null)
		{
			global::BasePlayer initiatorPlayer = info.InitiatorPlayer;
			if (initiatorPlayer != null)
			{
				initiatorPlayer.LifeStoryKill(this);
			}
		}
		this.TurnIntoCorpse();
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x00145DE8 File Offset: 0x00143FE8
	public void TurnIntoCorpse()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		base.SetHealth(this.MaxHealth());
		this.lifestate = global::BaseCombatEntity.LifeState.Alive;
		this.DeadResourceDispenser.enabled = true;
		this.baseProtection = this.DeadProtectionProperties;
		this.sendsHitNotification = false;
		this.ResetCorpseRemovalTime();
	}

	// Token: 0x060032B9 RID: 12985 RVA: 0x00145E3C File Offset: 0x0014403C
	private void CancelHazardInvokes()
	{
		base.CancelInvoke(new Action(this.FailHazardDelayed));
		base.CancelInvoke(new Action(this.StartReposition));
		base.CancelInvoke(new Action(this.ReAttackCheck));
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x00145E78 File Offset: 0x00144078
	public void ResetCorpseRemovalTime()
	{
		this.ResetCorpseRemovalTime(ConVar.Server.corpsedespawn);
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x00145E88 File Offset: 0x00144088
	public void ResetCorpseRemovalTime(float dur)
	{
		using (TimeWarning.New("ResetRemovalTime", 0))
		{
			if (base.IsInvoking(new Action(this.RemoveCorpse)))
			{
				base.CancelInvoke(new Action(this.RemoveCorpse));
			}
			base.Invoke(new Action(this.RemoveCorpse), dur);
		}
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x00145EF8 File Offset: 0x001440F8
	public void RemoveCorpse()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x00145F04 File Offset: 0x00144104
	bool global::IReceivePlayerTickListener.ShouldRemoveOnPlayerDeath()
	{
		return true;
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x00145F08 File Offset: 0x00144108
	void global::IReceivePlayerTickListener.OnReceivePlayerTick(global::BasePlayer player, PlayerTick msg)
	{
		if (player == null)
		{
			return;
		}
		if (player != this.SingularInteractionPlayer)
		{
			return;
		}
		if (player.serverInput.WasJustPressed(this.ReactionSaveButton))
		{
			this.EndHazard(player, true);
		}
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x00145F40 File Offset: 0x00144140
	public virtual float GetReactionTime(global::BasePlayer player)
	{
		float num = (player == null || player.net == null || player.net.connection == null) ? 0f : ((float)Network.Net.sv.GetAveragePing(player.net.connection) / 1000f);
		return this.SavingReactionTime * global::WildlifeHazard.ReactionTimeMultiplier + num;
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x00145FA0 File Offset: 0x001441A0
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
		if (base.isServer)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_Hurt"));
		}
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x00145FC4 File Offset: 0x001441C4
	protected bool CanSeeTarget(Transform targetTransform)
	{
		return !(targetTransform == null) && global::GamePhysics.LineOfSight(base.transform.position + Vector3.up * 0.25f, targetTransform.position + Vector3.up * 0.25f, 1075904769, null);
	}

	// Token: 0x04001DA3 RID: 7587
	public const global::BaseEntity.Flags Flag_IsCorpse = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04001DA4 RID: 7588
	[ServerVar]
	public static float ClientTickRate = 0.1f;

	// Token: 0x04001DA5 RID: 7589
	[ServerVar]
	public static float ReactionTimeMultiplier = 1f;

	// Token: 0x04001DA6 RID: 7590
	[ServerVar]
	public static float ChanceToRepositionMultiplier = 1f;

	// Token: 0x04001DA7 RID: 7591
	[ServerVar]
	public static float RepositionRadiusMultiplier = 1f;

	// Token: 0x04001DA8 RID: 7592
	[ServerVar]
	public static float RepositionTimerMultiplier = 1f;

	// Token: 0x04001DA9 RID: 7593
	[ServerVar]
	public static int RepositionAttempts = 5;

	// Token: 0x04001DAA RID: 7594
	[Header("Wildlife Hazard")]
	public global::BUTTON ReactionSaveButton;

	// Token: 0x04001DAB RID: 7595
	public float SavingReactionTime = 2f;

	// Token: 0x04001DAC RID: 7596
	public float Damage = 20f;

	// Token: 0x04001DAD RID: 7597
	public float HazardInterval = 10f;

	// Token: 0x04001DAE RID: 7598
	public Rust.DamageType DamageType = Rust.DamageType.Bite;

	// Token: 0x04001DAF RID: 7599
	public float ChanceToReposition = 0.5f;

	// Token: 0x04001DB0 RID: 7600
	public float RepositionDelay = 1.25f;

	// Token: 0x04001DB1 RID: 7601
	public float RepositionTimer = 2f;

	// Token: 0x04001DB2 RID: 7602
	public float RepositionRadiusMin = 2f;

	// Token: 0x04001DB3 RID: 7603
	public float RepositionRadiusMax = 4f;

	// Token: 0x04001DB4 RID: 7604
	public Transform ClientArtRoot;

	// Token: 0x04001DB5 RID: 7605
	public global::TriggerQTE QTETrigger;

	// Token: 0x04001DB6 RID: 7606
	public global::TriggerBase ClientTrigger;

	// Token: 0x04001DB7 RID: 7607
	public float LookSpeed = 10f;

	// Token: 0x04001DB8 RID: 7608
	public float MinTurnDegrees = 45f;

	// Token: 0x04001DB9 RID: 7609
	public float MinFastTurnDistance = 2f;

	// Token: 0x04001DBA RID: 7610
	public float MaxWaterDepth = 0.1f;

	// Token: 0x04001DBB RID: 7611
	public float SlitherDuration = 1f;

	// Token: 0x04001DBC RID: 7612
	public float SlitherSpeed = 2f;

	// Token: 0x04001DBD RID: 7613
	public global::GameObjectRef CorpsePrefab;

	// Token: 0x04001DBE RID: 7614
	public global::GameObjectRef BitFX;

	// Token: 0x04001DBF RID: 7615
	[Header("Wildlife Hazad Visuals")]
	public Animator Animator;

	// Token: 0x04001DC0 RID: 7616
	public global::GameObjectRef PrefabRepositionEffect;

	// Token: 0x04001DC1 RID: 7617
	public global::GameObjectRef PrefabReappearEffect;

	// Token: 0x04001DC2 RID: 7618
	[Header("Wildlife Hazard Audio")]
	public global::SoundDefinition HazardTriggeredSound;

	// Token: 0x04001DC3 RID: 7619
	public bool PlayAlertSounds = true;

	// Token: 0x04001DC4 RID: 7620
	public global::SoundDefinition AlertIntervalSound;

	// Token: 0x04001DC5 RID: 7621
	public global::SoundDefinition AttackSound;

	// Token: 0x04001DC6 RID: 7622
	public float AlertSoundMinInterval = 3f;

	// Token: 0x04001DC7 RID: 7623
	public float AlertSoundMaxInterval = 5f;

	// Token: 0x04001DC8 RID: 7624
	public global::SoundDefinition RepositionDisappearSound;

	// Token: 0x04001DC9 RID: 7625
	public global::SoundDefinition RepositionReappearSound;

	// Token: 0x04001DCA RID: 7626
	[Header("Wildlife Hazard Corpse")]
	public global::ResourceDispenser DeadResourceDispenser;

	// Token: 0x04001DCB RID: 7627
	public global::ProtectionProperties DeadProtectionProperties;

	// Token: 0x04001DCC RID: 7628
	[Tooltip("If enabled, only triggers for one player at a time")]
	public bool SingularInteraction = true;

	// Token: 0x04001DCE RID: 7630
	public float AttackRange = 1.5f;

	// Token: 0x04001DCF RID: 7631
	public float AlertToIdleCooldown = 5f;

	// Token: 0x04001DD0 RID: 7632
	protected const int placementMask = 8388608;

	// Token: 0x04001DD1 RID: 7633
	protected const int blockMask = 1075904769;

	// Token: 0x04001DD2 RID: 7634
	protected Vector3 repositionLookAtPos;

	// Token: 0x04001DD3 RID: 7635
	protected Vector3 repositionTo;

	// Token: 0x04001DD4 RID: 7636
	protected int failedRepositionAttempts;
}
