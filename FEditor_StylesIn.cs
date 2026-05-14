using System;
using UnityEngine;

namespace FIMSpace.FEditor
{
	// Token: 0x0200166F RID: 5743
	public class FEditor_StylesIn
	{
		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600812F RID: 33071 RVA: 0x002D9E60 File Offset: 0x002D8060
		public static GUIStyle GrayBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(128, 128, 127, 76));
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06008130 RID: 33072 RVA: 0x002D9E80 File Offset: 0x002D8080
		public static GUIStyle LGrayBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(128, 128, 127, 36));
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06008131 RID: 33073 RVA: 0x002D9EA0 File Offset: 0x002D80A0
		public static GUIStyle LBlueBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 128, byte.MaxValue, 12));
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06008132 RID: 33074 RVA: 0x002D9EC0 File Offset: 0x002D80C0
		public static GUIStyle LNavy
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(167, 228, 243, 44));
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06008133 RID: 33075 RVA: 0x002D9EE4 File Offset: 0x002D80E4
		public static GUIStyle Emerald
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 200, 100, 44));
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06008134 RID: 33076 RVA: 0x002D9F00 File Offset: 0x002D8100
		public static GUIStyle GreenBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 225, 86, 45));
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06008135 RID: 33077 RVA: 0x002D9F1C File Offset: 0x002D811C
		public static GUIStyle BlueBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(0, 128, byte.MaxValue, 76));
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06008136 RID: 33078 RVA: 0x002D9F3C File Offset: 0x002D813C
		public static GUIStyle RedBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(225, 72, 72, 45));
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06008137 RID: 33079 RVA: 0x002D9F58 File Offset: 0x002D8158
		public static GUIStyle YellowBackground
		{
			get
			{
				return FEditor_StylesIn.Style(new Color32(225, 244, 11, 45));
			}
		}

		// Token: 0x06008138 RID: 33080 RVA: 0x002D9F78 File Offset: 0x002D8178
		public static GUIStyle Style(Color bgColor)
		{
			GUIStyle guistyle = new GUIStyle(GUI.skin.box);
			Color[] pixels = new Color[]
			{
				bgColor
			};
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixels(pixels);
			texture2D.Apply();
			guistyle.normal.background = texture2D;
			return guistyle;
		}

		// Token: 0x06008139 RID: 33081 RVA: 0x002D9FC8 File Offset: 0x002D81C8
		public static void DrawUILine(Color color, int thickness = 2, int padding = 10)
		{
		}
	}
}
