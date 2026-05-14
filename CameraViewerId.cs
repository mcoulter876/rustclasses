using System;

// Token: 0x02000342 RID: 834
public struct CameraViewerId : IEquatable<global::CameraViewerId>
{
	// Token: 0x060033E7 RID: 13287 RVA: 0x0014DEF4 File Offset: 0x0014C0F4
	public CameraViewerId(ulong steamId, long connectionId)
	{
		this.SteamId = steamId;
		this.ConnectionId = connectionId;
	}

	// Token: 0x060033E8 RID: 13288 RVA: 0x0014DF04 File Offset: 0x0014C104
	public bool Equals(global::CameraViewerId other)
	{
		return this.SteamId == other.SteamId && this.ConnectionId == other.ConnectionId;
	}

	// Token: 0x060033E9 RID: 13289 RVA: 0x0014DF24 File Offset: 0x0014C124
	public override bool Equals(object obj)
	{
		if (obj is global::CameraViewerId)
		{
			global::CameraViewerId other = (global::CameraViewerId)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x0014DF4C File Offset: 0x0014C14C
	public override int GetHashCode()
	{
		return this.SteamId.GetHashCode() * 397 ^ this.ConnectionId.GetHashCode();
	}

	// Token: 0x060033EB RID: 13291 RVA: 0x0014DF7C File Offset: 0x0014C17C
	public static bool operator ==(global::CameraViewerId left, global::CameraViewerId right)
	{
		return left.Equals(right);
	}

	// Token: 0x060033EC RID: 13292 RVA: 0x0014DF88 File Offset: 0x0014C188
	public static bool operator !=(global::CameraViewerId left, global::CameraViewerId right)
	{
		return !left.Equals(right);
	}

	// Token: 0x04001ED8 RID: 7896
	public readonly ulong SteamId;

	// Token: 0x04001ED9 RID: 7897
	public readonly long ConnectionId;
}
