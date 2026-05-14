using System;

namespace FIMSpace
{
	// Token: 0x02001660 RID: 5728
	public static class FStringMethods
	{
		// Token: 0x06008048 RID: 32840 RVA: 0x002D439C File Offset: 0x002D259C
		public static string IntToString(this int value, int signs)
		{
			string text = value.ToString();
			int num = signs - text.Length;
			if (num > 0)
			{
				string str = "0";
				for (int i = 1; i < num; i++)
				{
					str += 0.ToString();
				}
				text = str + text;
			}
			return text;
		}

		// Token: 0x06008049 RID: 32841 RVA: 0x002D43EC File Offset: 0x002D25EC
		public static string CapitalizeOnlyFirstLetter(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return text[0].ToString().ToUpper() + ((text.Length > 1) ? text.Substring(1) : "");
		}

		// Token: 0x0600804A RID: 32842 RVA: 0x002D4434 File Offset: 0x002D2634
		public static string CapitalizeFirstLetter(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return text[0].ToString().ToUpper() + text.Substring(1);
		}

		// Token: 0x0600804B RID: 32843 RVA: 0x002D446C File Offset: 0x002D266C
		public static string ReplaceSpacesWithUnderline(this string text)
		{
			if (text.Contains(" "))
			{
				text = text.Replace(" ", "_");
			}
			return text;
		}

		// Token: 0x0600804C RID: 32844 RVA: 0x002D4490 File Offset: 0x002D2690
		public static string GetEndOfStringFromSeparator(this string source, char[] separators, int which = 1, bool fromEnd = false)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int i;
			for (i = source.Length - 1; i >= 0; i--)
			{
				num2++;
				for (int j = 0; j < separators.Length; j++)
				{
					if (source[i] == separators[j])
					{
						num++;
						if (num == which)
						{
							i++;
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			if (!fromEnd)
			{
				return source.Substring(0, source.Length - num2);
			}
			return source.Substring(i, source.Length - i);
		}

		// Token: 0x0600804D RID: 32845 RVA: 0x002D451C File Offset: 0x002D271C
		public static string GetEndOfStringFromStringSeparator(this string source, string[] separators, int which = 1, bool rest = false)
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int i;
			for (i = 0; i < source.Length; i++)
			{
				num2++;
				int num3 = 0;
				while (num3 < separators.Length && i + separators[num3].Length <= source.Length)
				{
					if (source.Substring(i, separators[num3].Length) == separators[num3])
					{
						num++;
						if (num == which)
						{
							i++;
							i += separators[num3].Length - 1;
							flag = true;
							break;
						}
					}
					num3++;
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				return "";
			}
			if (rest)
			{
				return source.Substring(0, source.Length - num2);
			}
			return source.Substring(i, source.Length - i);
		}
	}
}
