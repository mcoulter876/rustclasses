using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200188C RID: 6284
	[Serializable]
	public class State_ScientistSurprised : FSMStateBase
	{
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06009138 RID: 37176 RVA: 0x00339EC0 File Offset: 0x003380C0
		private NpcShootingComponent Shooting
		{
			get
			{
				NpcShootingComponent result;
				if ((result = this._shooting) == null)
				{
					result = (this._shooting = this.Owner.GetComponent<NpcShootingComponent>());
				}
				return result;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06009139 RID: 37177 RVA: 0x00339EEC File Offset: 0x003380EC
		private NpcBarkComponent BarkComponent
		{
			get
			{
				NpcBarkComponent result;
				if ((result = this._barkComponent) == null)
				{
					result = (this._barkComponent = this.Owner.GetComponent<NpcBarkComponent>());
				}
				return result;
			}
		}

		// Token: 0x0600913A RID: 37178 RVA: 0x00339F18 File Offset: 0x00338118
		public override EFSMStateStatus OnStateEnter()
		{
			Vector3 a;
			if (!base.Senses.FindTargetLKP(out a, false, false, true))
			{
				return EFSMStateStatus.Failure;
			}
			this.startRotation = this.Owner.transform.rotation;
			base.Agent.overrideDirection = new Vector3?((this.startRotation * Vector3.forward).NormalizeXZ());
			this.pauseHandle = base.Agent.Pause();
			this.Shooting.AllowShooting = false;
			this.Shooting.AllowBeingAccurate = false;
			this.BarkComponent.PlayVoicelineFromCategory(this.voicelineCategory, null);
			this.elapsedTime = 0f;
			this.elapsedTimeShooting = 0f;
			if (this.angularSpeedOverride > 0f)
			{
				base.Agent.overrideAngularSpeed = new float?(this.angularSpeedOverride);
			}
			this.wasSurprisedFromBehind = (Vector3.Angle(this.Owner.transform.forward, (a - this.Owner.transform.position).WithY(0f)) > 60f);
			return base.OnStateEnter();
		}

		// Token: 0x0600913B RID: 37179 RVA: 0x0033A034 File Offset: 0x00338234
		public override EFSMStateStatus OnStateUpdate(float deltaTime)
		{
			Vector3 a;
			if (!base.Senses.FindTargetLKP(out a, true, false, false))
			{
				return EFSMStateStatus.Failure;
			}
			EFSMStateStatus result = base.OnStateUpdate(deltaTime);
			this.elapsedTime += deltaTime;
			if (!this.wasSurprisedFromBehind || this.elapsedTime >= this.timeBeforeTurning)
			{
				Vector3 vector = a - base.Senses.EyePosition;
				base.Agent.overrideDirection = new Vector3?(vector);
				Vector3 v = this.Owner.WorldToNavMeshSpace.MultiplyVector(vector);
				base.Agent.Move(-v.NormalizeXZ() * deltaTime * 1.7f);
			}
			if (this.elapsedTime >= this.minTimeBeforeShooting && Vector3.Angle(this.Owner.transform.forward, (a - this.Owner.transform.position).WithY(0f)) <= 5f)
			{
				this.Shooting.AllowShooting = true;
			}
			if (this.Shooting.AllowShooting)
			{
				this.elapsedTimeShooting += deltaTime;
				if (this.elapsedTimeShooting >= this.shootingDuration)
				{
					return EFSMStateStatus.Success;
				}
			}
			if (this.elapsedTime > this.maxDuration)
			{
				return EFSMStateStatus.Success;
			}
			return result;
		}

		// Token: 0x0600913C RID: 37180 RVA: 0x0033A174 File Offset: 0x00338374
		public override void OnStateExit()
		{
			base.Agent.overrideAngularSpeed = null;
			base.Agent.overrideDirection = null;
			base.Agent.Unpause(ref this.pauseHandle);
			this.Shooting.AllowShooting = true;
			this.Shooting.AllowBeingAccurate = true;
			base.OnStateExit();
		}

		// Token: 0x04008B04 RID: 35588
		public float angularSpeedOverride;

		// Token: 0x04008B05 RID: 35589
		public float timeBeforeTurning;

		// Token: 0x04008B06 RID: 35590
		public float minTimeBeforeShooting = 0.6f;

		// Token: 0x04008B07 RID: 35591
		public float shootingDuration = 0.4f;

		// Token: 0x04008B08 RID: 35592
		public float maxDuration = 1f;

		// Token: 0x04008B09 RID: 35593
		public ENPCVoicelineCategory voicelineCategory = ENPCVoicelineCategory.Surprise;

		// Token: 0x04008B0A RID: 35594
		private NpcShootingComponent _shooting;

		// Token: 0x04008B0B RID: 35595
		private NpcBarkComponent _barkComponent;

		// Token: 0x04008B0C RID: 35596
		private float elapsedTime;

		// Token: 0x04008B0D RID: 35597
		private float elapsedTimeShooting;

		// Token: 0x04008B0E RID: 35598
		private Quaternion startRotation;

		// Token: 0x04008B0F RID: 35599
		private LockState.LockHandle pauseHandle;

		// Token: 0x04008B10 RID: 35600
		private bool wasSurprisedFromBehind;
	}
}
