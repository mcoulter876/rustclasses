using System;

// Token: 0x020012A1 RID: 4769
[Serializable]
public class FloatConditions
{
	// Token: 0x06006F63 RID: 28515 RVA: 0x002786F0 File Offset: 0x002768F0
	public bool AllTrue(float val)
	{
		foreach (global::FloatConditions.Condition condition in this.conditions)
		{
			if (!condition.Test(val))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04006869 RID: 26729
	public global::FloatConditions.Condition[] conditions;

	// Token: 0x020012A2 RID: 4770
	[Serializable]
	public struct Condition
	{
		// Token: 0x06006F65 RID: 28517 RVA: 0x00278730 File Offset: 0x00276930
		public bool Test(float val)
		{
			switch (this.type)
			{
			case global::FloatConditions.Condition.Types.Equal:
				return val == this.value;
			case global::FloatConditions.Condition.Types.NotEqual:
				return val != this.value;
			case global::FloatConditions.Condition.Types.Higher:
				return val > this.value;
			case global::FloatConditions.Condition.Types.Lower:
				return val < this.value;
			default:
				return false;
			}
		}

		// Token: 0x0400686A RID: 26730
		public global::FloatConditions.Condition.Types type;

		// Token: 0x0400686B RID: 26731
		public float value;

		// Token: 0x020012A3 RID: 4771
		public enum Types
		{
			// Token: 0x0400686D RID: 26733
			Equal,
			// Token: 0x0400686E RID: 26734
			NotEqual,
			// Token: 0x0400686F RID: 26735
			Higher,
			// Token: 0x04006870 RID: 26736
			Lower
		}
	}
}
