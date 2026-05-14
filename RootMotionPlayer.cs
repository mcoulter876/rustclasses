using System;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001900 RID: 6400
	[global::SoftRequireComponent(typeof(LimitedTurnNavAgent))]
	public class RootMotionPlayer : global::EntityComponent<global::BaseEntity>, IServerComponent
	{
		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x0600932C RID: 37676 RVA: 0x003459E8 File Offset: 0x00343BE8
		private LimitedTurnNavAgent Agent
		{
			get
			{
				LimitedTurnNavAgent result;
				if ((result = this._agent) == null)
				{
					result = (this._agent = base.baseEntity.GetComponent<LimitedTurnNavAgent>());
				}
				return result;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x0600932D RID: 37677 RVA: 0x00345A14 File Offset: 0x00343C14
		private Action PlayServerTickAction
		{
			get
			{
				Action result;
				if ((result = this._playServerTickAction) == null)
				{
					result = (this._playServerTickAction = new Action(this.PlayServerTick));
				}
				return result;
			}
		}

		// Token: 0x0600932E RID: 37678 RVA: 0x00345A40 File Offset: 0x00343C40
		public RootMotionPlayer.PlayServerState PlayServerAndTakeFromPool(global::RootMotionData data)
		{
			RootMotionPlayer.PlayServerState playServerState = RootMotionPlayer.PlayServerState.TakeFromPool(data, base.baseEntity.transform);
			this.PlayServer(playServerState);
			return playServerState;
		}

		// Token: 0x0600932F RID: 37679 RVA: 0x00345A68 File Offset: 0x00343C68
		public RootMotionPlayer.PlayServerState PlayServerAndTakeFromPool(AnimationClip data)
		{
			RootMotionPlayer.PlayServerState playServerState = RootMotionPlayer.PlayServerState.TakeFromPool(data, base.baseEntity.transform);
			this.PlayServer(playServerState);
			return playServerState;
		}

		// Token: 0x06009330 RID: 37680 RVA: 0x00345A90 File Offset: 0x00343C90
		public void PlayServer(RootMotionPlayer.PlayServerState state)
		{
			if (ConVar.AI.logIssues && state.rmData == null && state.animClip == null)
			{
				Debug.LogError("RootMotionPlayer.PlayServer: state.rmData and state.animClip are both null");
				return;
			}
			if (this.currentPlayState != null)
			{
				this.StopServer(this.currentPlayState, true);
			}
			this.currentPlayState = state;
			this.currentPlayState.isPlaying = true;
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_PlayMontageDelayed"), this.currentPlayState.GetAnimHash());
			this.lockHandle = this.Agent.Pause();
			base.baseEntity.InvokeRepeating(this.PlayServerTickAction, 0f, 0f);
		}

		// Token: 0x06009331 RID: 37681 RVA: 0x00345B40 File Offset: 0x00343D40
		public void PlayServerAdditive(AnimationClip animClip)
		{
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_PlayAdditiveMontage"), Animator.StringToHash(animClip.name));
		}

		// Token: 0x06009332 RID: 37682 RVA: 0x00345B64 File Offset: 0x00343D64
		private void PlayServerTick()
		{
			using (TimeWarning.New("RootMotionPlayer:PlayServerTick", 0))
			{
				Vector3 position = base.baseEntity.transform.position;
				Quaternion rotation = base.baseEntity.transform.rotation;
				bool flag = !this.currentPlayState.Step(UnityEngine.Time.deltaTime, ref position, ref rotation, this.rootBoneLocalZOffset);
				if (this.currentPlayState.rmData != null)
				{
					if (this.currentPlayState.constrainToNavmesh)
					{
						this.Agent.Move(position - base.baseEntity.transform.position);
					}
					else
					{
						base.baseEntity.transform.position = position;
					}
					base.baseEntity.transform.rotation = rotation;
				}
				if (flag)
				{
					this.StopServer(this.currentPlayState, false);
					this.currentPlayState = null;
				}
			}
		}

		// Token: 0x06009333 RID: 37683 RVA: 0x00345C54 File Offset: 0x00343E54
		public void Track(Vector3 targetPos, float trackingSpeed = 45f, float? timeStep = null)
		{
			if (this.currentPlayState == null)
			{
				return;
			}
			if (this.currentPlayState.rmData == null)
			{
				return;
			}
			if (timeStep == null)
			{
				timeStep = new float?(UnityEngine.Time.deltaTime);
			}
			base.baseEntity.transform.rotation = this.currentPlayState.Track(base.transform.position, targetPos, base.baseEntity.transform.rotation, trackingSpeed, timeStep.Value);
		}

		// Token: 0x06009334 RID: 37684 RVA: 0x00345CD4 File Offset: 0x00343ED4
		private void StopServer(RootMotionPlayer.PlayServerState state, bool interrupt = true)
		{
			if (state == null)
			{
				return;
			}
			if (!state.isPlaying)
			{
				return;
			}
			state.isPlaying = false;
			if (state == this.currentPlayState)
			{
				base.baseEntity.CancelInvoke(this.PlayServerTickAction);
				this.Agent.Unpause(ref this.lockHandle);
				this.currentPlayState = null;
			}
			if (interrupt)
			{
				base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("CL_StopMontage"));
			}
		}

		// Token: 0x06009335 RID: 37685 RVA: 0x00345D40 File Offset: 0x00343F40
		public void StopServerAndReturnToPool(ref RootMotionPlayer.PlayServerState state, bool interrupt = true)
		{
			if (state == null)
			{
				return;
			}
			this.StopServer(state, interrupt);
			Facepunch.Pool.Free<RootMotionPlayer.PlayServerState>(ref state);
		}

		// Token: 0x04008CB8 RID: 36024
		[SerializeField]
		private float rootBoneLocalZOffset;

		// Token: 0x04008CB9 RID: 36025
		private LimitedTurnNavAgent _agent;

		// Token: 0x04008CBA RID: 36026
		private RootMotionPlayer.PlayServerState currentPlayState;

		// Token: 0x04008CBB RID: 36027
		private Action _playServerTickAction;

		// Token: 0x04008CBC RID: 36028
		private LockState.LockHandle lockHandle;

		// Token: 0x02001901 RID: 6401
		public struct Warp
		{
			// Token: 0x06009337 RID: 37687 RVA: 0x00345D60 File Offset: 0x00343F60
			public Warp(float startTime, float endTime, Vector3 translationScale, float rotationScale = 1f)
			{
				this.startTime = startTime;
				this.endTime = endTime;
				this.translationScale = translationScale;
				this.rotationScale = rotationScale;
			}

			// Token: 0x04008CBD RID: 36029
			public float startTime;

			// Token: 0x04008CBE RID: 36030
			public float endTime;

			// Token: 0x04008CBF RID: 36031
			public Vector3 translationScale;

			// Token: 0x04008CC0 RID: 36032
			public float rotationScale;
		}

		// Token: 0x02001902 RID: 6402
		public class PlayServerState : Facepunch.Pool.IPooled
		{
			// Token: 0x06009338 RID: 37688 RVA: 0x00345D80 File Offset: 0x00343F80
			public void Reset()
			{
				this.isPlaying = false;
				this.rmData = null;
				this.animClip = null;
				this.initialRotation = Quaternion.identity;
				this.warps = null;
				this.constrainToNavmesh = true;
				this.elapsedTime = 0f;
				this.ServerTickAction = null;
				this.lastUnscaledOffset = Vector3.zero;
				this.lastUnscaledRotation = 0f;
			}

			// Token: 0x06009339 RID: 37689 RVA: 0x00345DE4 File Offset: 0x00343FE4
			void Facepunch.Pool.IPooled.EnterPool()
			{
				this.Reset();
			}

			// Token: 0x0600933A RID: 37690 RVA: 0x00345DEC File Offset: 0x00343FEC
			void Facepunch.Pool.IPooled.LeavePool()
			{
				this.Reset();
			}

			// Token: 0x0600933B RID: 37691 RVA: 0x00345DF4 File Offset: 0x00343FF4
			public static RootMotionPlayer.PlayServerState TakeFromPool(global::RootMotionData data, Transform transform)
			{
				RootMotionPlayer.PlayServerState playServerState = Facepunch.Pool.Get<RootMotionPlayer.PlayServerState>();
				playServerState.rmData = data;
				playServerState.initialLocation = transform.position;
				playServerState.initialRotation = transform.rotation;
				return playServerState;
			}

			// Token: 0x0600933C RID: 37692 RVA: 0x00345E1C File Offset: 0x0034401C
			public static RootMotionPlayer.PlayServerState TakeFromPool(AnimationClip data, Transform transform)
			{
				RootMotionPlayer.PlayServerState playServerState = Facepunch.Pool.Get<RootMotionPlayer.PlayServerState>();
				playServerState.animClip = data;
				playServerState.initialLocation = transform.position;
				playServerState.initialRotation = transform.rotation;
				return playServerState;
			}

			// Token: 0x0600933D RID: 37693 RVA: 0x00345E44 File Offset: 0x00344044
			public int GetAnimHash()
			{
				if (this.rmData != null)
				{
					if (this.rmData.inPlaceAnimation == null)
					{
						Debug.LogError("RootMotionPlayer.PlayServer: rmData.inPlaceAnimation is null for " + this.rmData.name);
					}
					return Animator.StringToHash(this.rmData.inPlaceAnimation.name);
				}
				if (this.animClip == null)
				{
					Debug.LogError("RootMotionPlayer.PlayServer: animClip is null");
				}
				return Animator.StringToHash(this.animClip.name);
			}

			// Token: 0x0600933E RID: 37694 RVA: 0x00345ECC File Offset: 0x003440CC
			public float GetAnimLength()
			{
				if (!(this.rmData != null))
				{
					return this.animClip.length;
				}
				return this.rmData.inPlaceAnimation.length;
			}

			// Token: 0x0600933F RID: 37695 RVA: 0x00345EF8 File Offset: 0x003440F8
			public bool Step(float deltaTime, ref Vector3 location, ref Quaternion rotation, float rootBoneLocalZOffset = 0f)
			{
				if (this.elapsedTime >= this.GetAnimLength())
				{
					return false;
				}
				if (this.rmData == null)
				{
					this.elapsedTime += deltaTime;
					return this.elapsedTime < this.GetAnimLength() - 0.25f;
				}
				Vector3 zero = Vector3.zero;
				zero.x = this.rmData.xMotionCurve.Evaluate(this.elapsedTime);
				zero.y = (this.constrainToNavmesh ? 0f : this.rmData.yMotionCurve.Evaluate(this.elapsedTime));
				zero.z = this.rmData.zMotionCurve.Evaluate(this.elapsedTime);
				float num = this.rmData.yRotationCurve.Evaluate(this.elapsedTime);
				Vector3 point = zero - this.lastUnscaledOffset;
				float num2 = num - this.lastUnscaledRotation;
				this.lastUnscaledOffset = zero;
				this.lastUnscaledRotation = num;
				if (this.warps != null)
				{
					foreach (RootMotionPlayer.Warp warp in this.warps)
					{
						if (warp.startTime <= this.elapsedTime && this.elapsedTime <= warp.endTime)
						{
							point.x *= warp.translationScale.x;
							point.y *= warp.translationScale.y;
							point.z *= warp.translationScale.z;
							num2 *= warp.rotationScale;
						}
					}
				}
				Vector3 b = this.initialRotation * point;
				location -= rotation * (Vector3.forward * -rootBoneLocalZOffset);
				location += b;
				rotation *= Quaternion.Euler(0f, num2, 0f);
				location += rotation * (Vector3.forward * -rootBoneLocalZOffset);
				this.elapsedTime += deltaTime;
				return this.elapsedTime < this.GetAnimLength() - 0.25f;
			}

			// Token: 0x06009340 RID: 37696 RVA: 0x00346144 File Offset: 0x00344344
			public Quaternion Track(Vector3 ownerPos, Vector3 targetPos, Quaternion rotation, float trackingSpeed, float deltaTime)
			{
				Vector3 forward = (targetPos - ownerPos).NormalizeXZ();
				this.initialRotation = Quaternion.RotateTowards(this.initialRotation, Quaternion.LookRotation(forward, Vector3.up), trackingSpeed * deltaTime);
				rotation *= Quaternion.Inverse(rotation) * this.initialRotation;
				return rotation;
			}

			// Token: 0x04008CC1 RID: 36033
			public AnimationClip animClip;

			// Token: 0x04008CC2 RID: 36034
			public global::RootMotionData rmData;

			// Token: 0x04008CC3 RID: 36035
			public float elapsedTime;

			// Token: 0x04008CC4 RID: 36036
			public Vector3 initialLocation;

			// Token: 0x04008CC5 RID: 36037
			public Quaternion initialRotation;

			// Token: 0x04008CC6 RID: 36038
			public Action ServerTickAction;

			// Token: 0x04008CC7 RID: 36039
			public RootMotionPlayer.Warp[] warps;

			// Token: 0x04008CC8 RID: 36040
			public bool constrainToNavmesh;

			// Token: 0x04008CC9 RID: 36041
			public Vector3 lastUnscaledOffset;

			// Token: 0x04008CCA RID: 36042
			public float lastUnscaledRotation;

			// Token: 0x04008CCB RID: 36043
			public bool isPlaying;
		}
	}
}
