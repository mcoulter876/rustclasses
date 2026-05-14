using System;
using System.Text;
using Facepunch;

namespace System.Collections
{
	// Token: 0x02001438 RID: 5176
	public static class BitArrayEx
	{
		// Token: 0x060075FB RID: 30203 RVA: 0x0029925C File Offset: 0x0029745C
		public static bool TryFind(this BitArray array, out int i, int max = 2147483647, bool value = false, int start = 0)
		{
			int num = Math.Min(array.Length, max);
			for (i = start; i < num; i++)
			{
				if (array.Get(i) == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060075FC RID: 30204 RVA: 0x00299298 File Offset: 0x00297498
		public static string ToStringEx(this BitArray array)
		{
			StringBuilder stringBuilder = Pool.Get<StringBuilder>();
			stringBuilder.EnsureCapacity(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array.Get(i) ? '|' : '_');
			}
			string result = stringBuilder.ToString();
			Pool.FreeUnmanaged(ref stringBuilder);
			return result;
		}
	}
}
