using System;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x02001804 RID: 6148
	public interface IMotionToggle
	{
		// Token: 0x06008EBA RID: 36538
		void MotionStart();

		// Token: 0x06008EBB RID: 36539
		void OnBeforeMaterialChange();

		// Token: 0x06008EBC RID: 36540
		void OnAfterMaterialChange();
	}
}
