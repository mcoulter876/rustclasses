using System;
using Facepunch;
using UnityEngine;
using UnityEngine.Events;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F7 RID: 6391
	[global::SoftRequireComponent(typeof(SenseComponent))]
	public class NPCEncounterTimer : global::EntityComponent<global::BaseEntity>, IServerComponent
	{
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x0600931D RID: 37661 RVA: 0x00345028 File Offset: 0x00343228
		// (set) Token: 0x0600931E RID: 37662 RVA: 0x00345064 File Offset: 0x00343264
		private double LastTickTime
		{
			get
			{
				double num = this._lastTickTime.GetValueOrDefault();
				if (this._lastTickTime == null)
				{
					num = Time.timeAsDouble;
					this._lastTickTime = new double?(num);
					return num;
				}
				return num;
			}
			set
			{
				this._lastTickTime = new double?(value);
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x0600931F RID: 37663 RVA: 0x00345074 File Offset: 0x00343274
		private SenseComponent Senses
		{
			get
			{
				SenseComponent result;
				if ((result = this._senseComponent) == null)
				{
					result = (this._senseComponent = base.baseEntity.GetComponent<SenseComponent>());
				}
				return result;
			}
		}

		// Token: 0x06009320 RID: 37664 RVA: 0x003450A0 File Offset: 0x003432A0
		public void Tick()
		{
			float num = (float)(Time.timeAsDouble - this.LastTickTime);
			this.LastTickTime = Time.timeAsDouble;
			global::BaseEntity entity;
			bool flag = this.Senses.FindTarget(out entity);
			if (this.encounterRemainingTimeSeconds != null && !flag)
			{
				this.encounterRemainingTimeSeconds = null;
				return;
			}
			if (this.encounterRemainingTimeSeconds == null && flag)
			{
				this.StartTimer();
				return;
			}
			if (this.encounterRemainingTimeSeconds == null)
			{
				return;
			}
			global::BaseCombatEntity baseCombatEntity = base.baseEntity as global::BaseCombatEntity;
			if (baseCombatEntity != null && baseCombatEntity.SecondsSinceAttacked < 5f)
			{
				this.StartTimer();
				using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
				{
					this.Senses.GetInitialAllies(pooledList);
					foreach (global::BaseEntity baseEntity in pooledList)
					{
						baseEntity.GetComponent<NPCEncounterTimer>().StartTimer();
					}
				}
			}
			float num2 = 1f;
			global::BasePlayer basePlayer;
			if (entity.ToNonNpcPlayer(out basePlayer) && basePlayer.isMounted)
			{
				num2 = 12f;
			}
			else if (Trans_TargetIsNearFire.Test(base.baseEntity, this.Senses, false))
			{
				num2 = 4f;
			}
			this.encounterRemainingTimeSeconds -= num * num2;
			float? num3 = this.encounterRemainingTimeSeconds;
			float num4 = 0f;
			if (num3.GetValueOrDefault() <= num4 & num3 != null)
			{
				this.GiveUp();
				using (PooledList<global::BaseEntity> pooledList2 = Pool.Get<PooledList<global::BaseEntity>>())
				{
					this.Senses.GetInitialAllies(pooledList2);
					foreach (global::BaseEntity baseEntity2 in pooledList2)
					{
						baseEntity2.GetComponent<NPCEncounterTimer>().GiveUp();
					}
				}
			}
		}

		// Token: 0x06009321 RID: 37665 RVA: 0x003452BC File Offset: 0x003434BC
		private void StartTimer()
		{
			this.encounterRemainingTimeSeconds = new float?(this.giveUpDurationSeconds);
		}

		// Token: 0x06009322 RID: 37666 RVA: 0x003452D0 File Offset: 0x003434D0
		private void GiveUp()
		{
			if (this.encounterRemainingTimeSeconds == null)
			{
				return;
			}
			this.encounterRemainingTimeSeconds = null;
			this.onShouldGiveUp.Invoke();
		}

		// Token: 0x04008C95 RID: 35989
		public float giveUpDurationSeconds = 120f;

		// Token: 0x04008C96 RID: 35990
		[NonSerialized]
		public UnityEvent onShouldGiveUp = new UnityEvent();

		// Token: 0x04008C97 RID: 35991
		private const float fireTimeMultiplier = 4f;

		// Token: 0x04008C98 RID: 35992
		private const float mountedTimeMultiplier = 12f;

		// Token: 0x04008C99 RID: 35993
		private float? encounterRemainingTimeSeconds;

		// Token: 0x04008C9A RID: 35994
		private double? _lastTickTime;

		// Token: 0x04008C9B RID: 35995
		private SenseComponent _senseComponent;
	}
}
