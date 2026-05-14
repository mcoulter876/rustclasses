using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer
{
	// Token: 0x020013F7 RID: 5111
	public static class AppPlayerExtensions
	{
		// Token: 0x0600752A RID: 29994 RVA: 0x00293E28 File Offset: 0x00292028
		public static AppTeamInfo GetAppTeamInfo(this global::BasePlayer player, ulong steamId)
		{
			AppTeamInfo appTeamInfo = Pool.Get<AppTeamInfo>();
			appTeamInfo.members = Pool.Get<List<AppTeamInfo.Member>>();
			AppTeamInfo.Member member = Pool.Get<AppTeamInfo.Member>();
			if (player != null)
			{
				Vector2 vector = Util.WorldToMap(player.transform.position);
				member.steamId = player.userID;
				member.name = (player.displayName ?? "");
				member.x = vector.x;
				member.y = vector.y;
				member.isOnline = player.IsConnected;
				AppTeamInfo.Member member2 = member;
				PlayerLifeStory lifeStory = player.lifeStory;
				member2.spawnTime = ((lifeStory != null) ? lifeStory.timeBorn : 0U);
				member.isAlive = player.IsAlive();
				AppTeamInfo.Member member3 = member;
				PlayerLifeStory previousLifeStory = player.previousLifeStory;
				member3.deathTime = ((previousLifeStory != null) ? previousLifeStory.timeDied : 0U);
			}
			else
			{
				member.steamId = steamId;
				member.name = (SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(steamId) ?? "");
				member.x = 0f;
				member.y = 0f;
				member.isOnline = false;
				member.spawnTime = 0U;
				member.isAlive = false;
				member.deathTime = 0U;
			}
			appTeamInfo.members.Add(member);
			appTeamInfo.leaderSteamId = 0UL;
			appTeamInfo.mapNotes = AppPlayerExtensions.GetMapNotes(member.steamId, true);
			appTeamInfo.leaderMapNotes = Pool.Get<List<AppTeamInfo.Note>>();
			return appTeamInfo;
		}

		// Token: 0x0600752B RID: 29995 RVA: 0x00293F7C File Offset: 0x0029217C
		public static AppTeamInfo GetAppTeamInfo(this global::RelationshipManager.PlayerTeam team, ulong requesterSteamId)
		{
			AppTeamInfo appTeamInfo = Pool.Get<AppTeamInfo>();
			appTeamInfo.members = Pool.Get<List<AppTeamInfo.Member>>();
			for (int i = 0; i < team.members.Count; i++)
			{
				ulong num = team.members[i];
				global::BasePlayer basePlayer = global::RelationshipManager.FindByID(num);
				if (!basePlayer)
				{
					basePlayer = null;
				}
				Vector2 vector = Util.WorldToMap((basePlayer != null) ? basePlayer.transform.position : Vector3.zero);
				AppTeamInfo.Member member = Pool.Get<AppTeamInfo.Member>();
				member.steamId = num;
				AppTeamInfo.Member member2 = member;
				string name;
				if ((name = ((basePlayer != null) ? basePlayer.displayName : null)) == null)
				{
					name = (SingletonComponent<global::ServerMgr>.Instance.persistance.GetPlayerName(num) ?? "");
				}
				member2.name = name;
				member.x = vector.x;
				member.y = vector.y;
				member.isOnline = (basePlayer != null && basePlayer.IsConnected);
				AppTeamInfo.Member member3 = member;
				uint? num2;
				if (basePlayer == null)
				{
					num2 = null;
				}
				else
				{
					PlayerLifeStory lifeStory = basePlayer.lifeStory;
					num2 = ((lifeStory != null) ? new uint?(lifeStory.timeBorn) : null);
				}
				uint? num3 = num2;
				member3.spawnTime = num3.GetValueOrDefault();
				member.isAlive = (basePlayer != null && basePlayer.IsAlive());
				AppTeamInfo.Member member4 = member;
				uint? num4;
				if (basePlayer == null)
				{
					num4 = null;
				}
				else
				{
					PlayerLifeStory previousLifeStory = basePlayer.previousLifeStory;
					num4 = ((previousLifeStory != null) ? new uint?(previousLifeStory.timeDied) : null);
				}
				num3 = num4;
				member4.deathTime = num3.GetValueOrDefault();
				appTeamInfo.members.Add(member);
			}
			appTeamInfo.leaderSteamId = team.teamLeader;
			appTeamInfo.mapNotes = AppPlayerExtensions.GetMapNotes(requesterSteamId, true);
			if (requesterSteamId != team.teamLeader)
			{
				appTeamInfo.leaderMapNotes = AppPlayerExtensions.GetMapNotes(team.teamLeader, false);
			}
			else
			{
				appTeamInfo.leaderMapNotes = Pool.Get<List<AppTeamInfo.Note>>();
			}
			return appTeamInfo;
		}

		// Token: 0x0600752C RID: 29996 RVA: 0x00294140 File Offset: 0x00292340
		private static List<AppTeamInfo.Note> GetMapNotes(ulong playerId, bool personalNotes)
		{
			List<AppTeamInfo.Note> result = Pool.Get<List<AppTeamInfo.Note>>();
			PlayerState playerState = SingletonComponent<global::ServerMgr>.Instance.playerStateManager.Get(playerId);
			if (playerState != null)
			{
				if (personalNotes && playerState.deathMarker != null)
				{
					AppPlayerExtensions.AddMapNote(result, playerState.deathMarker, global::BasePlayer.MapNoteType.Death);
				}
				if (playerState.pointsOfInterest != null)
				{
					foreach (MapNote note in playerState.pointsOfInterest)
					{
						AppPlayerExtensions.AddMapNote(result, note, global::BasePlayer.MapNoteType.PointOfInterest);
					}
				}
			}
			return result;
		}

		// Token: 0x0600752D RID: 29997 RVA: 0x002941D0 File Offset: 0x002923D0
		private static void AddMapNote(List<AppTeamInfo.Note> result, MapNote note, global::BasePlayer.MapNoteType type)
		{
			Vector2 vector = Util.WorldToMap(note.worldPosition);
			AppTeamInfo.Note note2 = Pool.Get<AppTeamInfo.Note>();
			note2.type = (int)type;
			note2.x = vector.x;
			note2.y = vector.y;
			note2.icon = note.icon;
			note2.colourIndex = note.colourIndex;
			note2.label = note.label;
			result.Add(note2);
		}
	}
}
