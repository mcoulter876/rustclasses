using System;
using UnityEngine;

// Token: 0x02000C7A RID: 3194
[CreateAssetMenu(menuName = "Rust/MaterialSound")]
public class MaterialSound : ScriptableObject
{
	// Token: 0x04004AD2 RID: 19154
	public global::SoundDefinition DefaultSound;

	// Token: 0x04004AD3 RID: 19155
	public global::MaterialSound.Entry[] Entries;

	// Token: 0x02000C7B RID: 3195
	[Serializable]
	public class Entry
	{
		// Token: 0x04004AD4 RID: 19156
		public PhysicMaterial Material;

		// Token: 0x04004AD5 RID: 19157
		public global::SoundDefinition Sound;
	}
}
