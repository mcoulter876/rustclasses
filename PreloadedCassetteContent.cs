using System;
using UnityEngine;

// Token: 0x020007A6 RID: 1958
public class PreloadedCassetteContent : ScriptableObject
{
	// Token: 0x060045CA RID: 17866 RVA: 0x0019DBA0 File Offset: 0x0019BDA0
	public global::SoundDefinition GetSoundContent(int index, global::PreloadedCassetteContent.PreloadType type)
	{
		switch (type)
		{
		case global::PreloadedCassetteContent.PreloadType.Short:
			return this.GetDefinition(index, this.ShortTapeContent);
		case global::PreloadedCassetteContent.PreloadType.Medium:
			return this.GetDefinition(index, this.MediumTapeContent);
		case global::PreloadedCassetteContent.PreloadType.Long:
			return this.GetDefinition(index, this.LongTapeContent);
		default:
			return null;
		}
	}

	// Token: 0x060045CB RID: 17867 RVA: 0x0019DBEC File Offset: 0x0019BDEC
	private global::SoundDefinition GetDefinition(int index, global::SoundDefinition[] array)
	{
		index = Mathf.Clamp(index, 0, array.Length);
		return array[index];
	}

	// Token: 0x060045CC RID: 17868 RVA: 0x0019DC00 File Offset: 0x0019BE00
	public uint GetSoundContentId(global::SoundDefinition def)
	{
		uint num = 0U;
		global::SoundDefinition[] array = this.ShortTapeContent;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == def)
			{
				return num;
			}
			num += 1U;
		}
		array = this.MediumTapeContent;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == def)
			{
				return num;
			}
			num += 1U;
		}
		array = this.LongTapeContent;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == def)
			{
				return num;
			}
			num += 1U;
		}
		return num;
	}

	// Token: 0x060045CD RID: 17869 RVA: 0x0019DC84 File Offset: 0x0019BE84
	public global::SoundDefinition GetSoundContent(uint id)
	{
		int num = 0;
		foreach (global::SoundDefinition result in this.ShortTapeContent)
		{
			if ((long)num++ == (long)((ulong)id))
			{
				return result;
			}
		}
		foreach (global::SoundDefinition result2 in this.MediumTapeContent)
		{
			if ((long)num++ == (long)((ulong)id))
			{
				return result2;
			}
		}
		foreach (global::SoundDefinition result3 in this.LongTapeContent)
		{
			if ((long)num++ == (long)((ulong)id))
			{
				return result3;
			}
		}
		return null;
	}

	// Token: 0x040032D8 RID: 13016
	public global::SoundDefinition[] ShortTapeContent;

	// Token: 0x040032D9 RID: 13017
	public global::SoundDefinition[] MediumTapeContent;

	// Token: 0x040032DA RID: 13018
	public global::SoundDefinition[] LongTapeContent;

	// Token: 0x020007A7 RID: 1959
	public enum PreloadType
	{
		// Token: 0x040032DC RID: 13020
		Short,
		// Token: 0x040032DD RID: 13021
		Medium,
		// Token: 0x040032DE RID: 13022
		Long
	}
}
