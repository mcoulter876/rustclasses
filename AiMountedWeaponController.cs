using System;
using ConVar;
using Rust.Safety;
using UnityEngine;

// Token: 0x02000484 RID: 1156
public class AiMountedWeaponController : FacepunchBehaviour
{
	// Token: 0x0600394E RID: 14670 RVA: 0x00164F3C File Offset: 0x0016313C
	public void SetExtraTarget(global::BasePlayer target)
	{
		this._extraTarget = target;
	}

	// Token: 0x0600394F RID: 14671 RVA: 0x00164F48 File Offset: 0x00163148
	private void Start()
	{
		base.InvokeRepeating(new Action(this.UpdateLoop), 0f, 0.05f);
	}

	// Token: 0x06003950 RID: 14672 RVA: 0x00164F68 File Offset: 0x00163168
	private void UpdateLoop()
	{
		using (TimeWarning.New("AiMountedWeaponController.UpdateLoop", 0))
		{
			if (ConVar.AI.move)
			{
				if (!(this._mountedWeapon == null))
				{
					if (this._cachedSeat == null)
					{
						this._cachedSeat = this._mountedWeapon.GetSeat();
					}
					if (!(this._cachedSeat == null))
					{
						if (this._cachedSeat.GetMounted() is global::HumanNPC)
						{
							global::HumanNPC humanNPC = this._cachedSeat.GetMounted() as global::HumanNPC;
							if (!(humanNPC == null))
							{
								if (!humanNPC.InSafeZone())
								{
									this.UpdateTurret(humanNPC);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06003951 RID: 14673 RVA: 0x0016502C File Offset: 0x0016322C
	private void UpdateTurret(global::HumanNPC npc)
	{
		if (npc.Brain == null)
		{
			return;
		}
		if (npc.Brain.Navigator == null)
		{
			return;
		}
		global::BaseEntity baseEntity = npc.Brain.Navigator.FacingDirectionEntity;
		bool flag = false;
		if (baseEntity == null)
		{
			flag = true;
		}
		if (!(baseEntity is global::BasePlayer))
		{
			flag = true;
		}
		if (!(baseEntity as global::BasePlayer).IsValidAttackTarget())
		{
			flag = true;
		}
		if (flag)
		{
			if (!(this._extraTarget != null) || !this._extraTarget.IsValidAttackTarget())
			{
				return;
			}
			baseEntity = this._extraTarget;
			if (this._extraTarget == null)
			{
				return;
			}
		}
		if (baseEntity == null)
		{
			return;
		}
		Vector3 position = this._mountedWeapon.PitchPivot.position;
		Vector3 vector = baseEntity.transform.position + this._offset - position;
		if (Mathf.Abs(vector.magnitude) < 0.1f)
		{
			return;
		}
		if (Mathf.Abs(vector.sqrMagnitude) > this._maxAttackDistance * this._maxAttackDistance)
		{
			return;
		}
		if (!this._mountedWeapon.IsReloading)
		{
			Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(this._accuracy, vector.normalized, true);
			this._mountedWeapon.AimAt(this._mountedWeapon.PitchPivot.position, modifiedAimConeDirection, this._flipPitch);
		}
		if (UnityEngine.Time.time - this.lastBurstTime > global::AiMountedWeaponController.burst_length + global::AiMountedWeaponController.time_between_bursts && global::GamePhysics.LineOfSight(this._mountedWeapon.PitchPivot.position, baseEntity.transform.position, 1218519297, this._mountedWeapon))
		{
			this.lastBurstTime = UnityEngine.Time.time;
		}
		if (UnityEngine.Time.time < this.lastBurstTime + global::AiMountedWeaponController.burst_length && UnityEngine.Time.time - this.lastFireTime >= global::AiMountedWeaponController.fire_rate && Vector3.Dot(this._invertedForward ? (-this._mountedWeapon.PitchPivot.forward) : this._mountedWeapon.PitchPivot.forward, vector.normalized) >= 0.9f)
		{
			this.lastFireTime = UnityEngine.Time.time;
			this._mountedWeapon.Fire(true);
		}
		this._mountedWeapon.CheckAiReload();
	}

	// Token: 0x0400253D RID: 9533
	[SerializeField]
	private float _maxAttackDistance = 200f;

	// Token: 0x0400253E RID: 9534
	[SerializeField]
	private float _accuracy = 1f;

	// Token: 0x0400253F RID: 9535
	[SerializeField]
	private global::MountedWeapon _mountedWeapon;

	// Token: 0x04002540 RID: 9536
	[SerializeField]
	private bool _invertedForward;

	// Token: 0x04002541 RID: 9537
	[SerializeField]
	private bool _flipPitch;

	// Token: 0x04002542 RID: 9538
	[SerializeField]
	private Vector3 _offset;

	// Token: 0x04002543 RID: 9539
	[ServerVar]
	public static float time_between_bursts = 3f;

	// Token: 0x04002544 RID: 9540
	[ServerVar]
	public static float fire_rate = 0.125f;

	// Token: 0x04002545 RID: 9541
	[ServerVar]
	public static float burst_length = 3f;

	// Token: 0x04002546 RID: 9542
	private global::MountedWeaponSeat _cachedSeat;

	// Token: 0x04002547 RID: 9543
	private global::BasePlayer _extraTarget;

	// Token: 0x04002548 RID: 9544
	private float lastBurstTime = float.NegativeInfinity;

	// Token: 0x04002549 RID: 9545
	private float lastFireTime = float.NegativeInfinity;
}
