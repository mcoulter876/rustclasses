using System;
using UnityEngine;

// Token: 0x020005F3 RID: 1523
public class SocketMod_TerrainBoundsCheck : global::SocketMod
{
	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x06003FD5 RID: 16341 RVA: 0x001821D8 File Offset: 0x001803D8
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::SocketMod_TerrainBoundsCheck.lastError;
		}
	}

	// Token: 0x06003FD6 RID: 16342 RVA: 0x001821E0 File Offset: 0x001803E0
	public static bool IsInTerrainBounds(Vector3 vPoint)
	{
		return !global::TerrainMeta.OutOfBounds(vPoint);
	}

	// Token: 0x06003FD7 RID: 16343 RVA: 0x001821EC File Offset: 0x001803EC
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 vPoint = place.position + place.rotation * this.worldPosition;
		global::SocketMod_TerrainBoundsCheck.lastError = null;
		if (global::SocketMod_TerrainBoundsCheck.IsInTerrainBounds(vPoint))
		{
			return true;
		}
		if (global::SocketMod_TerrainBoundsCheck.lastError == null)
		{
			global::SocketMod_TerrainBoundsCheck.lastError = global::ConstructionErrors.NotInTerrain;
		}
		return false;
	}

	// Token: 0x04002C40 RID: 11328
	private static Translate.Phrase lastError = new Translate.Phrase("", "");
}
