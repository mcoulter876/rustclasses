using System;
using Rust.UI;

// Token: 0x02001041 RID: 4161
public class UIClanLogEntry : global::BaseMonoBehaviour, global::IUIPlayerRefreshCallback
{
	// Token: 0x04005BAE RID: 23470
	public static readonly Translate.Phrase FoundedEvent = new global::TokenisedPhrase("clan.log_event.founded", "The clan was founded by {0}.");

	// Token: 0x04005BAF RID: 23471
	public static readonly Translate.Phrase SetMotdEvent = new global::TokenisedPhrase("clan.log_event.set_motd", "{0} has updated the clan's message of the day.");

	// Token: 0x04005BB0 RID: 23472
	public static readonly Translate.Phrase SetLogoEvent = new global::TokenisedPhrase("clan.log_event.set_logo", "{0} has updated the clan's logo.");

	// Token: 0x04005BB1 RID: 23473
	public static readonly Translate.Phrase SetColorEvent = new global::TokenisedPhrase("clan.log_event.set_color", "{0} has changed the clan's banner color to #{1}.");

	// Token: 0x04005BB2 RID: 23474
	public static readonly Translate.Phrase InviteEvent = new global::TokenisedPhrase("clan.log_event.invite", "{1} was invited to the clan by {0}.");

	// Token: 0x04005BB3 RID: 23475
	public static readonly Translate.Phrase LeaveEvent = new global::TokenisedPhrase("clan.log_event.leave", "{0} has left the clan.");

	// Token: 0x04005BB4 RID: 23476
	public static readonly Translate.Phrase KickEvent = new global::TokenisedPhrase("clan.log_event.kick", "{1} was kicked out of the clan by {0}.");

	// Token: 0x04005BB5 RID: 23477
	public static readonly Translate.Phrase AcceptInviteEvent = new global::TokenisedPhrase("clan.log_event.accept_invite", "{0} has joined the clan.");

	// Token: 0x04005BB6 RID: 23478
	public static readonly Translate.Phrase DeclineInviteEvent = new global::TokenisedPhrase("clan.log_event.decline_invite", "{0} has declined their clan invitation.");

	// Token: 0x04005BB7 RID: 23479
	public static readonly Translate.Phrase CancelInviteEvent = new global::TokenisedPhrase("clan.log_event.cancel_invite", "{0} has cancelled {1}'s clan invitation.");

	// Token: 0x04005BB8 RID: 23480
	public static readonly Translate.Phrase CreateRoleEvent = new global::TokenisedPhrase("clan.log_event.create_role", "{0} has created a new role {1}.");

	// Token: 0x04005BB9 RID: 23481
	public static readonly Translate.Phrase UpdateRoleEvent = new global::TokenisedPhrase("clan.log_event.update_role", "{0} has updated the role {1}.");

	// Token: 0x04005BBA RID: 23482
	public static readonly Translate.Phrase UpdateRoleRenamedEvent = new global::TokenisedPhrase("clan.log_event.update_role_renamed", "{0} has updated the role {1} and renamed it to {2}.");

	// Token: 0x04005BBB RID: 23483
	public static readonly Translate.Phrase SwapRolesEvent = new global::TokenisedPhrase("clan.log_event.swap_roles", "{0} has swapped the positions of roles {1} and {2}.");

	// Token: 0x04005BBC RID: 23484
	public static readonly Translate.Phrase DeleteRoleEvent = new global::TokenisedPhrase("clan.log_event.delete_role", "{0} has deleted the role {1}.");

	// Token: 0x04005BBD RID: 23485
	public static readonly Translate.Phrase ChangeRoleEvent = new global::TokenisedPhrase("clan.log_event.change_role", "{0} has changed the role of {1} from {2} to {3}.");

	// Token: 0x04005BBE RID: 23486
	public static readonly Translate.Phrase SetNotesEvent = new global::TokenisedPhrase("clan.log_event.set_notes", "{0} set the notes for {1} to {2}.");

	// Token: 0x04005BBF RID: 23487
	public RustText Event;

	// Token: 0x04005BC0 RID: 23488
	public RustText Time;
}
