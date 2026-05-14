using System;
using UnityEngine;

// Token: 0x02000A43 RID: 2627
public class TravellingVendorEvent : global::TriggeredEvent
{
	// Token: 0x0600534E RID: 21326 RVA: 0x001DCB00 File Offset: 0x001DAD00
	public override void RunEvent()
	{
		if (global::TravellingVendorEvent.currentVendor != null)
		{
			return;
		}
		if (global::TerrainMeta.Path == null || global::TerrainMeta.Path.Roads.Count == 0)
		{
			return;
		}
		if (!global::TravellingVendor.should_spawn)
		{
			return;
		}
		if (global::RoadBradleys.StaticBradleyCount > 0)
		{
			return;
		}
		if (global::TerrainMeta.Path.MainRoads.Count == 0)
		{
			return;
		}
		global::TravellingVendor exists = global::TravellingVendor.SpawnTravellingVendorForEvent();
		if (exists)
		{
			Debug.Log("[event] assets/prefabs/npc/travelling vendor/travellingvendor.prefab");
			global::TravellingVendorEvent.currentVendor = exists;
			using (ListHashSet<global::BasePlayer>.Enumerator enumerator = global::BasePlayer.activePlayerList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::BasePlayer basePlayer = enumerator.Current;
					if (basePlayer && basePlayer.IsConnected && !basePlayer.IsInTutorial)
					{
						basePlayer.ShowToast(global::GameTip.Styles.Server_Event, this.spawnPhrase, false, Array.Empty<string>());
					}
				}
				return;
			}
		}
		Debug.Log("Failed to spawn travelling vendor.");
	}

	// Token: 0x0600534F RID: 21327 RVA: 0x001DCBF0 File Offset: 0x001DADF0
	private bool HoursCheck()
	{
		return global::WipeTimer.serverinstance.GetTimeSpanUntilWipe().TotalHours > (double)global::TravellingVendorEvent.dontSpawnHoursBeforeWipe;
	}

	// Token: 0x04004127 RID: 16679
	public Translate.Phrase spawnPhrase;

	// Token: 0x04004128 RID: 16680
	public static global::TravellingVendor currentVendor = null;

	// Token: 0x04004129 RID: 16681
	public static float dontSpawnHoursBeforeWipe = 24f;
}
