using System;

// Token: 0x02000799 RID: 1945
public interface ICassettePlayer
{
	// Token: 0x0600456F RID: 17775
	void OnCassetteInserted(global::Cassette c);

	// Token: 0x06004570 RID: 17776
	void OnCassetteRemoved(global::Cassette c);

	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06004571 RID: 17777
	global::BaseEntity ToBaseEntity { get; }
}
