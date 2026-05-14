using System;
using Facepunch.CardGames;
using UnityEngine;

// Token: 0x0200087D RID: 2173
public class BlackjackMachine : global::BaseCardGameEntity
{
	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x060049FD RID: 18941 RVA: 0x001B015C File Offset: 0x001AE35C
	// (set) Token: 0x060049FE RID: 18942 RVA: 0x001B0164 File Offset: 0x001AE364
	[ServerVar(Help = "Maximum initial bet per round")]
	public static int maxbet
	{
		get
		{
			return global::BlackjackMachine._maxbet;
		}
		set
		{
			global::BlackjackMachine._maxbet = Mathf.Clamp(value, 25, 1000000);
		}
	}

	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x060049FF RID: 18943 RVA: 0x001B0178 File Offset: 0x001AE378
	protected override float MaxStorageInteractionDist
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x06004A00 RID: 18944 RVA: 0x001B0180 File Offset: 0x001AE380
	public override void InitShared()
	{
		base.InitShared();
		this.controller = (Facepunch.CardGames.BlackjackController)base.GameController;
	}

	// Token: 0x06004A01 RID: 18945 RVA: 0x001B019C File Offset: 0x001AE39C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x06004A02 RID: 18946 RVA: 0x001B01A8 File Offset: 0x001AE3A8
	public override void PlayerStorageChanged()
	{
		base.PlayerStorageChanged();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x04003654 RID: 13908
	[SerializeField]
	[Header("Blackjack Machine")]
	private global::GameObjectRef mainScreenPrefab;

	// Token: 0x04003655 RID: 13909
	[SerializeField]
	private global::GameObjectRef smallScreenPrefab;

	// Token: 0x04003656 RID: 13910
	[SerializeField]
	private Transform mainScreenParent;

	// Token: 0x04003657 RID: 13911
	[SerializeField]
	private Transform[] smallScreenParents;

	// Token: 0x04003658 RID: 13912
	private static int _maxbet = 500;

	// Token: 0x04003659 RID: 13913
	private Facepunch.CardGames.BlackjackController controller;

	// Token: 0x0400365A RID: 13914
	private global::BlackjackMainScreenUI mainScreenUI;

	// Token: 0x0400365B RID: 13915
	private global::BlackjackSmallScreenUI[] smallScreenUIs = new global::BlackjackSmallScreenUI[3];
}
