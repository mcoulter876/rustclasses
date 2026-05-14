using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

// Token: 0x02000A5F RID: 2655
public static class ClanInvitationExtensions
{
	// Token: 0x060053E2 RID: 21474 RVA: 0x001E0248 File Offset: 0x001DE448
	public static ClanInvitations ToProto(this List<ClanInvitation> invitations)
	{
		List<ClanInvitations.Invitation> list = Pool.Get<List<ClanInvitations.Invitation>>();
		foreach (ClanInvitation invitation in invitations)
		{
			list.Add(invitation.ToProto());
		}
		ClanInvitations clanInvitations = Pool.Get<ClanInvitations>();
		clanInvitations.invitations = list;
		return clanInvitations;
	}

	// Token: 0x060053E3 RID: 21475 RVA: 0x001E02B0 File Offset: 0x001DE4B0
	public static ClanInvitations.Invitation ToProto(this ClanInvitation invitation)
	{
		ClanInvitations.Invitation invitation2 = Pool.Get<ClanInvitations.Invitation>();
		invitation2.clanId = invitation.ClanId;
		invitation2.recruiter = invitation.Recruiter;
		invitation2.timestamp = invitation.Timestamp;
		return invitation2;
	}
}
