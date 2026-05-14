using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000430 RID: 1072
public class CinematicScenePlaybackEntity : global::BaseEntity
{
	// Token: 0x060037C9 RID: 14281 RVA: 0x0015EC50 File Offset: 0x0015CE50
	public void SignalKillPlayer()
	{
		if (base.isServer)
		{
			global::BasePlayer basePlayer = this.currentPlayer.Get(true);
			if (basePlayer != null)
			{
				global::TutorialIsland currentTutorialIsland = basePlayer.GetCurrentTutorialIsland();
				if (currentTutorialIsland != null)
				{
					currentTutorialIsland.OnPlayerCompletedTutorial(basePlayer, false, true);
				}
			}
		}
	}

	// Token: 0x060037CA RID: 14282 RVA: 0x0015EC94 File Offset: 0x0015CE94
	public void SignalFadeToBlack()
	{
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x0015EC98 File Offset: 0x0015CE98
	public void AssignPlayer(global::BasePlayer bp)
	{
		this.currentPlayer.Set(bp);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x0015ECB0 File Offset: 0x0015CEB0
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.Timeout), this.Duration);
	}

	// Token: 0x060037CD RID: 14285 RVA: 0x0015ECD0 File Offset: 0x0015CED0
	private void Timeout()
	{
		global::BasePlayer basePlayer = this.currentPlayer.Get(true);
		if (basePlayer != null)
		{
			basePlayer.Respawn();
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x0015ED00 File Offset: 0x0015CF00
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		global::BasePlayer basePlayer = this.currentPlayer.Get(true);
		if (basePlayer != null)
		{
			if (info.msg.cinematicEntity == null)
			{
				info.msg.cinematicEntity = Pool.Get<ProtoBuf.CinematicEntity>();
			}
			info.msg.cinematicEntity.targetPlayer = basePlayer.net.ID;
		}
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x0015ED64 File Offset: 0x0015CF64
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.currentPlayer.Set(null);
		if (info.msg.cinematicEntity != null)
		{
			this.currentPlayer.uid = info.msg.cinematicEntity.targetPlayer;
		}
	}

	// Token: 0x040023A6 RID: 9126
	public Animator RootAnimator;

	// Token: 0x040023A7 RID: 9127
	public global::GameObjectRef CinematicUI;

	// Token: 0x040023A8 RID: 9128
	public float Duration = 10f;

	// Token: 0x040023A9 RID: 9129
	public GameObject DebugRoot;

	// Token: 0x040023AA RID: 9130
	public bool ShowDebugRoot;

	// Token: 0x040023AB RID: 9131
	public Transform LookPosition;

	// Token: 0x040023AC RID: 9132
	public bool UseCinemachineBrain = true;

	// Token: 0x040023AD RID: 9133
	public bool HidePlayerLegs = true;

	// Token: 0x040023AE RID: 9134
	public float FadeToBlackTime = 0.5f;

	// Token: 0x040023AF RID: 9135
	private global::EntityRef<global::BasePlayer> currentPlayer;
}
