using System;
using Network;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200184F RID: 6223
	public class TigerSneakTelegraphGrowl : global::EntityComponent<global::BaseEntity>
	{
		// Token: 0x06009014 RID: 36884 RVA: 0x00332164 File Offset: 0x00330364
		public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
		{
			using (TimeWarning.New("TigerSneakTelegraphGrowl.OnRpcMessage", 0))
			{
			}
			return base.OnRpcMessage(player, rpc, msg);
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06009015 RID: 36885 RVA: 0x003321A4 File Offset: 0x003303A4
		private SenseComponent Senses
		{
			get
			{
				SenseComponent result;
				if ((result = this._senses) == null)
				{
					result = (this._senses = base.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009016 RID: 36886 RVA: 0x003321CC File Offset: 0x003303CC
		public override void InitShared()
		{
			base.InitShared();
			if (!base.baseEntity.isServer)
			{
				return;
			}
			base.InvokeRepeating(new Action(this.Tick), 0f, 0.5f);
		}

		// Token: 0x06009017 RID: 36887 RVA: 0x00332200 File Offset: 0x00330400
		public override void DestroyShared()
		{
			base.DestroyShared();
			if (!base.baseEntity.isServer)
			{
				return;
			}
			base.CancelInvoke(new Action(this.Tick));
			this.UpdateTarget(null);
		}

		// Token: 0x06009018 RID: 36888 RVA: 0x00332230 File Offset: 0x00330430
		private void Tick()
		{
			global::BaseEntity baseEntity;
			this.Senses.FindTarget(out baseEntity);
			this.UpdateTarget(baseEntity);
			if (this.targetPlayer == null)
			{
				return;
			}
			if (this.lastGrowlTime != null && (double)Time.time - this.lastGrowlTime.Value < (double)TigerSneakTelegraphGrowl.minTimeBetweenGrowls)
			{
				return;
			}
			SenseComponent.VisibilityStatus visibilityStatus;
			if (!this.Senses.GetVisibilityStatus(baseEntity, out visibilityStatus))
			{
				return;
			}
			if (this.numGrowlsForCurrentPlayer >= TigerSneakTelegraphGrowl.growlDistances.Length)
			{
				return;
			}
			float num = TigerSneakTelegraphGrowl.growlDistances[this.numGrowlsForCurrentPlayer];
			if (Vector3.Distance(baseEntity.transform.position, base.transform.position) > num)
			{
				return;
			}
			if (visibilityStatus.timeNotWatched <= 0f)
			{
				return;
			}
			if (Trans_IsInTargetViewCone.IsInTargetViewCone(this.Senses, TigerSneakTelegraphGrowl.minAngle))
			{
				return;
			}
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_PlayTigerSneakTelegraphGrowl"));
			this.lastGrowlTime = new double?(Time.timeAsDouble);
			this.numGrowlsForCurrentPlayer++;
		}

		// Token: 0x06009019 RID: 36889 RVA: 0x0033232C File Offset: 0x0033052C
		private void UpdateTarget(global::BaseEntity newTarget)
		{
			global::BasePlayer basePlayer = this.targetPlayer;
			this.targetPlayer = (newTarget as global::BasePlayer);
			if (basePlayer != this.targetPlayer)
			{
				if (basePlayer.IsValid())
				{
					basePlayer.ClientRPC(global::RpcTarget.Player("CL_AddPredatorHuntingPlayer", basePlayer), false);
				}
				if (this.targetPlayer.IsValid())
				{
					this.targetPlayer.ClientRPC(global::RpcTarget.Player("CL_AddPredatorHuntingPlayer", this.targetPlayer), true);
				}
				this.lastGrowlTime = null;
				this.numGrowlsForCurrentPlayer = 0;
			}
		}

		// Token: 0x04008A29 RID: 35369
		[SerializeField]
		private global::SoundDefinition growlSound;

		// Token: 0x04008A2A RID: 35370
		[ServerVar(Help = "Minimum angle for the tiger to growl when stalking a player")]
		public static float minAngle = 60f;

		// Token: 0x04008A2B RID: 35371
		[ServerVar(Help = "Time between growls when stalking a player")]
		public static float minTimeBetweenGrowls = 5f;

		// Token: 0x04008A2C RID: 35372
		private static readonly float[] growlDistances = new float[]
		{
			50f,
			30f,
			20f
		};

		// Token: 0x04008A2D RID: 35373
		private SenseComponent _senses;

		// Token: 0x04008A2E RID: 35374
		private double? lastGrowlTime;

		// Token: 0x04008A2F RID: 35375
		private global::BasePlayer targetPlayer;

		// Token: 0x04008A30 RID: 35376
		private int numGrowlsForCurrentPlayer;
	}
}
