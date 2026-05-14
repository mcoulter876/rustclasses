using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020007A9 RID: 1961
public static class TelephoneManager
{
	// Token: 0x060045D0 RID: 17872 RVA: 0x0019DD18 File Offset: 0x0019BF18
	public static int GetUnusedTelephoneNumber()
	{
		int num = UnityEngine.Random.Range(10000000, 99990000);
		int num2 = 0;
		int num3 = 1000;
		while (global::TelephoneManager.allTelephones.ContainsKey(num) && num2 < num3)
		{
			num2++;
			num = UnityEngine.Random.Range(10000000, 99990000);
		}
		if (num2 == num3)
		{
			num = global::TelephoneManager.maxAssignedPhoneNumber + 1;
		}
		global::TelephoneManager.maxAssignedPhoneNumber = Mathf.Max(global::TelephoneManager.maxAssignedPhoneNumber, num);
		return num;
	}

	// Token: 0x060045D1 RID: 17873 RVA: 0x0019DD84 File Offset: 0x0019BF84
	public static void RegisterTelephone(global::PhoneController t, bool checkPhoneNumber = false)
	{
		if (checkPhoneNumber && global::TelephoneManager.allTelephones.ContainsKey(t.PhoneNumber) && global::TelephoneManager.allTelephones[t.PhoneNumber] != t)
		{
			t.PhoneNumber = global::TelephoneManager.GetUnusedTelephoneNumber();
		}
		if (!global::TelephoneManager.allTelephones.ContainsKey(t.PhoneNumber) && t.PhoneNumber != 0)
		{
			global::TelephoneManager.allTelephones.Add(t.PhoneNumber, t);
			global::TelephoneManager.maxAssignedPhoneNumber = Mathf.Max(global::TelephoneManager.maxAssignedPhoneNumber, t.PhoneNumber);
		}
	}

	// Token: 0x060045D2 RID: 17874 RVA: 0x0019DE0C File Offset: 0x0019C00C
	public static void DeregisterTelephone(global::PhoneController t)
	{
		global::TelephoneManager.allTelephones.Remove(t.PhoneNumber);
	}

	// Token: 0x060045D3 RID: 17875 RVA: 0x0019DE20 File Offset: 0x0019C020
	public static global::PhoneController GetTelephone(int number)
	{
		return global::TelephoneManager.allTelephones.GetValueOrDefault(number);
	}

	// Token: 0x060045D4 RID: 17876 RVA: 0x0019DE30 File Offset: 0x0019C030
	public static global::PhoneController GetRandomTelephone(int ignoreNumber)
	{
		foreach (KeyValuePair<int, global::PhoneController> keyValuePair in global::TelephoneManager.allTelephones)
		{
			if (keyValuePair.Value.PhoneNumber != ignoreNumber)
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x060045D5 RID: 17877 RVA: 0x0019DE98 File Offset: 0x0019C098
	public static int GetCurrentActiveCalls()
	{
		int num = 0;
		foreach (KeyValuePair<int, global::PhoneController> keyValuePair in global::TelephoneManager.allTelephones)
		{
			if (keyValuePair.Value.serverState != global::Telephone.CallState.Idle)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return 0;
		}
		return num / 2;
	}

	// Token: 0x060045D6 RID: 17878 RVA: 0x0019DF00 File Offset: 0x0019C100
	public static void GetPhoneDirectory(int ignoreNumber, int page, int perPage, PhoneDirectory directory)
	{
		global::TelephoneManager.<>c__DisplayClass12_0 CS$<>8__locals1;
		CS$<>8__locals1.ignoreNumber = ignoreNumber;
		CS$<>8__locals1.directory = directory;
		CS$<>8__locals1.perPage = perPage;
		CS$<>8__locals1.directory.entries = Pool.Get<List<PhoneDirectory.DirectoryEntry>>();
		CS$<>8__locals1.startIndex = page * CS$<>8__locals1.perPage;
		CS$<>8__locals1.count = 0;
		if (global::TelephoneManager.<GetPhoneDirectory>g__AddPhonesToDirectory|12_0(true, ref CS$<>8__locals1))
		{
			return;
		}
		if (global::TelephoneManager.<GetPhoneDirectory>g__AddPhonesToDirectory|12_0(false, ref CS$<>8__locals1))
		{
			return;
		}
		CS$<>8__locals1.directory.atEnd = true;
	}

	// Token: 0x060045D7 RID: 17879 RVA: 0x0019DF70 File Offset: 0x0019C170
	[ServerVar]
	public static void PrintAllPhones(ConsoleSystem.Arg arg)
	{
		using (TextTable textTable = Pool.Get<TextTable>())
		{
			textTable.AddColumns(new string[]
			{
				"Number",
				"Name",
				"Position"
			});
			foreach (KeyValuePair<int, global::PhoneController> keyValuePair in global::TelephoneManager.allTelephones)
			{
				Vector3 position = keyValuePair.Value.transform.position;
				textTable.AddRow(new string[]
				{
					keyValuePair.Key.ToString(),
					keyValuePair.Value.GetDirectoryName(),
					string.Format("{0} {1} {2}", position.x, position.y, position.z)
				});
			}
			arg.ReplyWith(textTable.ToString());
		}
	}

	// Token: 0x060045D9 RID: 17881 RVA: 0x0019E09C File Offset: 0x0019C29C
	[CompilerGenerated]
	internal static bool <GetPhoneDirectory>g__AddPhonesToDirectory|12_0(bool playerOnly, ref global::TelephoneManager.<>c__DisplayClass12_0 A_1)
	{
		foreach (KeyValuePair<int, global::PhoneController> keyValuePair in global::TelephoneManager.allTelephones)
		{
			if (keyValuePair.Key != A_1.ignoreNumber && !string.IsNullOrEmpty(keyValuePair.Value.PhoneName) && (!playerOnly || keyValuePair.Value.CanModifyPhoneName) && (playerOnly || !keyValuePair.Value.CanModifyPhoneName))
			{
				int count = A_1.count;
				A_1.count = count + 1;
				if (A_1.count >= A_1.startIndex)
				{
					PhoneDirectory.DirectoryEntry directoryEntry = Pool.Get<PhoneDirectory.DirectoryEntry>();
					directoryEntry.phoneName = keyValuePair.Value.GetDirectoryName();
					directoryEntry.phoneNumber = keyValuePair.Value.PhoneNumber;
					A_1.directory.entries.Add(directoryEntry);
					if (A_1.directory.entries.Count >= A_1.perPage)
					{
						A_1.directory.atEnd = false;
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x040032E3 RID: 13027
	public const int MaxPhoneNumber = 99990000;

	// Token: 0x040032E4 RID: 13028
	public const int MinPhoneNumber = 10000000;

	// Token: 0x040032E5 RID: 13029
	[ServerVar]
	public static int MaxConcurrentCalls = 10;

	// Token: 0x040032E6 RID: 13030
	[ServerVar]
	public static int MaxCallLength = 120;

	// Token: 0x040032E7 RID: 13031
	public static Dictionary<int, global::PhoneController> allTelephones = new Dictionary<int, global::PhoneController>();

	// Token: 0x040032E8 RID: 13032
	public static int maxAssignedPhoneNumber = 99990000;
}
