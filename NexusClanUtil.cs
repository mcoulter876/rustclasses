using System;
using System.Collections.Generic;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using UnityEngine;

// Token: 0x02000F5D RID: 3933
public static class NexusClanUtil
{
	// Token: 0x06006772 RID: 26482 RVA: 0x002570F4 File Offset: 0x002552F4
	public static string GetPlayerId(ulong steamId)
	{
		return global::NexusClanUtil.SteamIdToPlayerId.Get(steamId);
	}

	// Token: 0x06006773 RID: 26483 RVA: 0x00257104 File Offset: 0x00255304
	public static string GetPlayerId(ulong? steamId)
	{
		if (steamId == null)
		{
			return null;
		}
		return global::NexusClanUtil.SteamIdToPlayerId.Get(steamId.Value);
	}

	// Token: 0x06006774 RID: 26484 RVA: 0x00257124 File Offset: 0x00255324
	public static ulong GetSteamId(string playerId)
	{
		return ulong.Parse(playerId);
	}

	// Token: 0x06006775 RID: 26485 RVA: 0x0025712C File Offset: 0x0025532C
	public static ulong? TryGetSteamId(string playerId)
	{
		ulong value;
		if (!ulong.TryParse(playerId, out value))
		{
			return null;
		}
		return new ulong?(value);
	}

	// Token: 0x06006776 RID: 26486 RVA: 0x00257154 File Offset: 0x00255354
	public static void GetMotd(this NexusClan clan, out string motd, out long motdTimestamp, out ulong motdAuthor)
	{
		Variable variable;
		Variable variable2;
		if (!clan.TryGetVariable("motd", out variable) || !clan.TryGetVariable("motd_author", out variable2) || variable.Type != VariableType.String || variable2.Type != VariableType.String)
		{
			motd = null;
			motdTimestamp = 0L;
			motdAuthor = 0UL;
			return;
		}
		motd = variable.GetAsString();
		motdTimestamp = variable.LastUpdated * 1000L;
		motdAuthor = global::NexusClanUtil.GetSteamId(variable2.GetAsString());
	}

	// Token: 0x06006777 RID: 26487 RVA: 0x002571C4 File Offset: 0x002553C4
	public static void GetBanner(this NexusClan clan, out byte[] logo, out Color32 color)
	{
		Variable variable;
		logo = ((clan.TryGetVariable("logo", out variable) && variable.Type == VariableType.Binary) ? variable.GetAsBinary() : null);
		Variable variable2;
		color = ((clan.TryGetVariable("color", out variable2) && variable2.Type == VariableType.String) ? ColorEx.FromInt32(int.Parse(variable2.GetAsString())) : Color.white);
	}

	// Token: 0x06006778 RID: 26488 RVA: 0x00257230 File Offset: 0x00255430
	public static global::ClanRole ToClanRole(this NexusClanRole role)
	{
		bool flag = role.Rank == 1;
		Variable variable;
		Variable variable2;
		Variable variable3;
		return new global::ClanRole
		{
			RoleId = role.RoleId,
			Rank = role.Rank,
			Name = role.Name,
			CanInvite = (flag || role.CanInvite),
			CanKick = (flag || role.CanKick),
			CanPromote = (flag || role.CanPromote),
			CanDemote = (flag || role.CanDemote),
			CanSetLogo = (flag || (role.TryGetVariable("can_set_logo", out variable) && global::NexusClanUtil.ParseFlag(variable, false))),
			CanSetMotd = (flag || (role.TryGetVariable("can_set_motd", out variable2) && global::NexusClanUtil.ParseFlag(variable2, false))),
			CanSetPlayerNotes = (flag || (role.TryGetVariable("can_set_player_notes", out variable3) && global::NexusClanUtil.ParseFlag(variable3, false))),
			CanAccessLogs = (flag || role.CanAccessLogs),
			CanAccessScoreEvents = (flag || role.CanAccessScoreEvents)
		};
	}

	// Token: 0x06006779 RID: 26489 RVA: 0x0025735C File Offset: 0x0025555C
	public static global::ClanMember ToClanMember(this NexusClanMember member)
	{
		Variable variable;
		member.TryGetVariable("notes", out variable);
		return new global::ClanMember
		{
			SteamId = global::NexusClanUtil.GetSteamId(member.PlayerId),
			RoleId = member.RoleId,
			Joined = member.Joined * 1000L,
			LastSeen = member.LastSeen * 1000L,
			Notes = ((variable != null) ? variable.GetAsString() : null),
			NotesTimestamp = ((variable != null) ? variable.LastUpdated : 0L)
		};
	}

	// Token: 0x0600677A RID: 26490 RVA: 0x002573F0 File Offset: 0x002555F0
	public static global::ClanInvite ToClanInvite(this Facepunch.Nexus.Models.ClanInvite invite)
	{
		return new global::ClanInvite
		{
			SteamId = global::NexusClanUtil.GetSteamId(invite.PlayerId),
			Recruiter = global::NexusClanUtil.GetSteamId(invite.RecruiterPlayerId),
			Timestamp = invite.Created * 1000L
		};
	}

	// Token: 0x0600677B RID: 26491 RVA: 0x00257444 File Offset: 0x00255644
	public static ClanResult ToClanResult(this NexusClanResultCode result)
	{
		switch (result)
		{
		case NexusClanResultCode.Fail:
			return ClanResult.Fail;
		case NexusClanResultCode.Success:
			return ClanResult.Success;
		case NexusClanResultCode.NoClan:
			return ClanResult.NoClan;
		case NexusClanResultCode.NotFound:
			return ClanResult.NotFound;
		case NexusClanResultCode.NoPermission:
			return ClanResult.NoPermission;
		case NexusClanResultCode.DuplicateName:
			return ClanResult.DuplicateName;
		case NexusClanResultCode.RoleNotEmpty:
			return ClanResult.RoleNotEmpty;
		case NexusClanResultCode.CannotSwapLeader:
			return ClanResult.CannotSwapLeader;
		case NexusClanResultCode.CannotDeleteLeader:
			return ClanResult.CannotDeleteLeader;
		case NexusClanResultCode.CannotKickLeader:
			return ClanResult.CannotKickLeader;
		case NexusClanResultCode.CannotDemoteLeader:
			return ClanResult.CannotDemoteLeader;
		case NexusClanResultCode.AlreadyInAClan:
			return ClanResult.AlreadyInAClan;
		default:
			throw new NotSupportedException(string.Format("Cannot map NexusClanResultCode {0} to ClanResult", result));
		}
	}

	// Token: 0x0600677C RID: 26492 RVA: 0x002574C0 File Offset: 0x002556C0
	public static ClanRoleParameters ToRoleParameters(this global::ClanRole role)
	{
		return new ClanRoleParameters
		{
			Name = role.Name,
			CanInvite = role.CanInvite,
			CanKick = role.CanKick,
			CanPromote = role.CanPromote,
			CanDemote = role.CanDemote,
			CanAccessLogs = role.CanAccessLogs,
			CanAccessScoreEvents = role.CanAccessScoreEvents,
			Variables = new List<VariableUpdate>(3)
			{
				global::NexusClanUtil.FlagVariable("can_set_logo", role.CanSetLogo),
				global::NexusClanUtil.FlagVariable("can_set_motd", role.CanSetMotd),
				global::NexusClanUtil.FlagVariable("can_set_player_notes", role.CanSetPlayerNotes)
			}
		};
	}

	// Token: 0x0600677D RID: 26493 RVA: 0x00257580 File Offset: 0x00255780
	public static VariableUpdate FlagVariable(string key, bool value)
	{
		return new VariableUpdate(key, value ? bool.TrueString : bool.FalseString, null, null);
	}

	// Token: 0x0600677E RID: 26494 RVA: 0x002575B4 File Offset: 0x002557B4
	private static bool ParseFlag(Variable variable, bool defaultValue = false)
	{
		bool flag;
		return variable != null && variable.Type == VariableType.String && bool.TryParse(variable.GetAsString(), out flag) && flag;
	}

	// Token: 0x04005782 RID: 22402
	public const string MotdVariable = "motd";

	// Token: 0x04005783 RID: 22403
	public const string MotdAuthorVariable = "motd_author";

	// Token: 0x04005784 RID: 22404
	public const string LogoVariable = "logo";

	// Token: 0x04005785 RID: 22405
	public const string ColorVariable = "color";

	// Token: 0x04005786 RID: 22406
	public const string CanSetLogoVariable = "can_set_logo";

	// Token: 0x04005787 RID: 22407
	public const string CanSetMotdVariable = "can_set_motd";

	// Token: 0x04005788 RID: 22408
	public const string CanSetPlayerNotesVariable = "can_set_player_notes";

	// Token: 0x04005789 RID: 22409
	public const string PlayerNoteVariable = "notes";

	// Token: 0x0400578A RID: 22410
	public static readonly List<VariableUpdate> DefaultLeaderVariables = new List<VariableUpdate>
	{
		new VariableUpdate("can_set_logo", bool.TrueString, null, null),
		new VariableUpdate("can_set_motd", bool.TrueString, null, null),
		new VariableUpdate("can_set_player_notes", bool.TrueString, null, null)
	};

	// Token: 0x0400578B RID: 22411
	private static readonly Memoized<string, ulong> SteamIdToPlayerId = new Memoized<string, ulong>((ulong steamId) => steamId.ToString("G"));
}
