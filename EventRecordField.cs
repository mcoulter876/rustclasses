using System;
using System.Buffers;
using System.IO;
using Cysharp.Text;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x0200163E RID: 5694
	public struct EventRecordField
	{
		// Token: 0x06007FAD RID: 32685 RVA: 0x002CFC1C File Offset: 0x002CDE1C
		public EventRecordField(string key1)
		{
			this.Key1 = key1;
			this.Key2 = null;
			this.String = null;
			this.Number = null;
			this.Float = null;
			this.Vector = null;
			this.Guid = null;
			this.IsObject = false;
			this.DateTime = default(DateTime);
			this.Bytes = null;
		}

		// Token: 0x06007FAE RID: 32686 RVA: 0x002CFC88 File Offset: 0x002CDE88
		public EventRecordField(string key1, string key2)
		{
			this.Key1 = key1;
			this.Key2 = key2;
			this.String = null;
			this.Number = null;
			this.Float = null;
			this.Vector = null;
			this.Guid = null;
			this.IsObject = false;
			this.DateTime = default(DateTime);
			this.Bytes = null;
		}

		// Token: 0x06007FAF RID: 32687 RVA: 0x002CFCF4 File Offset: 0x002CDEF4
		public unsafe void Serialize(ref Utf8ValueStringBuilder writer, AnalyticsDocumentMode format)
		{
			if (this.String != null)
			{
				if (this.IsObject)
				{
					writer.Append(this.String);
					return;
				}
				string @string = this.String;
				int length = this.String.Length;
				for (int i = 0; i < length; i++)
				{
					char c = @string[i];
					if (c == '\\' && format == AnalyticsDocumentMode.JSON)
					{
						writer.Append("\\\\");
					}
					else if (c == '"')
					{
						if (format == AnalyticsDocumentMode.JSON)
						{
							writer.Append("\\\"");
						}
						else
						{
							writer.Append("\"\"");
						}
					}
					else if (c == '\n')
					{
						writer.Append("\\n");
					}
					else if (c == '\r')
					{
						writer.Append("\\r");
					}
					else if (c == '\t')
					{
						writer.Append("\\t");
					}
					else
					{
						writer.Append(c);
					}
				}
				return;
			}
			else
			{
				if (this.Float != null)
				{
					Span<char> destination = new Span<char>(stackalloc byte[(UIntPtr)256], 128);
					int length2;
					this.Float.Value.TryFormat(destination, out length2, default(ReadOnlySpan<char>), null);
					writer.Append(destination.Slice(0, length2));
					return;
				}
				if (this.Number != null)
				{
					writer.Append(this.Number.Value);
					return;
				}
				if (this.Guid != null)
				{
					StandardFormat format2 = new StandardFormat('N', byte.MaxValue);
					writer.Append(this.Guid.Value, format2);
					return;
				}
				if (this.Vector != null)
				{
					Span<char> destination2 = new Span<char>(stackalloc byte[(UIntPtr)256], 128);
					Vector3 value = this.Vector.Value;
					int length3;
					value.x.TryFormat(destination2, out length3, default(ReadOnlySpan<char>), null);
					writer.Append(destination2.Slice(0, length3));
					writer.Append(',');
					value.y.TryFormat(destination2, out length3, default(ReadOnlySpan<char>), null);
					writer.Append(destination2.Slice(0, length3));
					writer.Append(',');
					value.z.TryFormat(destination2, out length3, default(ReadOnlySpan<char>), null);
					writer.Append(destination2.Slice(0, length3));
					return;
				}
				if (this.DateTime != default(DateTime))
				{
					writer.Append(this.DateTime, StandardFormats.DateTime_ISO);
					return;
				}
				if (this.Bytes != null)
				{
					Span<char> chars = new Span<char>(stackalloc byte[(UIntPtr)256], 128);
					int num = 64;
					byte[] buffer = this.Bytes.GetBuffer();
					int num2 = 0;
					while ((long)num2 < this.Bytes.Length)
					{
						int length4 = Mathf.Min(num, (int)this.Bytes.Length - num2);
						int length5;
						Convert.TryToBase64Chars(new Span<byte>(buffer, num2, length4), chars, out length5, Base64FormattingOptions.None);
						Span<char> span = chars.Slice(0, length5);
						writer.Append(span);
						num2 += num;
					}
				}
				return;
			}
		}

		// Token: 0x040079C6 RID: 31174
		public string Key1;

		// Token: 0x040079C7 RID: 31175
		public string Key2;

		// Token: 0x040079C8 RID: 31176
		public string String;

		// Token: 0x040079C9 RID: 31177
		public long? Number;

		// Token: 0x040079CA RID: 31178
		public double? Float;

		// Token: 0x040079CB RID: 31179
		public Vector3? Vector;

		// Token: 0x040079CC RID: 31180
		public Guid? Guid;

		// Token: 0x040079CD RID: 31181
		public DateTime DateTime;

		// Token: 0x040079CE RID: 31182
		public bool IsObject;

		// Token: 0x040079CF RID: 31183
		public MemoryStream Bytes;
	}
}
