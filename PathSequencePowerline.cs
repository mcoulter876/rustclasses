using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D9B RID: 3483
public class PathSequencePowerline : global::PathSequence
{
	// Token: 0x060060B5 RID: 24757 RVA: 0x00224BA8 File Offset: 0x00222DA8
	public override void ApplySequenceReplacement(List<global::Prefab> sequence, ref global::Prefab replacement, global::Prefab[] possibleReplacements, int pathLength, int pathIndex, Vector3 position)
	{
		bool flag = false;
		if (this.Rule == global::PathSequencePowerline.SequenceRule.Powerline)
		{
			if (pathLength >= 3)
			{
				flag = (sequence.Count == 0 || pathIndex == pathLength - 1);
				if (!flag)
				{
					flag = (this.GetIndexCountToRule(sequence, global::PathSequencePowerline.SequenceRule.PowerlinePlatform) >= 2);
				}
			}
		}
		else if (this.Rule == global::PathSequencePowerline.SequenceRule.PowerlinePlatform)
		{
			flag = (pathLength < 3);
			if (!flag)
			{
				int indexCountToRule = this.GetIndexCountToRule(sequence, global::PathSequencePowerline.SequenceRule.PowerlinePlatform);
				flag = (indexCountToRule < 2 && indexCountToRule != sequence.Count && pathIndex < pathLength - 1);
			}
		}
		if (flag)
		{
			global::Prefab prefabOfType = this.GetPrefabOfType(possibleReplacements, (this.Rule == global::PathSequencePowerline.SequenceRule.PowerlinePlatform) ? global::PathSequencePowerline.SequenceRule.Powerline : global::PathSequencePowerline.SequenceRule.PowerlinePlatform);
			if (prefabOfType != null)
			{
				replacement = prefabOfType;
			}
		}
	}

	// Token: 0x060060B6 RID: 24758 RVA: 0x00224C40 File Offset: 0x00222E40
	private global::Prefab GetPrefabOfType(global::Prefab[] options, global::PathSequencePowerline.SequenceRule ruleToFind)
	{
		for (int i = 0; i < options.Length; i++)
		{
			global::PathSequencePowerline pathSequencePowerline = options[i].Attribute.Find<global::PathSequence>(options[i].ID) as global::PathSequencePowerline;
			if (pathSequencePowerline == null || pathSequencePowerline.Rule == ruleToFind)
			{
				return options[i];
			}
		}
		return null;
	}

	// Token: 0x060060B7 RID: 24759 RVA: 0x00224C90 File Offset: 0x00222E90
	private int GetIndexCountToRule(List<global::Prefab> sequence, global::PathSequencePowerline.SequenceRule rule)
	{
		int num = 0;
		for (int i = sequence.Count - 1; i >= 0; i--)
		{
			global::PathSequencePowerline pathSequencePowerline = sequence[i].Attribute.Find<global::PathSequence>(sequence[i].ID) as global::PathSequencePowerline;
			if (pathSequencePowerline != null)
			{
				if (pathSequencePowerline.Rule == rule)
				{
					break;
				}
				num++;
			}
		}
		return num;
	}

	// Token: 0x04004FEA RID: 20458
	public global::PathSequencePowerline.SequenceRule Rule;

	// Token: 0x04004FEB RID: 20459
	private const int RegularPowerlineSpacing = 2;

	// Token: 0x02000D9C RID: 3484
	public enum SequenceRule
	{
		// Token: 0x04004FED RID: 20461
		PowerlinePlatform,
		// Token: 0x04004FEE RID: 20462
		Powerline
	}
}
