using System;
using System.Diagnostics;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x0200166E RID: 5742
	public static class FEditor_OneShotLog
	{
		// Token: 0x0600812D RID: 33069 RVA: 0x002D9CD8 File Offset: 0x002D7ED8
		public static bool CanDrawLog(string id, int delayToNextCallInSeconds = 2147483647, int callLimitBeforeTimeMove = 1, int logSeparation = 0)
		{
			int id2 = Process.GetCurrentProcess().Id;
			if (PlayerPrefs.GetInt(id + "s", 0) != id2)
			{
				PlayerPrefs.SetInt(id + "s", id2);
				PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
				PlayerPrefs.SetInt(id + "counter", 0);
				PlayerPrefs.SetInt(id + "sep", logSeparation);
				if (delayToNextCallInSeconds == 2147483647)
				{
					return true;
				}
			}
			else if (delayToNextCallInSeconds == 2147483647)
			{
				return false;
			}
			string @string = PlayerPrefs.GetString(id + "acc");
			int num = PlayerPrefs.GetInt(id + "counter");
			int num2 = PlayerPrefs.GetInt(id + "sep");
			long dateData;
			if (long.TryParse(@string, out dateData))
			{
				DateTime value = DateTime.FromBinary(dateData);
				if (DateTime.Now.Subtract(value).TotalSeconds > (double)delayToNextCallInSeconds)
				{
					PlayerPrefs.SetInt(id + "counter", 0);
					num = 0;
					PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
				}
				num2++;
				PlayerPrefs.SetInt(id + "sep", num2);
				if (num2 >= logSeparation)
				{
					num2 = 0;
					PlayerPrefs.SetInt(id + "sep", num2);
					num++;
					PlayerPrefs.SetInt(id + "counter", num);
					if (num - 1 < callLimitBeforeTimeMove)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600812E RID: 33070 RVA: 0x002D9E5C File Offset: 0x002D805C
		public static bool EditorCanDrawLog(string id, int delayToNextCallInSeconds = 2147483647, int callLimitBeforeTimeMove = 1, int logSeparation = 0)
		{
			return false;
		}
	}
}
