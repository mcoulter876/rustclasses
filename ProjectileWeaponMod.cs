using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200027B RID: 635
public class ProjectileWeaponMod : global::BaseEntity
{
	// Token: 0x0600299E RID: 10654 RVA: 0x00107544 File Offset: 0x00105744
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ProjectileWeaponMod.OnRpcMessage", 0))
		{
			if (rpc == 3713130066U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetZoomLevel ");
				}
				using (TimeWarning.New("SetZoomLevel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3713130066U, "SetZoomLevel", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							int zoomLevel = msg.read.Int32();
							this.SetZoomLevel(zoomLevel);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetZoomLevel", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x00107694 File Offset: 0x00105894
	public override void ServerInit()
	{
		base.SetFlag(global::BaseEntity.Flags.Disabled, true, false, true);
		base.ServerInit();
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x001076A8 File Offset: 0x001058A8
	public override void PostServerLoad()
	{
		base.limitNetworking = base.HasFlag(global::BaseEntity.Flags.Disabled);
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x001076B8 File Offset: 0x001058B8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.projectileWeaponMod = Facepunch.Pool.Get<GunWeaponMod>();
		info.msg.projectileWeaponMod.zoomLevel = this.serverZoomLevel;
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x001076E8 File Offset: 0x001058E8
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void SetZoomLevel(int zoomLevel)
	{
		this.serverZoomLevel = zoomLevel;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x001076F8 File Offset: 0x001058F8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.projectileWeaponMod != null)
		{
			this.serverZoomLevel = info.msg.projectileWeaponMod.zoomLevel;
		}
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x00107724 File Offset: 0x00105924
	public static float Mult(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (parentEnt.children == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Mult(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, def, bypassModToggles);
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x00107748 File Offset: 0x00105948
	public static float Mult(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (mods == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Multiply(global::ProjectileWeaponMod.GetMods(mods, selector_modifier, selector_value, bypassModToggles));
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x00107760 File Offset: 0x00105960
	private static float Multiply(IEnumerable<float> scalars)
	{
		float num = 1f;
		foreach (float num2 in scalars)
		{
			num *= num2;
		}
		return num;
	}

	// Token: 0x060029A7 RID: 10663 RVA: 0x001077AC File Offset: 0x001059AC
	public static float Sum(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (parentEnt.children == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Sum(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, def, false);
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x001077CC File Offset: 0x001059CC
	public static float Sum(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (mods == null)
		{
			return def;
		}
		IEnumerable<float> mods2 = global::ProjectileWeaponMod.GetMods(mods, selector_modifier, selector_value, bypassModToggles);
		if (mods2.Count<float>() != 0)
		{
			return mods2.Sum();
		}
		return def;
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x001077FC File Offset: 0x001059FC
	public static float Average(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (parentEnt.children == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Average(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, def, false);
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x0010781C File Offset: 0x00105A1C
	public static float Average(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (mods == null)
		{
			return def;
		}
		IEnumerable<float> mods2 = global::ProjectileWeaponMod.GetMods(mods, selector_modifier, selector_value, bypassModToggles);
		if (mods2.Count<float>() != 0)
		{
			return mods2.Average();
		}
		return def;
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x0010784C File Offset: 0x00105A4C
	public static float Max(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (parentEnt.children == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Max(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, def, false);
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x0010786C File Offset: 0x00105A6C
	public static float Max(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (mods == null)
		{
			return def;
		}
		IEnumerable<float> mods2 = global::ProjectileWeaponMod.GetMods(mods, selector_modifier, selector_value, bypassModToggles);
		if (mods2.Count<float>() != 0)
		{
			return mods2.Max();
		}
		return def;
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x0010789C File Offset: 0x00105A9C
	public static float Min(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (parentEnt.children == null)
		{
			return def;
		}
		return global::ProjectileWeaponMod.Min(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, def, false);
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x001078BC File Offset: 0x00105ABC
	public static float Min(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, float def, bool bypassModToggles = false)
	{
		if (mods == null)
		{
			return def;
		}
		IEnumerable<float> mods2 = global::ProjectileWeaponMod.GetMods(mods, selector_modifier, selector_value, bypassModToggles);
		if (mods2.Count<float>() != 0)
		{
			return mods2.Min();
		}
		return def;
	}

	// Token: 0x060029AF RID: 10671 RVA: 0x001078EC File Offset: 0x00105AEC
	public static IEnumerable<float> GetMods(global::BaseEntity parentEnt, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value)
	{
		return global::ProjectileWeaponMod.GetMods(parentEnt.children.Cast<global::ProjectileWeaponMod>(), selector_modifier, selector_value, false);
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x00107904 File Offset: 0x00105B04
	public static IEnumerable<float> GetMods(IEnumerable<global::ProjectileWeaponMod> mods, Func<global::ProjectileWeaponMod, global::ProjectileWeaponMod.Modifier> selector_modifier, Func<global::ProjectileWeaponMod.Modifier, float> selector_value, bool bypassModToggles = false)
	{
		return (from x in (from x in mods
		where x != null && ((!x.needsOnForEffects | bypassModToggles) || x.HasFlag(global::BaseEntity.Flags.On))
		select x).Select(selector_modifier)
		where x.enabled
		select x).Select(selector_value);
	}

	// Token: 0x060029B1 RID: 10673 RVA: 0x00107960 File Offset: 0x00105B60
	public static bool HasBrokenWeaponMod(global::BaseEntity parentEnt)
	{
		if (parentEnt.children == null)
		{
			return false;
		}
		using (List<global::BaseEntity>.Enumerator enumerator = parentEnt.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				global::ProjectileWeaponMod projectileWeaponMod;
				if (enumerator.Current.Is(out projectileWeaponMod) && projectileWeaponMod.IsBroken())
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x040016AC RID: 5804
	public float ConditionLossMultiplier = 1f;

	// Token: 0x040016AD RID: 5805
	[Header("AttackEffectAdditive")]
	public global::GameObjectRef additiveEffect;

	// Token: 0x040016AE RID: 5806
	[Header("Silencer")]
	public global::GameObjectRef defaultSilencerEffect;

	// Token: 0x040016AF RID: 5807
	public bool isSilencer;

	// Token: 0x040016B0 RID: 5808
	public global::ProjectileWeaponMod.SilencerType silencerType;

	// Token: 0x040016B1 RID: 5809
	private static TimeSince lastADSTime;

	// Token: 0x040016B2 RID: 5810
	private static TimeSince lastToastTime;

	// Token: 0x040016B3 RID: 5811
	public static Translate.Phrase ToggleZoomToastPhrase = new Translate.Phrase("toast.toggle_zoom", "Press [PageUp] and [PageDown] to toggle scope zoom level");

	// Token: 0x040016B4 RID: 5812
	[Header("Weapon Basics")]
	public global::ProjectileWeaponMod.Modifier repeatDelay;

	// Token: 0x040016B5 RID: 5813
	public global::ProjectileWeaponMod.Modifier projectileVelocity;

	// Token: 0x040016B6 RID: 5814
	public global::ProjectileWeaponMod.Modifier projectileDamage;

	// Token: 0x040016B7 RID: 5815
	public global::ProjectileWeaponMod.Modifier projectileDistance;

	// Token: 0x040016B8 RID: 5816
	[Header("Recoil")]
	public global::ProjectileWeaponMod.Modifier aimsway;

	// Token: 0x040016B9 RID: 5817
	public global::ProjectileWeaponMod.Modifier aimswaySpeed;

	// Token: 0x040016BA RID: 5818
	public global::ProjectileWeaponMod.Modifier recoil;

	// Token: 0x040016BB RID: 5819
	[Header("Aim Cone")]
	public global::ProjectileWeaponMod.Modifier sightAimCone;

	// Token: 0x040016BC RID: 5820
	public global::ProjectileWeaponMod.Modifier hipAimCone;

	// Token: 0x040016BD RID: 5821
	[Header("Light Effects")]
	public bool isLight;

	// Token: 0x040016BE RID: 5822
	[Header("MuzzleBrake")]
	public bool isMuzzleBrake;

	// Token: 0x040016BF RID: 5823
	[Header("MuzzleBoost")]
	public bool isMuzzleBoost;

	// Token: 0x040016C0 RID: 5824
	[Header("Scope")]
	public bool isScope;

	// Token: 0x040016C1 RID: 5825
	public float zoomAmountDisplayOnly;

	// Token: 0x040016C2 RID: 5826
	[Header("Magazine")]
	public global::ProjectileWeaponMod.Modifier magazineCapacity;

	// Token: 0x040016C3 RID: 5827
	[Header("Toggling")]
	public bool needsOnForEffects;

	// Token: 0x040016C4 RID: 5828
	[Header("Burst")]
	public int burstCount = -1;

	// Token: 0x040016C5 RID: 5829
	public float timeBetweenBursts;

	// Token: 0x040016C6 RID: 5830
	[Header("Zoom")]
	public float[] zoomLevels;

	// Token: 0x040016C7 RID: 5831
	public global::GameObjectRef fovChangeEffect;

	// Token: 0x040016C8 RID: 5832
	[Header("Targeting")]
	public bool allowPings;

	// Token: 0x040016C9 RID: 5833
	private int serverZoomLevel;

	// Token: 0x040016CA RID: 5834
	private bool hasZoomBeenInit;

	// Token: 0x0200027C RID: 636
	public enum SilencerType
	{
		// Token: 0x040016CC RID: 5836
		Military,
		// Token: 0x040016CD RID: 5837
		OilFilter,
		// Token: 0x040016CE RID: 5838
		SodaCan
	}

	// Token: 0x0200027D RID: 637
	[Serializable]
	public struct Modifier
	{
		// Token: 0x040016CF RID: 5839
		public bool enabled;

		// Token: 0x040016D0 RID: 5840
		[Tooltip("1 means no change. 0.5 is half.")]
		public float scalar;

		// Token: 0x040016D1 RID: 5841
		[Tooltip("Added after the scalar is applied.")]
		public float offset;
	}
}
