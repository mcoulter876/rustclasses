using System;
using UnityEngine;

// Token: 0x0200054E RID: 1358
public sealed class PlayerTarget : global::IAITarget
{
	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06003E14 RID: 15892 RVA: 0x0017A088 File Offset: 0x00178288
	public global::BasePlayer Player
	{
		get
		{
			return this._player;
		}
	}

	// Token: 0x06003E15 RID: 15893 RVA: 0x0017A090 File Offset: 0x00178290
	public PlayerTarget(global::BasePlayer player, float acquiredAt, Transform boat)
	{
		this._player = player;
		this._acquiredAt = acquiredAt;
		this._boat = boat;
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06003E16 RID: 15894 RVA: 0x0017A0B0 File Offset: 0x001782B0
	public Vector3? Position
	{
		get
		{
			if (this._player == null)
			{
				return null;
			}
			Vector3 vector;
			if (this._player.HasParent())
			{
				vector = this._player.GetParentEntity().transform.position;
			}
			else
			{
				vector = this._player.transform.position;
			}
			Vector3 normalized = (this._boat.position - vector).normalized;
			if (this.StayClose)
			{
				vector += normalized * 15f;
			}
			else
			{
				vector += normalized * 55f;
			}
			return new Vector3?(vector);
		}
	}

	// Token: 0x06003E17 RID: 15895 RVA: 0x0017A15C File Offset: 0x0017835C
	public bool IsValid(global::BoatAI self)
	{
		if (this.Position == null)
		{
			return false;
		}
		global::BasePlayer player = this._player;
		if (!self.IsPlayerTargetValid(player))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log("Leaving seek state - not a valid target anymore.");
			}
			return false;
		}
		if (!self.IsPlayerInRange(player, self.SearchRange * 1.5f))
		{
			if (global::BoatAI.PRINT_DEBUGS)
			{
				Debug.Log("Leaving seek state - not in range anymore.");
			}
			return false;
		}
		return Mathf.Abs(player.transform.position.y - self.transform.position.y) <= 30f && Vector3Ex.Distance2D(player.transform.position, self.transform.position) < self.SearchRange;
	}

	// Token: 0x06003E18 RID: 15896 RVA: 0x0017A21C File Offset: 0x0017841C
	public bool IsReached(global::BoatAI self)
	{
		return false;
	}

	// Token: 0x040028DA RID: 10458
	public bool StayClose;

	// Token: 0x040028DB RID: 10459
	private readonly global::BasePlayer _player;

	// Token: 0x040028DC RID: 10460
	private readonly float _acquiredAt;

	// Token: 0x040028DD RID: 10461
	private readonly Transform _boat;

	// Token: 0x040028DE RID: 10462
	private const float CLOSE_DIST = 15f;

	// Token: 0x040028DF RID: 10463
	private const float FAR_DIST = 55f;
}
