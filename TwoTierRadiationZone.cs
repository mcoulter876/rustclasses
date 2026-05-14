using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000BA5 RID: 2981
public abstract class TwoTierRadiationZone : MonoBehaviour
{
	// Token: 0x06005914 RID: 22804 RVA: 0x001F8260 File Offset: 0x001F6460
	public virtual void Apply(float inner, float outer)
	{
	}

	// Token: 0x06005915 RID: 22805 RVA: 0x001F8264 File Offset: 0x001F6464
	public virtual void Apply(Bounds inner, Bounds outer)
	{
	}

	// Token: 0x06005916 RID: 22806 RVA: 0x001F8268 File Offset: 0x001F6468
	public void SetRadiationLevel(float inner, float outer)
	{
		this.InnerRadiation.RadiationAmountOverride = inner;
		this.OuterRadiation.RadiationAmountOverride = outer;
	}

	// Token: 0x06005917 RID: 22807 RVA: 0x001F8284 File Offset: 0x001F6484
	public void SetBypassArmor(bool state)
	{
		this.InnerRadiation.BypassArmor = state;
		this.OuterRadiation.BypassArmor = state;
	}

	// Token: 0x06005918 RID: 22808 RVA: 0x001F82A0 File Offset: 0x001F64A0
	public void SetIgnoreAboveGroundPlayers(bool state)
	{
		this.InnerRadiation.IgnoreAboveGroundPlayers = state;
		this.OuterRadiation.IgnoreAboveGroundPlayers = state;
	}

	// Token: 0x06005919 RID: 22809 RVA: 0x001F82BC File Offset: 0x001F64BC
	public bool HasPlayersInRange()
	{
		return global::TwoTierRadiationZone.<HasPlayersInRange>g__CheckRadZone|7_0(this.InnerRadiation) || global::TwoTierRadiationZone.<HasPlayersInRange>g__CheckRadZone|7_0(this.OuterRadiation);
	}

	// Token: 0x0600591B RID: 22811 RVA: 0x001F82E0 File Offset: 0x001F64E0
	[CompilerGenerated]
	internal static bool <HasPlayersInRange>g__CheckRadZone|7_0(global::TriggerRadiation r)
	{
		if (r != null && r.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in r.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && !basePlayer.IsNpc)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x040046AE RID: 18094
	public global::TriggerRadiation InnerRadiation;

	// Token: 0x040046AF RID: 18095
	public global::TriggerRadiation OuterRadiation;
}
