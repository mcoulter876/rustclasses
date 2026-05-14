using System;
using System.Globalization;

namespace TinyJSON
{
	// Token: 0x020013C1 RID: 5057
	public sealed class ProxyNumber : Variant
	{
		// Token: 0x06007419 RID: 29721 RVA: 0x0028FB20 File Offset: 0x0028DD20
		public ProxyNumber(IConvertible value)
		{
			string text = value as string;
			this.value = ((text != null) ? ProxyNumber.Parse(text) : value);
		}

		// Token: 0x0600741A RID: 29722 RVA: 0x0028FB4C File Offset: 0x0028DD4C
		private static IConvertible Parse(string value)
		{
			if (value.IndexOfAny(ProxyNumber.floatingPointCharacters) == -1)
			{
				ulong num2;
				if (value[0] == '-')
				{
					long num;
					if (long.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num))
					{
						return num;
					}
				}
				else if (ulong.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num2))
				{
					return num2;
				}
			}
			decimal num3;
			if (decimal.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num3))
			{
				double num4;
				if (num3 == 0m && double.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num4) && Math.Abs(num4) > 5E-324)
				{
					return num4;
				}
				return num3;
			}
			else
			{
				double num5;
				if (double.TryParse(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out num5))
				{
					return num5;
				}
				return 0;
			}
		}

		// Token: 0x0600741B RID: 29723 RVA: 0x0028FC20 File Offset: 0x0028DE20
		public override bool ToBoolean(IFormatProvider provider)
		{
			return this.value.ToBoolean(provider);
		}

		// Token: 0x0600741C RID: 29724 RVA: 0x0028FC30 File Offset: 0x0028DE30
		public override byte ToByte(IFormatProvider provider)
		{
			return this.value.ToByte(provider);
		}

		// Token: 0x0600741D RID: 29725 RVA: 0x0028FC40 File Offset: 0x0028DE40
		public override char ToChar(IFormatProvider provider)
		{
			return this.value.ToChar(provider);
		}

		// Token: 0x0600741E RID: 29726 RVA: 0x0028FC50 File Offset: 0x0028DE50
		public override decimal ToDecimal(IFormatProvider provider)
		{
			return this.value.ToDecimal(provider);
		}

		// Token: 0x0600741F RID: 29727 RVA: 0x0028FC60 File Offset: 0x0028DE60
		public override double ToDouble(IFormatProvider provider)
		{
			return this.value.ToDouble(provider);
		}

		// Token: 0x06007420 RID: 29728 RVA: 0x0028FC70 File Offset: 0x0028DE70
		public override short ToInt16(IFormatProvider provider)
		{
			return this.value.ToInt16(provider);
		}

		// Token: 0x06007421 RID: 29729 RVA: 0x0028FC80 File Offset: 0x0028DE80
		public override int ToInt32(IFormatProvider provider)
		{
			return this.value.ToInt32(provider);
		}

		// Token: 0x06007422 RID: 29730 RVA: 0x0028FC90 File Offset: 0x0028DE90
		public override long ToInt64(IFormatProvider provider)
		{
			return this.value.ToInt64(provider);
		}

		// Token: 0x06007423 RID: 29731 RVA: 0x0028FCA0 File Offset: 0x0028DEA0
		public override sbyte ToSByte(IFormatProvider provider)
		{
			return this.value.ToSByte(provider);
		}

		// Token: 0x06007424 RID: 29732 RVA: 0x0028FCB0 File Offset: 0x0028DEB0
		public override float ToSingle(IFormatProvider provider)
		{
			return this.value.ToSingle(provider);
		}

		// Token: 0x06007425 RID: 29733 RVA: 0x0028FCC0 File Offset: 0x0028DEC0
		public override string ToString(IFormatProvider provider)
		{
			return this.value.ToString(provider);
		}

		// Token: 0x06007426 RID: 29734 RVA: 0x0028FCD0 File Offset: 0x0028DED0
		public override ushort ToUInt16(IFormatProvider provider)
		{
			return this.value.ToUInt16(provider);
		}

		// Token: 0x06007427 RID: 29735 RVA: 0x0028FCE0 File Offset: 0x0028DEE0
		public override uint ToUInt32(IFormatProvider provider)
		{
			return this.value.ToUInt32(provider);
		}

		// Token: 0x06007428 RID: 29736 RVA: 0x0028FCF0 File Offset: 0x0028DEF0
		public override ulong ToUInt64(IFormatProvider provider)
		{
			return this.value.ToUInt64(provider);
		}

		// Token: 0x04006DCA RID: 28106
		private static readonly char[] floatingPointCharacters = new char[]
		{
			'.',
			'e'
		};

		// Token: 0x04006DCB RID: 28107
		private readonly IConvertible value;
	}
}
