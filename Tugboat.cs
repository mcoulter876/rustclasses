using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using ProtoBuf;
using Rust.UI;
using Sonar;
using UnityEngine;

// Token: 0x020002F5 RID: 757
public class Tugboat : global::MotorRowboat, global::IPlannerReparentChildrenToMe, global::ILargeVehicleForProjectiles
{
	// Token: 0x060030CF RID: 12495 RVA: 0x00138180 File Offset: 0x00136380
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Tugboat.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x060030D0 RID: 12496 RVA: 0x001381C0 File Offset: 0x001363C0
	public bool LightsAreOn
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x001381D0 File Offset: 0x001363D0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x001381DC File Offset: 0x001363DC
	public override float AntiHackVelocity()
	{
		return 15f;
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x060030D3 RID: 12499 RVA: 0x001381E4 File Offset: 0x001363E4
	protected override bool AllowKinematicDrift
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x001381E8 File Offset: 0x001363E8
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Tugboat.VehicleFixedUpdate", 0))
		{
			int fuelAmount = this.fuelSystem.GetFuelAmount();
			base.VehicleFixedUpdate();
			int fuelAmount2 = this.fuelSystem.GetFuelAmount();
			if (fuelAmount2 != fuelAmount)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("SetFuelAmount"), fuelAmount2);
			}
			if (this.LightsAreOn && !base.IsOn())
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
			}
		}
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x00138270 File Offset: 0x00136470
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.simpleUint = Pool.Get<SimpleUInt>();
		info.msg.simpleUint.value = (uint)this.fuelSystem.GetFuelAmount();
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x001382A4 File Offset: 0x001364A4
	public override void BoatDecay()
	{
		if (base.IsDying)
		{
			return;
		}
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsedFuel, global::Tugboat.tugdecayminutes, global::Tugboat.tugdecayminutes, global::Tugboat.tugdecaystartdelayminutes, this.preventDecayIndoors);
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x001382DC File Offset: 0x001364DC
	public override int StartingFuelUnits()
	{
		return 0;
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x001382E0 File Offset: 0x001364E0
	public override void LightToggle(global::BasePlayer player)
	{
		if (!base.IsDriver(player))
		{
			return;
		}
		if (!base.IsOn())
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !this.LightsAreOn, false, true);
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x0013831C File Offset: 0x0013651C
	protected override void EnterCorpseState()
	{
		base.Invoke(new Action(base.ActualDeath), global::Tugboat.tugcorpseseconds);
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x00138338 File Offset: 0x00136538
	public override bool AnyPlayersOnBoat()
	{
		if (base.AnyPlayersOnBoat())
		{
			return true;
		}
		List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
		this.GetPlayersOnBoat(list);
		bool flag = list.Count > 0;
		Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		return flag || base.AnyPlayersOnBoat();
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x00138378 File Offset: 0x00136578
	public override void GetPlayersOnBoat(List<global::BasePlayer> players)
	{
		if (players == null)
		{
			return;
		}
		players.Clear();
		base.GetPlayersOnBoat(players);
		if (this.parentTrigger != null && this.parentTrigger.HasAnyEntityContents)
		{
			foreach (global::BaseEntity baseEntity in this.parentTrigger.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity.ToPlayer();
				if (basePlayer != null)
				{
					players.Add(basePlayer);
				}
			}
		}
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x0013840C File Offset: 0x0013660C
	public override bool BuoyancySleep(bool inWater)
	{
		base.SetToKinematic();
		return true;
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x00138418 File Offset: 0x00136618
	public override bool BuoyancyWake()
	{
		base.SetToNonKinematic();
		return true;
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x00138424 File Offset: 0x00136624
	public override void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		base.DriverInput(inputState, player);
		bool flag = inputState.IsDown(global::BUTTON.FIRE_PRIMARY);
		if (flag != base.HasFlag(global::BaseEntity.Flags.Reserved18))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved18, flag, false, true);
		}
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x00138464 File Offset: 0x00136664
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x00138468 File Offset: 0x00136668
	public override bool ForceDeployableSetParent()
	{
		return true;
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x0013846C File Offset: 0x0013666C
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		if (base.IsOn())
		{
			return false;
		}
		if (!base.IsStationary() || (pusher.WaterFactor() > 0.6f && !base.IsFlipped()))
		{
			return false;
		}
		if (!base.IsFlipped() && pusher.IsStandingOnEntity(this, 1218652417))
		{
			return false;
		}
		if (pusher.IsBuildingBlockedByVehicle())
		{
			return false;
		}
		Vector3 vector = base.transform.TransformPoint(-Vector3.up);
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(vector, true, false, this);
		return vector.y - waterInfo.surfaceLevel <= 2f && !base.IsDying && (!pusher.isMounted && pusher.IsOnGround()) && base.healthFraction > 0f;
	}

	// Token: 0x04001C47 RID: 7239
	private const global::BaseEntity.Flags Flag_Horn = global::BaseEntity.Flags.Reserved18;

	// Token: 0x04001C48 RID: 7240
	[Header("Tugboat")]
	[SerializeField]
	private Canvas monitorCanvas;

	// Token: 0x04001C49 RID: 7241
	[SerializeField]
	private RustText fuelText;

	// Token: 0x04001C4A RID: 7242
	[SerializeField]
	private RustText speedText;

	// Token: 0x04001C4B RID: 7243
	[SerializeField]
	private global::ParticleSystemContainer exhaustEffect;

	// Token: 0x04001C4C RID: 7244
	[SerializeField]
	private global::SoundDefinition lightsToggleSound;

	// Token: 0x04001C4D RID: 7245
	[SerializeField]
	private Transform steeringWheelLeftHandTarget;

	// Token: 0x04001C4E RID: 7246
	[SerializeField]
	private Transform steeringWheelRightHandTarget;

	// Token: 0x04001C4F RID: 7247
	[SerializeField]
	private Sonar.SonarSystem sonar;

	// Token: 0x04001C50 RID: 7248
	[SerializeField]
	private global::TugboatSounds tugboatSounds;

	// Token: 0x04001C51 RID: 7249
	[SerializeField]
	private CanvasGroup canvasGroup;

	// Token: 0x04001C52 RID: 7250
	[SerializeField]
	private global::EmissionToggle emissionToggle;

	// Token: 0x04001C53 RID: 7251
	[SerializeField]
	private AnimationCurve emissionCurve;

	// Token: 0x04001C54 RID: 7252
	[SerializeField]
	private global::ParticleSystemContainer fxLightDamage;

	// Token: 0x04001C55 RID: 7253
	[SerializeField]
	private global::ParticleSystemContainer fxMediumDamage;

	// Token: 0x04001C56 RID: 7254
	[SerializeField]
	private global::ParticleSystemContainer fxHeavyDamage;

	// Token: 0x04001C57 RID: 7255
	[SerializeField]
	private GameObject heavyDamageLights;

	// Token: 0x04001C58 RID: 7256
	[SerializeField]
	private global::TriggerParent parentTrigger;

	// Token: 0x04001C59 RID: 7257
	[Help("how long until boat corpses despawn (excluding tugboat)")]
	[ServerVar]
	public static float tugcorpseseconds = 7200f;

	// Token: 0x04001C5A RID: 7258
	[ServerVar(Help = "How long before a tugboat loses all its health while outside")]
	public static float tugdecayminutes = 2160f;

	// Token: 0x04001C5B RID: 7259
	[ServerVar(Help = "How long until decay begins after the tugboat was last used")]
	public static float tugdecaystartdelayminutes = 1440f;
}
