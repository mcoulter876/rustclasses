using System;
using System.Collections.Generic;

// Token: 0x020003A0 RID: 928
public static class NucleusGrading
{
	// Token: 0x060035A7 RID: 13735 RVA: 0x001547FC File Offset: 0x001529FC
	public static float GetXpThreshold(global::NucleusGrading.NucleusGrade grade)
	{
		return global::NucleusGrading.NucleusXpThresholds[grade];
	}

	// Token: 0x060035A8 RID: 13736 RVA: 0x0015480C File Offset: 0x00152A0C
	public static string GetGradeAsString(global::NucleusGrading.NucleusGrade grade)
	{
		switch (grade)
		{
		case global::NucleusGrading.NucleusGrade.Grade3:
			return "3";
		case global::NucleusGrading.NucleusGrade.Grade2:
			return "2";
		case global::NucleusGrading.NucleusGrade.Grade1:
			return "1";
		default:
			return "0";
		}
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x0015483C File Offset: 0x00152A3C
	public static global::NucleusGrading.NucleusGrade XpToGrade(float xp)
	{
		if (xp >= global::NucleusGrading.NucleusXpThresholds[global::NucleusGrading.NucleusGrade.Grade1])
		{
			return global::NucleusGrading.NucleusGrade.Grade1;
		}
		if (xp >= global::NucleusGrading.NucleusXpThresholds[global::NucleusGrading.NucleusGrade.Grade2])
		{
			return global::NucleusGrading.NucleusGrade.Grade2;
		}
		return global::NucleusGrading.NucleusGrade.Grade3;
	}

	// Token: 0x060035AA RID: 13738 RVA: 0x00154860 File Offset: 0x00152A60
	public static float XpToNextGrade(float currentXp)
	{
		global::NucleusGrading.NucleusGrade nucleusGrade = global::NucleusGrading.XpToGrade(currentXp);
		global::NucleusGrading.NucleusGrade key;
		if (nucleusGrade == global::NucleusGrading.NucleusGrade.Grade3)
		{
			key = global::NucleusGrading.NucleusGrade.Grade2;
		}
		else
		{
			if (nucleusGrade != global::NucleusGrading.NucleusGrade.Grade2)
			{
				return 0f;
			}
			key = global::NucleusGrading.NucleusGrade.Grade1;
		}
		return global::NucleusGrading.NucleusXpThresholds[key] - currentXp;
	}

	// Token: 0x04002090 RID: 8336
	private static readonly Dictionary<global::NucleusGrading.NucleusGrade, float> NucleusXpThresholds = new Dictionary<global::NucleusGrading.NucleusGrade, float>
	{
		{
			global::NucleusGrading.NucleusGrade.Grade3,
			0f
		},
		{
			global::NucleusGrading.NucleusGrade.Grade2,
			200f
		},
		{
			global::NucleusGrading.NucleusGrade.Grade1,
			600f
		}
	};

	// Token: 0x020003A1 RID: 929
	public enum NucleusGrade
	{
		// Token: 0x04002092 RID: 8338
		Grade3,
		// Token: 0x04002093 RID: 8339
		Grade2,
		// Token: 0x04002094 RID: 8340
		Grade1
	}
}
