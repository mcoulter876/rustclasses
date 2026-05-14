using System;
using Rust.UI;

// Token: 0x0200108D RID: 4237
public class PickAFriend : global::UIDialog
{
	// Token: 0x17000853 RID: 2131
	// (set) Token: 0x06006AF1 RID: 27377 RVA: 0x0026ACE8 File Offset: 0x00268EE8
	public Func<ulong, bool> shouldShowPlayer
	{
		set
		{
			if (this.friendsList != null)
			{
				this.friendsList.shouldShowPlayer = value;
			}
		}
	}

	// Token: 0x04005E0F RID: 24079
	public RustInput rustInput;

	// Token: 0x04005E10 RID: 24080
	public bool AutoSelectInputField;

	// Token: 0x04005E11 RID: 24081
	public bool AllowMultiple;

	// Token: 0x04005E12 RID: 24082
	public Action<ulong, string> onSelected;

	// Token: 0x04005E13 RID: 24083
	public global::SteamFriendsList friendsList;
}
