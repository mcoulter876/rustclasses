using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020005F4 RID: 1524
public class SocketMod_TerrainCheck : global::SocketMod
{
	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x06003FDA RID: 16346 RVA: 0x0018224C File Offset: 0x0018044C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return global::SocketMod_TerrainCheck.lastError;
		}
	}

	// Token: 0x06003FDB RID: 16347 RVA: 0x00182254 File Offset: 0x00180454
	public static bool IsInTerrain(Vector3 vPoint, bool worldLayerInMonuments)
	{
		if (global::TerrainMeta.OutOfBounds(vPoint) && !global::DeepSeaManager.IsInsideDeepSea(vPoint))
		{
			Ray ray = new Ray(vPoint + Vector3.up * 3f, Vector3.down);
			return global::TerrainMeta.IsPointWithinTutorialBounds(vPoint) && Physics.Raycast(ray, 3f, 65536);
		}
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAllUnordered(new Ray(vPoint + Vector3.up * 3f, Vector3.down), 0f, list, 3f, 65536, QueryTriggerInteraction.UseGlobal, null);
		using (List<RaycastHit>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				RaycastHit raycastHit = enumerator.Current;
				if (worldLayerInMonuments)
				{
					Pool.FreeUnmanaged<RaycastHit>(ref list);
					return true;
				}
				if (raycastHit.collider.gameObject.HasCustomTag(global::GameObjectTag.BlockBarricadePlacement))
				{
					global::SocketMod_TerrainCheck.lastError = global::ConstructionErrors.CantPlaceOnMonument;
					Pool.FreeUnmanaged<RaycastHit>(ref list);
					return false;
				}
				if (raycastHit.collider.gameObject.HasCustomTag(global::GameObjectTag.AllowBarricadePlacement))
				{
					Pool.FreeUnmanaged<RaycastHit>(ref list);
					return true;
				}
				bool flag = raycastHit.collider.GetMonument(true) != null;
				bool flag2 = raycastHit.collider != null && raycastHit.collider.ToBaseEntity(false) is global::NPCDwelling;
				if (!flag && !flag2)
				{
					Pool.FreeUnmanaged<RaycastHit>(ref list);
					return true;
				}
				global::SocketMod_TerrainCheck.lastError = global::ConstructionErrors.CantPlaceOnMonument;
				Pool.FreeUnmanaged<RaycastHit>(ref list);
				return false;
			}
		}
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		if (!global::TerrainMeta.Collision || !global::TerrainMeta.Collision.GetIgnore(vPoint, 0.01f))
		{
			foreach (Terrain terrain in Terrain.activeTerrains)
			{
				if (terrain.SampleHeight(vPoint) + terrain.transform.position.y > vPoint.y)
				{
					return true;
				}
			}
		}
		if (global::DeepSeaManager.IsInsideDeepSea(vPoint))
		{
			Ray ray2 = new Ray(vPoint + Vector3.up * 3f, Vector3.down);
			RaycastHit raycastHit2;
			if (global::DeepSeaManager.IsInsideDeepSea(vPoint) && global::GamePhysics.Trace(ray2, 0f, out raycastHit2, 3f, 8388608, QueryTriggerInteraction.UseGlobal, null))
			{
				return raycastHit2.collider.ToBaseEntity(false) is global::DeepSeaIsland;
			}
		}
		return false;
	}

	// Token: 0x06003FDC RID: 16348 RVA: 0x001824C8 File Offset: 0x001806C8
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 vPoint = place.position + place.rotation * this.worldPosition;
		global::SocketMod_TerrainCheck.lastError = null;
		if (global::SocketMod_TerrainCheck.IsInTerrain(vPoint, !this.preventWorldLayerInMonuments) == this.wantsInTerrain)
		{
			return true;
		}
		if (global::SocketMod_TerrainCheck.lastError == null)
		{
			global::SocketMod_TerrainCheck.lastError = global::ConstructionErrors.NotInTerrain;
		}
		return false;
	}

	// Token: 0x04002C41 RID: 11329
	public bool wantsInTerrain = true;

	// Token: 0x04002C42 RID: 11330
	public bool preventWorldLayerInMonuments;

	// Token: 0x04002C43 RID: 11331
	private static Translate.Phrase lastError = new Translate.Phrase("", "");
}
