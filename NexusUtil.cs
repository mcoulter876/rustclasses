using System;
using System.Linq;
using Facepunch.Nexus.Models;
using UnityEngine;

// Token: 0x02000FCE RID: 4046
public static class NexusUtil
{
	// Token: 0x060069A7 RID: 27047 RVA: 0x002678D0 File Offset: 0x00265AD0
	public static bool TryParseFerrySchedule(string zone, string scheduleString, out string[] entries)
	{
		if (string.IsNullOrWhiteSpace(zone) || string.IsNullOrWhiteSpace(scheduleString))
		{
			entries = null;
			return false;
		}
		string[] array = scheduleString.Split(global::NexusUtil.ScheduleSeparators, StringSplitOptions.RemoveEmptyEntries);
		if (!array.Contains(zone, StringComparer.InvariantCultureIgnoreCase))
		{
			Array.Resize<string>(ref array, array.Length + 1);
			Array.Copy(array, 0, array, 1, array.Length - 1);
			array[0] = zone;
		}
		if (array.Length <= 1)
		{
			Debug.LogWarning("Ferry schedule for '" + zone + "' needs at least two zones in it: " + scheduleString);
			entries = null;
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
			string text = array[i];
			if (string.IsNullOrWhiteSpace(text))
			{
				Debug.LogWarning("Ferry schedule for '" + zone + "' has empty entries: " + scheduleString);
				entries = null;
				return false;
			}
			string b = (i == 0) ? array[array.Length - 1] : array[i - 1];
			if (string.Equals(text, b, StringComparison.InvariantCultureIgnoreCase))
			{
				Debug.LogWarning("Ferry schedule for '" + zone + "' has the same zone twice in a row: " + scheduleString);
				entries = null;
				return false;
			}
		}
		entries = array;
		return true;
	}

	// Token: 0x060069A8 RID: 27048 RVA: 0x002679C8 File Offset: 0x00265BC8
	public static string ConnectionProtocol(this NexusZoneDetails zone)
	{
		string text;
		if (zone == null || !zone.Variables.TryGetString("protocol", out text))
		{
			return "";
		}
		return text ?? "";
	}

	// Token: 0x060069A9 RID: 27049 RVA: 0x002679FC File Offset: 0x00265BFC
	public static bool IsStarterZone(this ZoneDetails zone)
	{
		return ((zone != null) ? zone.Variables : null).IsStarterZone();
	}

	// Token: 0x060069AA RID: 27050 RVA: 0x00267A10 File Offset: 0x00265C10
	public static bool IsStarterZone(this NexusZoneDetails zone)
	{
		return ((zone != null) ? zone.Variables : null).IsStarterZone();
	}

	// Token: 0x060069AB RID: 27051 RVA: 0x00267A24 File Offset: 0x00265C24
	private static bool IsStarterZone(this VariableDictionary variables)
	{
		string value;
		bool flag;
		return variables.TryGetString("starterZone", out value) && bool.TryParse(value, out flag) && flag;
	}

	// Token: 0x060069AC RID: 27052 RVA: 0x00267A50 File Offset: 0x00265C50
	public static bool TryGetString(this VariableDictionary variables, string key, out string value)
	{
		VariableData variableData;
		if (variables != null && variables.TryGetValue(key, out variableData) && variableData.Type == VariableType.String && !string.IsNullOrWhiteSpace(variableData.Value))
		{
			value = variableData.Value;
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x040059BE RID: 22974
	private static readonly char[] ScheduleSeparators = new char[]
	{
		','
	};
}
