using System;
using System.Globalization;

namespace TinyJSON
{
	// Token: 0x020013C4 RID: 5060
	public abstract class Variant : IConvertible
	{
		// Token: 0x06007437 RID: 29751 RVA: 0x0028FE08 File Offset: 0x0028E008
		public void Make<T>(out T item)
		{
			JSON.MakeInto<T>(this, out item);
		}

		// Token: 0x06007438 RID: 29752 RVA: 0x0028FE14 File Offset: 0x0028E014
		public T Make<T>()
		{
			T result;
			JSON.MakeInto<T>(this, out result);
			return result;
		}

		// Token: 0x06007439 RID: 29753 RVA: 0x0028FE2C File Offset: 0x0028E02C
		public string ToJSON()
		{
			return JSON.Dump(this);
		}

		// Token: 0x0600743A RID: 29754 RVA: 0x0028FE34 File Offset: 0x0028E034
		public virtual TypeCode GetTypeCode()
		{
			return TypeCode.Object;
		}

		// Token: 0x0600743B RID: 29755 RVA: 0x0028FE38 File Offset: 0x0028E038
		public virtual object ToType(Type conversionType, IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to " + conversionType.Name);
		}

		// Token: 0x0600743C RID: 29756 RVA: 0x0028FE68 File Offset: 0x0028E068
		public virtual DateTime ToDateTime(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to DateTime");
		}

		// Token: 0x0600743D RID: 29757 RVA: 0x0028FE90 File Offset: 0x0028E090
		public virtual bool ToBoolean(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Boolean");
		}

		// Token: 0x0600743E RID: 29758 RVA: 0x0028FEB8 File Offset: 0x0028E0B8
		public virtual byte ToByte(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Byte");
		}

		// Token: 0x0600743F RID: 29759 RVA: 0x0028FEE0 File Offset: 0x0028E0E0
		public virtual char ToChar(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Char");
		}

		// Token: 0x06007440 RID: 29760 RVA: 0x0028FF08 File Offset: 0x0028E108
		public virtual decimal ToDecimal(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Decimal");
		}

		// Token: 0x06007441 RID: 29761 RVA: 0x0028FF30 File Offset: 0x0028E130
		public virtual double ToDouble(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Double");
		}

		// Token: 0x06007442 RID: 29762 RVA: 0x0028FF58 File Offset: 0x0028E158
		public virtual short ToInt16(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Int16");
		}

		// Token: 0x06007443 RID: 29763 RVA: 0x0028FF80 File Offset: 0x0028E180
		public virtual int ToInt32(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Int32");
		}

		// Token: 0x06007444 RID: 29764 RVA: 0x0028FFA8 File Offset: 0x0028E1A8
		public virtual long ToInt64(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Int64");
		}

		// Token: 0x06007445 RID: 29765 RVA: 0x0028FFD0 File Offset: 0x0028E1D0
		public virtual sbyte ToSByte(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to SByte");
		}

		// Token: 0x06007446 RID: 29766 RVA: 0x0028FFF8 File Offset: 0x0028E1F8
		public virtual float ToSingle(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to Single");
		}

		// Token: 0x06007447 RID: 29767 RVA: 0x00290020 File Offset: 0x0028E220
		public virtual string ToString(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to String");
		}

		// Token: 0x06007448 RID: 29768 RVA: 0x00290048 File Offset: 0x0028E248
		public virtual ushort ToUInt16(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to UInt16");
		}

		// Token: 0x06007449 RID: 29769 RVA: 0x00290070 File Offset: 0x0028E270
		public virtual uint ToUInt32(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to UInt32");
		}

		// Token: 0x0600744A RID: 29770 RVA: 0x00290098 File Offset: 0x0028E298
		public virtual ulong ToUInt64(IFormatProvider provider)
		{
			string str = "Cannot convert ";
			Type type = base.GetType();
			throw new InvalidCastException(str + ((type != null) ? type.ToString() : null) + " to UInt64");
		}

		// Token: 0x0600744B RID: 29771 RVA: 0x002900C0 File Offset: 0x0028E2C0
		public override string ToString()
		{
			return this.ToString(Variant.FormatProvider);
		}

		// Token: 0x17000934 RID: 2356
		public virtual Variant this[string key]
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000935 RID: 2357
		public virtual Variant this[int index]
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06007450 RID: 29776 RVA: 0x002900F0 File Offset: 0x0028E2F0
		public static implicit operator bool(Variant variant)
		{
			return variant.ToBoolean(Variant.FormatProvider);
		}

		// Token: 0x06007451 RID: 29777 RVA: 0x00290100 File Offset: 0x0028E300
		public static implicit operator float(Variant variant)
		{
			return variant.ToSingle(Variant.FormatProvider);
		}

		// Token: 0x06007452 RID: 29778 RVA: 0x00290110 File Offset: 0x0028E310
		public static implicit operator double(Variant variant)
		{
			return variant.ToDouble(Variant.FormatProvider);
		}

		// Token: 0x06007453 RID: 29779 RVA: 0x00290120 File Offset: 0x0028E320
		public static implicit operator ushort(Variant variant)
		{
			return variant.ToUInt16(Variant.FormatProvider);
		}

		// Token: 0x06007454 RID: 29780 RVA: 0x00290130 File Offset: 0x0028E330
		public static implicit operator short(Variant variant)
		{
			return variant.ToInt16(Variant.FormatProvider);
		}

		// Token: 0x06007455 RID: 29781 RVA: 0x00290140 File Offset: 0x0028E340
		public static implicit operator uint(Variant variant)
		{
			return variant.ToUInt32(Variant.FormatProvider);
		}

		// Token: 0x06007456 RID: 29782 RVA: 0x00290150 File Offset: 0x0028E350
		public static implicit operator int(Variant variant)
		{
			return variant.ToInt32(Variant.FormatProvider);
		}

		// Token: 0x06007457 RID: 29783 RVA: 0x00290160 File Offset: 0x0028E360
		public static implicit operator ulong(Variant variant)
		{
			return variant.ToUInt64(Variant.FormatProvider);
		}

		// Token: 0x06007458 RID: 29784 RVA: 0x00290170 File Offset: 0x0028E370
		public static implicit operator long(Variant variant)
		{
			return variant.ToInt64(Variant.FormatProvider);
		}

		// Token: 0x06007459 RID: 29785 RVA: 0x00290180 File Offset: 0x0028E380
		public static implicit operator decimal(Variant variant)
		{
			return variant.ToDecimal(Variant.FormatProvider);
		}

		// Token: 0x0600745A RID: 29786 RVA: 0x00290190 File Offset: 0x0028E390
		public static implicit operator string(Variant variant)
		{
			return variant.ToString(Variant.FormatProvider);
		}

		// Token: 0x0600745B RID: 29787 RVA: 0x002901A0 File Offset: 0x0028E3A0
		public static implicit operator Guid(Variant variant)
		{
			return new Guid(variant.ToString(Variant.FormatProvider));
		}

		// Token: 0x04006DCF RID: 28111
		protected static readonly IFormatProvider FormatProvider = new NumberFormatInfo();
	}
}
