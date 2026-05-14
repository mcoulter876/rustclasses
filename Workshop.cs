using System;
using Facepunch;

namespace ConVar
{
	// Token: 0x020017D5 RID: 6101
	[ConsoleSystem.Factory("workshop")]
	public class Workshop : ConsoleSystem
	{
		// Token: 0x06008E29 RID: 36393 RVA: 0x003294B0 File Offset: 0x003276B0
		[ServerVar]
		public static void print_approved_skins(ConsoleSystem.Arg arg)
		{
			if (!PlatformService.Instance.IsValid)
			{
				return;
			}
			if (PlatformService.Instance.ItemDefinitions == null)
			{
				return;
			}
			bool flag = arg.HasArg("--json", false);
			using (TextTable textTable = Pool.Get<TextTable>())
			{
				textTable.ShouldPadColumns = !flag;
				textTable.AddColumn("name");
				textTable.AddColumn("itemshortname");
				textTable.AddColumn("workshopid");
				textTable.AddColumn("workshopdownload");
				foreach (IPlayerItemDefinition playerItemDefinition in PlatformService.Instance.ItemDefinitions)
				{
					string name = playerItemDefinition.Name;
					string itemShortName = playerItemDefinition.ItemShortName;
					string text = playerItemDefinition.WorkshopId.ToString();
					string text2 = playerItemDefinition.WorkshopDownload.ToString();
					textTable.AddRow(new string[]
					{
						name,
						itemShortName,
						text,
						text2
					});
				}
				arg.ReplyWith(flag ? textTable.ToJson(true) : textTable.ToString());
			}
		}
	}
}
