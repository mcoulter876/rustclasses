using System;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x0200150C RID: 5388
	internal static class SetPropertyUtility
	{
		// Token: 0x06007921 RID: 31009 RVA: 0x002AA970 File Offset: 0x002A8B70
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06007922 RID: 31010 RVA: 0x002AA9C0 File Offset: 0x002A8BC0
		public static bool SetEquatableStruct<T>(ref T currentValue, T newValue) where T : IEquatable<T>
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06007923 RID: 31011 RVA: 0x002AA9DC File Offset: 0x002A8BDC
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x06007924 RID: 31012 RVA: 0x002AA9FC File Offset: 0x002A8BFC
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}
	}
}
