using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace TinyJSON
{
	// Token: 0x020013B3 RID: 5043
	public sealed class Encoder
	{
		// Token: 0x060073D8 RID: 29656 RVA: 0x0028E318 File Offset: 0x0028C518
		private Encoder(EncodeOptions options)
		{
			this.options = options;
			this.builder = new StringBuilder();
			this.indent = 0;
		}

		// Token: 0x060073D9 RID: 29657 RVA: 0x0028E33C File Offset: 0x0028C53C
		public static string Encode(object obj)
		{
			return Encoder.Encode(obj, EncodeOptions.None);
		}

		// Token: 0x060073DA RID: 29658 RVA: 0x0028E348 File Offset: 0x0028C548
		public static string Encode(object obj, EncodeOptions options)
		{
			Encoder encoder = new Encoder(options);
			encoder.EncodeValue(obj, false);
			return encoder.builder.ToString();
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060073DB RID: 29659 RVA: 0x0028E364 File Offset: 0x0028C564
		private bool PrettyPrintEnabled
		{
			get
			{
				return (this.options & EncodeOptions.PrettyPrint) == EncodeOptions.PrettyPrint;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060073DC RID: 29660 RVA: 0x0028E374 File Offset: 0x0028C574
		private bool TypeHintsEnabled
		{
			get
			{
				return (this.options & EncodeOptions.NoTypeHints) != EncodeOptions.NoTypeHints;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060073DD RID: 29661 RVA: 0x0028E384 File Offset: 0x0028C584
		private bool IncludePublicPropertiesEnabled
		{
			get
			{
				return (this.options & EncodeOptions.IncludePublicProperties) == EncodeOptions.IncludePublicProperties;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060073DE RID: 29662 RVA: 0x0028E394 File Offset: 0x0028C594
		private bool EnforceHierarchyOrderEnabled
		{
			get
			{
				return (this.options & EncodeOptions.EnforceHierarchyOrder) == EncodeOptions.EnforceHierarchyOrder;
			}
		}

		// Token: 0x060073DF RID: 29663 RVA: 0x0028E3A4 File Offset: 0x0028C5A4
		private void EncodeValue(object value, bool forceTypeHint)
		{
			if (value == null)
			{
				this.builder.Append("null");
				return;
			}
			if (value is string)
			{
				this.EncodeString((string)value);
				return;
			}
			if (value is ProxyString)
			{
				this.EncodeString(((ProxyString)value).ToString(CultureInfo.InvariantCulture));
				return;
			}
			if (value is char)
			{
				this.EncodeString(value.ToString());
				return;
			}
			if (value is bool)
			{
				this.builder.Append(((bool)value) ? "true" : "false");
				return;
			}
			if (value is Enum)
			{
				this.EncodeString(value.ToString());
				return;
			}
			if (value is Array)
			{
				this.EncodeArray((Array)value, forceTypeHint);
				return;
			}
			if (value is IList)
			{
				this.EncodeList((IList)value, forceTypeHint);
				return;
			}
			if (value is IDictionary)
			{
				this.EncodeDictionary((IDictionary)value, forceTypeHint);
				return;
			}
			if (value is Guid)
			{
				this.EncodeString(value.ToString());
				return;
			}
			if (value is ProxyArray)
			{
				this.EncodeProxyArray((ProxyArray)value);
				return;
			}
			if (value is ProxyObject)
			{
				this.EncodeProxyObject((ProxyObject)value);
				return;
			}
			if (value is float || value is double || value is int || value is uint || value is long || value is sbyte || value is byte || value is short || value is ushort || value is ulong || value is decimal || value is ProxyBoolean || value is ProxyNumber)
			{
				this.builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
				return;
			}
			this.EncodeObject(value, forceTypeHint);
		}

		// Token: 0x060073E0 RID: 29664 RVA: 0x0028E558 File Offset: 0x0028C758
		private IEnumerable<FieldInfo> GetFieldsForType(Type type)
		{
			if (this.EnforceHierarchyOrderEnabled)
			{
				Stack<Type> stack = new Stack<Type>();
				while (type != null)
				{
					stack.Push(type);
					type = type.BaseType;
				}
				List<FieldInfo> list = new List<FieldInfo>();
				while (stack.Count > 0)
				{
					list.AddRange(stack.Pop().GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
				}
				return list;
			}
			return type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x060073E1 RID: 29665 RVA: 0x0028E5BC File Offset: 0x0028C7BC
		private IEnumerable<PropertyInfo> GetPropertiesForType(Type type)
		{
			if (this.EnforceHierarchyOrderEnabled)
			{
				Stack<Type> stack = new Stack<Type>();
				while (type != null)
				{
					stack.Push(type);
					type = type.BaseType;
				}
				List<PropertyInfo> list = new List<PropertyInfo>();
				while (stack.Count > 0)
				{
					list.AddRange(stack.Pop().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
				}
				return list;
			}
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x060073E2 RID: 29666 RVA: 0x0028E620 File Offset: 0x0028C820
		private void EncodeObject(object value, bool forceTypeHint)
		{
			Type type = value.GetType();
			this.AppendOpenBrace();
			forceTypeHint = (forceTypeHint || this.TypeHintsEnabled);
			bool includePublicPropertiesEnabled = this.IncludePublicPropertiesEnabled;
			bool firstItem = !forceTypeHint;
			if (forceTypeHint)
			{
				if (this.PrettyPrintEnabled)
				{
					this.AppendIndent();
				}
				this.EncodeString("@type");
				this.AppendColon();
				this.EncodeString(type.FullName);
				firstItem = false;
			}
			foreach (FieldInfo fieldInfo in this.GetFieldsForType(type))
			{
				bool forceTypeHint2 = false;
				bool flag = fieldInfo.IsPublic;
				foreach (object o in fieldInfo.GetCustomAttributes(true))
				{
					if (Encoder.excludeAttrType.IsInstanceOfType(o))
					{
						flag = false;
					}
					if (Encoder.includeAttrType.IsInstanceOfType(o))
					{
						flag = true;
					}
					if (Encoder.typeHintAttrType.IsInstanceOfType(o))
					{
						forceTypeHint2 = true;
					}
				}
				if (flag)
				{
					this.AppendComma(firstItem);
					this.EncodeString(fieldInfo.Name);
					this.AppendColon();
					this.EncodeValue(fieldInfo.GetValue(value), forceTypeHint2);
					firstItem = false;
				}
			}
			foreach (PropertyInfo propertyInfo in this.GetPropertiesForType(type))
			{
				if (propertyInfo.CanRead)
				{
					bool forceTypeHint3 = false;
					bool flag2 = includePublicPropertiesEnabled;
					foreach (object o2 in propertyInfo.GetCustomAttributes(true))
					{
						if (Encoder.excludeAttrType.IsInstanceOfType(o2))
						{
							flag2 = false;
						}
						if (Encoder.includeAttrType.IsInstanceOfType(o2))
						{
							flag2 = true;
						}
						if (Encoder.typeHintAttrType.IsInstanceOfType(o2))
						{
							forceTypeHint3 = true;
						}
					}
					if (flag2)
					{
						this.AppendComma(firstItem);
						this.EncodeString(propertyInfo.Name);
						this.AppendColon();
						this.EncodeValue(propertyInfo.GetValue(value, null), forceTypeHint3);
						firstItem = false;
					}
				}
			}
			this.AppendCloseBrace();
		}

		// Token: 0x060073E3 RID: 29667 RVA: 0x0028E83C File Offset: 0x0028CA3C
		private void EncodeProxyArray(ProxyArray value)
		{
			if (value.Count == 0)
			{
				this.builder.Append("[]");
				return;
			}
			this.AppendOpenBracket();
			bool firstItem = true;
			foreach (Variant value2 in ((IEnumerable<Variant>)value))
			{
				this.AppendComma(firstItem);
				this.EncodeValue(value2, false);
				firstItem = false;
			}
			this.AppendCloseBracket();
		}

		// Token: 0x060073E4 RID: 29668 RVA: 0x0028E8B8 File Offset: 0x0028CAB8
		private void EncodeProxyObject(ProxyObject value)
		{
			if (value.Count == 0)
			{
				this.builder.Append("{}");
				return;
			}
			this.AppendOpenBrace();
			bool firstItem = true;
			foreach (string text in value.Keys)
			{
				this.AppendComma(firstItem);
				this.EncodeString(text);
				this.AppendColon();
				this.EncodeValue(value[text], false);
				firstItem = false;
			}
			this.AppendCloseBrace();
		}

		// Token: 0x060073E5 RID: 29669 RVA: 0x0028E950 File Offset: 0x0028CB50
		private void EncodeDictionary(IDictionary value, bool forceTypeHint)
		{
			if (value.Count == 0)
			{
				this.builder.Append("{}");
				return;
			}
			this.AppendOpenBrace();
			bool firstItem = true;
			foreach (object obj in value.Keys)
			{
				this.AppendComma(firstItem);
				this.EncodeString(obj.ToString());
				this.AppendColon();
				this.EncodeValue(value[obj], forceTypeHint);
				firstItem = false;
			}
			this.AppendCloseBrace();
		}

		// Token: 0x060073E6 RID: 29670 RVA: 0x0028E9F0 File Offset: 0x0028CBF0
		private void EncodeList(IList value, bool forceTypeHint)
		{
			if (value.Count == 0)
			{
				this.builder.Append("[]");
				return;
			}
			this.AppendOpenBracket();
			bool firstItem = true;
			foreach (object value2 in value)
			{
				this.AppendComma(firstItem);
				this.EncodeValue(value2, forceTypeHint);
				firstItem = false;
			}
			this.AppendCloseBracket();
		}

		// Token: 0x060073E7 RID: 29671 RVA: 0x0028EA74 File Offset: 0x0028CC74
		private void EncodeArray(Array value, bool forceTypeHint)
		{
			if (value.Rank == 1)
			{
				this.EncodeList(value, forceTypeHint);
				return;
			}
			int[] indices = new int[value.Rank];
			this.EncodeArrayRank(value, 0, indices, forceTypeHint);
		}

		// Token: 0x060073E8 RID: 29672 RVA: 0x0028EAAC File Offset: 0x0028CCAC
		private void EncodeArrayRank(Array value, int rank, int[] indices, bool forceTypeHint)
		{
			this.AppendOpenBracket();
			int lowerBound = value.GetLowerBound(rank);
			int upperBound = value.GetUpperBound(rank);
			if (rank == value.Rank - 1)
			{
				for (int i = lowerBound; i <= upperBound; i++)
				{
					indices[rank] = i;
					this.AppendComma(i == lowerBound);
					this.EncodeValue(value.GetValue(indices), forceTypeHint);
				}
			}
			else
			{
				for (int j = lowerBound; j <= upperBound; j++)
				{
					indices[rank] = j;
					this.AppendComma(j == lowerBound);
					this.EncodeArrayRank(value, rank + 1, indices, forceTypeHint);
				}
			}
			this.AppendCloseBracket();
		}

		// Token: 0x060073E9 RID: 29673 RVA: 0x0028EB34 File Offset: 0x0028CD34
		private void EncodeString(string value)
		{
			this.builder.Append('"');
			char[] array = value.ToCharArray();
			int i = 0;
			while (i < array.Length)
			{
				char c = array[i];
				switch (c)
				{
				case '\b':
					this.builder.Append("\\b");
					break;
				case '\t':
					this.builder.Append("\\t");
					break;
				case '\n':
					this.builder.Append("\\n");
					break;
				case '\v':
					goto IL_DD;
				case '\f':
					this.builder.Append("\\f");
					break;
				case '\r':
					this.builder.Append("\\r");
					break;
				default:
					if (c != '"')
					{
						if (c != '\\')
						{
							goto IL_DD;
						}
						this.builder.Append("\\\\");
					}
					else
					{
						this.builder.Append("\\\"");
					}
					break;
				}
				IL_123:
				i++;
				continue;
				IL_DD:
				int num = Convert.ToInt32(c);
				if (num >= 32 && num <= 126)
				{
					this.builder.Append(c);
					goto IL_123;
				}
				this.builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
				goto IL_123;
			}
			this.builder.Append('"');
		}

		// Token: 0x060073EA RID: 29674 RVA: 0x0028EC80 File Offset: 0x0028CE80
		private void AppendIndent()
		{
			for (int i = 0; i < this.indent; i++)
			{
				this.builder.Append('\t');
			}
		}

		// Token: 0x060073EB RID: 29675 RVA: 0x0028ECAC File Offset: 0x0028CEAC
		private void AppendOpenBrace()
		{
			this.builder.Append('{');
			if (this.PrettyPrintEnabled)
			{
				this.builder.Append('\n');
				this.indent++;
			}
		}

		// Token: 0x060073EC RID: 29676 RVA: 0x0028ECE0 File Offset: 0x0028CEE0
		private void AppendCloseBrace()
		{
			if (this.PrettyPrintEnabled)
			{
				this.builder.Append('\n');
				this.indent--;
				this.AppendIndent();
			}
			this.builder.Append('}');
		}

		// Token: 0x060073ED RID: 29677 RVA: 0x0028ED1C File Offset: 0x0028CF1C
		private void AppendOpenBracket()
		{
			this.builder.Append('[');
			if (this.PrettyPrintEnabled)
			{
				this.builder.Append('\n');
				this.indent++;
			}
		}

		// Token: 0x060073EE RID: 29678 RVA: 0x0028ED50 File Offset: 0x0028CF50
		private void AppendCloseBracket()
		{
			if (this.PrettyPrintEnabled)
			{
				this.builder.Append('\n');
				this.indent--;
				this.AppendIndent();
			}
			this.builder.Append(']');
		}

		// Token: 0x060073EF RID: 29679 RVA: 0x0028ED8C File Offset: 0x0028CF8C
		private void AppendComma(bool firstItem)
		{
			if (!firstItem)
			{
				this.builder.Append(',');
				if (this.PrettyPrintEnabled)
				{
					this.builder.Append('\n');
				}
			}
			if (this.PrettyPrintEnabled)
			{
				this.AppendIndent();
			}
		}

		// Token: 0x060073F0 RID: 29680 RVA: 0x0028EDC4 File Offset: 0x0028CFC4
		private void AppendColon()
		{
			this.builder.Append(':');
			if (this.PrettyPrintEnabled)
			{
				this.builder.Append(' ');
			}
		}

		// Token: 0x04006DB6 RID: 28086
		private static readonly Type includeAttrType = typeof(Include);

		// Token: 0x04006DB7 RID: 28087
		private static readonly Type excludeAttrType = typeof(Exclude);

		// Token: 0x04006DB8 RID: 28088
		private static readonly Type typeHintAttrType = typeof(TypeHint);

		// Token: 0x04006DB9 RID: 28089
		private readonly StringBuilder builder;

		// Token: 0x04006DBA RID: 28090
		private readonly EncodeOptions options;

		// Token: 0x04006DBB RID: 28091
		private int indent;
	}
}
