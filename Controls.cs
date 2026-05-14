using System;
using UnityEngine;

namespace Facepunch.GUI
{
	// Token: 0x02001608 RID: 5640
	public static class Controls
	{
		// Token: 0x06007DC6 RID: 32198 RVA: 0x002C53FC File Offset: 0x002C35FC
		public static float FloatSlider(string strLabel, float value, float low, float high, string format = "0.00")
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(strLabel, new GUILayoutOption[]
			{
				GUILayout.Width(Controls.labelWidth)
			});
			float value2 = float.Parse(GUILayout.TextField(value.ToString(format), new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true)
			}));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			float result = GUILayout.HorizontalSlider(value2, low, high, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			return result;
		}

		// Token: 0x06007DC7 RID: 32199 RVA: 0x002C5470 File Offset: 0x002C3670
		public static int IntSlider(string strLabel, int value, int low, int high, string format = "0")
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(strLabel, new GUILayoutOption[]
			{
				GUILayout.Width(Controls.labelWidth)
			});
			float num = (float)int.Parse(GUILayout.TextField(value.ToString(format), new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(true)
			}));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			int result = (int)GUILayout.HorizontalSlider(num, (float)low, (float)high, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			return result;
		}

		// Token: 0x06007DC8 RID: 32200 RVA: 0x002C54E8 File Offset: 0x002C36E8
		public static string TextArea(string strName, string value)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(strName, new GUILayoutOption[]
			{
				GUILayout.Width(Controls.labelWidth)
			});
			string result = GUILayout.TextArea(value, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			return result;
		}

		// Token: 0x06007DC9 RID: 32201 RVA: 0x002C5520 File Offset: 0x002C3720
		public static bool Checkbox(string strName, bool value)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(strName, new GUILayoutOption[]
			{
				GUILayout.Width(Controls.labelWidth)
			});
			bool result = GUILayout.Toggle(value, "", Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			return result;
		}

		// Token: 0x06007DCA RID: 32202 RVA: 0x002C555C File Offset: 0x002C375C
		public static bool Button(string strName)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			bool result = GUILayout.Button(strName, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			return result;
		}

		// Token: 0x0400784D RID: 30797
		public static float labelWidth = 100f;
	}
}
