using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140F RID: 5135
	public class MapMarkers : BasePlayerHandler<AppEmpty>
	{
		// Token: 0x06007596 RID: 30102 RVA: 0x00296014 File Offset: 0x00294214
		public override void Execute()
		{
			AppMapMarkers appMapMarkers = Pool.Get<AppMapMarkers>();
			appMapMarkers.markers = Pool.Get<List<AppMarker>>();
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(base.UserId);
			if (playerTeam != null)
			{
				using (List<ulong>.Enumerator enumerator = playerTeam.members.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ulong userID = enumerator.Current;
						global::BasePlayer basePlayer = global::RelationshipManager.FindByID(userID);
						if (!(basePlayer == null))
						{
							appMapMarkers.markers.Add(MapMarkers.GetPlayerMarker(basePlayer));
						}
					}
					goto IL_9A;
				}
			}
			if (base.Player != null)
			{
				appMapMarkers.markers.Add(MapMarkers.GetPlayerMarker(base.Player));
			}
			IL_9A:
			foreach (global::MapMarker mapMarker in global::MapMarker.serverMapMarkers)
			{
				if (mapMarker.appType != AppMarkerType.Undefined)
				{
					appMapMarkers.markers.Add(mapMarker.GetAppMarkerData());
				}
			}
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.mapMarkers = appMapMarkers;
			base.Send(appResponse);
		}

		// Token: 0x06007597 RID: 30103 RVA: 0x00296138 File Offset: 0x00294338
		private static AppMarker GetPlayerMarker(global::BasePlayer player)
		{
			AppMarker appMarker = Pool.Get<AppMarker>();
			Vector2 vector = Util.WorldToMap(player.transform.position);
			appMarker.id = player.net.ID;
			appMarker.type = AppMarkerType.Player;
			appMarker.x = vector.x;
			appMarker.y = vector.y;
			appMarker.steamId = player.userID;
			return appMarker;
		}
	}
}
