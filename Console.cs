using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Facepunch;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001744 RID: 5956
	[ConsoleSystem.Factory("console")]
	public class Console : ConsoleSystem
	{
		// Token: 0x060089AF RID: 35247 RVA: 0x00312F18 File Offset: 0x00311118
		[ServerVar]
		[Help("Return the last x lines of the console. Default is 200")]
		public static IEnumerable<Facepunch.Output.Entry> tail(ConsoleSystem.Arg arg)
		{
			int @int = arg.GetInt(0, 200);
			int num = Facepunch.Output.HistoryOutput.Count - @int;
			if (num < 0)
			{
				num = 0;
			}
			return Facepunch.Output.HistoryOutput.Skip(num);
		}

		// Token: 0x060089B0 RID: 35248 RVA: 0x00312F50 File Offset: 0x00311150
		[Help("Search the console for a particular string")]
		[ServerVar]
		public static IEnumerable<Facepunch.Output.Entry> search(ConsoleSystem.Arg arg)
		{
			string search = arg.GetString(0, null);
			if (search == null)
			{
				return Enumerable.Empty<Facepunch.Output.Entry>();
			}
			return from x in Facepunch.Output.HistoryOutput
			where x.Message.Length < 4096 && x.Message.Contains(search, CompareOptions.IgnoreCase)
			select x;
		}
	}
}
