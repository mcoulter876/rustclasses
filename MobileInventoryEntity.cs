using System;

// Token: 0x020007A3 RID: 1955
public class MobileInventoryEntity : global::BaseEntity
{
	// Token: 0x06004588 RID: 17800 RVA: 0x0019CBAC File Offset: 0x0019ADAC
	public void ToggleRinging(bool state)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, state, false, true);
	}

	// Token: 0x06004589 RID: 17801 RVA: 0x0019CBBC File Offset: 0x0019ADBC
	public void SetSilentMode(bool wantsSilent)
	{
		base.SetFlag(global::MobileInventoryEntity.Flag_Silent, wantsSilent, false, true);
	}

	// Token: 0x040032B1 RID: 12977
	public global::SoundDefinition ringingLoop;

	// Token: 0x040032B2 RID: 12978
	public global::SoundDefinition silentLoop;

	// Token: 0x040032B3 RID: 12979
	public const global::BaseEntity.Flags Ringing = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040032B4 RID: 12980
	public static global::BaseEntity.Flags Flag_Silent = global::BaseEntity.Flags.Reserved2;
}
