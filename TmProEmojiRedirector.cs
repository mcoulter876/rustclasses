using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Token: 0x02001030 RID: 4144
public class TmProEmojiRedirector : MonoBehaviour
{
	// Token: 0x06006A63 RID: 27235 RVA: 0x00269E08 File Offset: 0x00268008
	public static void FindEmojiSubstitutions(string text, global::RustEmojiLibrary library, List<ValueTuple<global::TmProEmojiRedirector.EmojiSub, int>> foundSubs, bool richText, bool isServer = false, int messageLength = 0)
	{
		global::TmProEmojiRedirector.EmojiSub emojiSub = default(global::TmProEmojiRedirector.EmojiSub);
		bool flag = false;
		int num = 0;
		int num2 = 0;
		bool flag2 = false;
		int num3 = 0;
		int length = text.Length;
		if (messageLength > 0)
		{
			num3 = length - messageLength;
		}
		foundSubs.Clear();
		int i = 0;
		while (i < length)
		{
			char c = text[i];
			num2++;
			if (!richText)
			{
				goto IL_B5;
			}
			if (c == '<')
			{
				bool flag3 = false;
				int num4 = i + 1;
				while (num4 < length && text[num4] != '​')
				{
					if (text[num4] == '>')
					{
						flag3 = true;
						break;
					}
					if (text[num4] == '<')
					{
						break;
					}
					num4++;
				}
				if (flag3)
				{
					flag2 = true;
					goto IL_144;
				}
			}
			if (flag2 && c == '>')
			{
				flag2 = false;
			}
			else if (!flag2)
			{
				goto IL_B5;
			}
			IL_144:
			i++;
			continue;
			IL_B5:
			if (num2 < num3)
			{
				num++;
				goto IL_144;
			}
			if (c == ':')
			{
				if (!flag)
				{
					flag = true;
					emojiSub.targetCharIndex = num;
					emojiSub.targetCharIndexWithRichText = num2 - 1;
				}
				else
				{
					int item;
					int num5;
					if (library.TryGetEmoji(emojiSub.targetEmoji, out emojiSub.targetEmojiResult, out item, out num5, isServer))
					{
						foundSubs.Add(new ValueTuple<global::TmProEmojiRedirector.EmojiSub, int>(emojiSub, item));
					}
					emojiSub = default(global::TmProEmojiRedirector.EmojiSub);
					flag = false;
				}
			}
			else if (flag)
			{
				emojiSub.targetEmoji += c.ToString();
				if (c == ' ')
				{
					emojiSub = default(global::TmProEmojiRedirector.EmojiSub);
					flag = false;
				}
			}
			num++;
			goto IL_144;
		}
	}

	// Token: 0x04005B44 RID: 23364
	public global::GameObjectRef SpritePrefab;

	// Token: 0x04005B45 RID: 23365
	public float EmojiScale = 1.5f;

	// Token: 0x04005B46 RID: 23366
	public bool NonDestructiveChange;

	// Token: 0x04005B47 RID: 23367
	public bool CanTextHaveLegitimateRichText = true;

	// Token: 0x02001031 RID: 4145
	public struct EmojiSub
	{
		// Token: 0x04005B48 RID: 23368
		public int targetCharIndex;

		// Token: 0x04005B49 RID: 23369
		public int targetCharIndexWithRichText;

		// Token: 0x04005B4A RID: 23370
		public string targetEmoji;

		// Token: 0x04005B4B RID: 23371
		public global::RustEmojiLibrary.EmojiSource targetEmojiResult;

		// Token: 0x04005B4C RID: 23372
		public TMP_CharacterInfo charToReplace;
	}
}
