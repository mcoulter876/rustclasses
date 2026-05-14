using System;
using System.Collections.Generic;

// Token: 0x02000FE8 RID: 4072
public static class StringFormatCache
{
	// Token: 0x060069E1 RID: 27105 RVA: 0x0026894C File Offset: 0x00266B4C
	public static string Get(string format, string value1)
	{
		global::StringFormatCache.Key1 key = new global::StringFormatCache.Key1(format, value1);
		string text;
		if (!global::StringFormatCache.dict1.TryGetValue(key, out text))
		{
			text = string.Format(format, value1);
			global::StringFormatCache.dict1.Add(key, text);
		}
		return text;
	}

	// Token: 0x060069E2 RID: 27106 RVA: 0x00268988 File Offset: 0x00266B88
	public static string Get(string format, string value1, string value2)
	{
		global::StringFormatCache.Key2 key = new global::StringFormatCache.Key2(format, value1, value2);
		string text;
		if (!global::StringFormatCache.dict2.TryGetValue(key, out text))
		{
			text = string.Format(format, value1, value2);
			global::StringFormatCache.dict2.Add(key, text);
		}
		return text;
	}

	// Token: 0x060069E3 RID: 27107 RVA: 0x002689C4 File Offset: 0x00266BC4
	public static string Get(string format, string value1, string value2, string value3)
	{
		global::StringFormatCache.Key3 key = new global::StringFormatCache.Key3(format, value1, value2, value3);
		string text;
		if (!global::StringFormatCache.dict3.TryGetValue(key, out text))
		{
			text = string.Format(format, value1, value2, value3);
			global::StringFormatCache.dict3.Add(key, text);
		}
		return text;
	}

	// Token: 0x060069E4 RID: 27108 RVA: 0x00268A04 File Offset: 0x00266C04
	public static string Get(string format, string value1, string value2, string value3, string value4)
	{
		global::StringFormatCache.Key4 key = new global::StringFormatCache.Key4(format, value1, value2, value3, value4);
		string text;
		if (!global::StringFormatCache.dict4.TryGetValue(key, out text))
		{
			text = string.Format(format, new object[]
			{
				value1,
				value2,
				value3,
				value4
			});
			global::StringFormatCache.dict4.Add(key, text);
		}
		return text;
	}

	// Token: 0x04005A88 RID: 23176
	private static Dictionary<global::StringFormatCache.Key1, string> dict1 = new Dictionary<global::StringFormatCache.Key1, string>();

	// Token: 0x04005A89 RID: 23177
	private static Dictionary<global::StringFormatCache.Key2, string> dict2 = new Dictionary<global::StringFormatCache.Key2, string>();

	// Token: 0x04005A8A RID: 23178
	private static Dictionary<global::StringFormatCache.Key3, string> dict3 = new Dictionary<global::StringFormatCache.Key3, string>();

	// Token: 0x04005A8B RID: 23179
	private static Dictionary<global::StringFormatCache.Key4, string> dict4 = new Dictionary<global::StringFormatCache.Key4, string>();

	// Token: 0x02000FE9 RID: 4073
	private struct Key1 : IEquatable<global::StringFormatCache.Key1>
	{
		// Token: 0x060069E6 RID: 27110 RVA: 0x00268A84 File Offset: 0x00266C84
		public Key1(string format, string value1)
		{
			this.format = format;
			this.value1 = value1;
		}

		// Token: 0x060069E7 RID: 27111 RVA: 0x00268A94 File Offset: 0x00266C94
		public override int GetHashCode()
		{
			return this.format.GetHashCode() ^ this.value1.GetHashCode();
		}

		// Token: 0x060069E8 RID: 27112 RVA: 0x00268AB0 File Offset: 0x00266CB0
		public override bool Equals(object other)
		{
			return other is global::StringFormatCache.Key1 && this.Equals((global::StringFormatCache.Key1)other);
		}

		// Token: 0x060069E9 RID: 27113 RVA: 0x00268AC8 File Offset: 0x00266CC8
		public bool Equals(global::StringFormatCache.Key1 other)
		{
			return this.format == other.format && this.value1 == other.value1;
		}

		// Token: 0x04005A8C RID: 23180
		public string format;

		// Token: 0x04005A8D RID: 23181
		public string value1;
	}

	// Token: 0x02000FEA RID: 4074
	private struct Key2 : IEquatable<global::StringFormatCache.Key2>
	{
		// Token: 0x060069EA RID: 27114 RVA: 0x00268AF0 File Offset: 0x00266CF0
		public Key2(string format, string value1, string value2)
		{
			this.format = format;
			this.value1 = value1;
			this.value2 = value2;
		}

		// Token: 0x060069EB RID: 27115 RVA: 0x00268B08 File Offset: 0x00266D08
		public override int GetHashCode()
		{
			return this.format.GetHashCode() ^ this.value1.GetHashCode() ^ this.value2.GetHashCode();
		}

		// Token: 0x060069EC RID: 27116 RVA: 0x00268B30 File Offset: 0x00266D30
		public override bool Equals(object other)
		{
			return other is global::StringFormatCache.Key2 && this.Equals((global::StringFormatCache.Key2)other);
		}

		// Token: 0x060069ED RID: 27117 RVA: 0x00268B48 File Offset: 0x00266D48
		public bool Equals(global::StringFormatCache.Key2 other)
		{
			return this.format == other.format && this.value1 == other.value1 && this.value2 == other.value2;
		}

		// Token: 0x04005A8E RID: 23182
		public string format;

		// Token: 0x04005A8F RID: 23183
		public string value1;

		// Token: 0x04005A90 RID: 23184
		public string value2;
	}

	// Token: 0x02000FEB RID: 4075
	private struct Key3 : IEquatable<global::StringFormatCache.Key3>
	{
		// Token: 0x060069EE RID: 27118 RVA: 0x00268B84 File Offset: 0x00266D84
		public Key3(string format, string value1, string value2, string value3)
		{
			this.format = format;
			this.value1 = value1;
			this.value2 = value2;
			this.value3 = value3;
		}

		// Token: 0x060069EF RID: 27119 RVA: 0x00268BA4 File Offset: 0x00266DA4
		public override int GetHashCode()
		{
			return this.format.GetHashCode() ^ this.value1.GetHashCode() ^ this.value2.GetHashCode() ^ this.value3.GetHashCode();
		}

		// Token: 0x060069F0 RID: 27120 RVA: 0x00268BD8 File Offset: 0x00266DD8
		public override bool Equals(object other)
		{
			return other is global::StringFormatCache.Key3 && this.Equals((global::StringFormatCache.Key3)other);
		}

		// Token: 0x060069F1 RID: 27121 RVA: 0x00268BF0 File Offset: 0x00266DF0
		public bool Equals(global::StringFormatCache.Key3 other)
		{
			return this.format == other.format && this.value1 == other.value1 && this.value2 == other.value2 && this.value3 == other.value3;
		}

		// Token: 0x04005A91 RID: 23185
		public string format;

		// Token: 0x04005A92 RID: 23186
		public string value1;

		// Token: 0x04005A93 RID: 23187
		public string value2;

		// Token: 0x04005A94 RID: 23188
		public string value3;
	}

	// Token: 0x02000FEC RID: 4076
	private struct Key4 : IEquatable<global::StringFormatCache.Key4>
	{
		// Token: 0x060069F2 RID: 27122 RVA: 0x00268C4C File Offset: 0x00266E4C
		public Key4(string format, string value1, string value2, string value3, string value4)
		{
			this.format = format;
			this.value1 = value1;
			this.value2 = value2;
			this.value3 = value3;
			this.value4 = value4;
		}

		// Token: 0x060069F3 RID: 27123 RVA: 0x00268C74 File Offset: 0x00266E74
		public override int GetHashCode()
		{
			return this.format.GetHashCode() ^ this.value1.GetHashCode() ^ this.value2.GetHashCode() ^ this.value3.GetHashCode() ^ this.value4.GetHashCode();
		}

		// Token: 0x060069F4 RID: 27124 RVA: 0x00268CB4 File Offset: 0x00266EB4
		public override bool Equals(object other)
		{
			return other is global::StringFormatCache.Key4 && this.Equals((global::StringFormatCache.Key4)other);
		}

		// Token: 0x060069F5 RID: 27125 RVA: 0x00268CCC File Offset: 0x00266ECC
		public bool Equals(global::StringFormatCache.Key4 other)
		{
			return this.format == other.format && this.value1 == other.value1 && this.value2 == other.value2 && this.value3 == other.value3 && this.value4 == other.value4;
		}

		// Token: 0x04005A95 RID: 23189
		public string format;

		// Token: 0x04005A96 RID: 23190
		public string value1;

		// Token: 0x04005A97 RID: 23191
		public string value2;

		// Token: 0x04005A98 RID: 23192
		public string value3;

		// Token: 0x04005A99 RID: 23193
		public string value4;
	}
}
