using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facepunch.GUI
{
	// Token: 0x02001609 RID: 5641
	internal class TabbedPanel
	{
		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06007DCC RID: 32204 RVA: 0x002C5584 File Offset: 0x002C3784
		public TabbedPanel.Tab selectedTab
		{
			get
			{
				return this.tabs[this.selectedTabID];
			}
		}

		// Token: 0x06007DCD RID: 32205 RVA: 0x002C5598 File Offset: 0x002C3798
		public void Add(TabbedPanel.Tab tab)
		{
			this.tabs.Add(tab);
		}

		// Token: 0x06007DCE RID: 32206 RVA: 0x002C55A8 File Offset: 0x002C37A8
		internal void DrawVertical(float width)
		{
			GUILayout.BeginVertical(new GUILayoutOption[]
			{
				GUILayout.Width(width),
				GUILayout.ExpandHeight(true)
			});
			for (int i = 0; i < this.tabs.Count; i++)
			{
				if (GUILayout.Toggle(this.selectedTabID == i, this.tabs[i].name, new GUIStyle("devtab"), Array.Empty<GUILayoutOption>()))
				{
					this.selectedTabID = i;
				}
			}
			if (GUILayout.Toggle(false, "", new GUIStyle("devtab"), new GUILayoutOption[]
			{
				GUILayout.ExpandHeight(true)
			}))
			{
				this.selectedTabID = -1;
			}
			GUILayout.EndVertical();
		}

		// Token: 0x06007DCF RID: 32207 RVA: 0x002C565C File Offset: 0x002C385C
		internal void DrawContents()
		{
			if (this.selectedTabID < 0)
			{
				return;
			}
			TabbedPanel.Tab selectedTab = this.selectedTab;
			GUILayout.BeginVertical(new GUIStyle("devtabcontents"), new GUILayoutOption[]
			{
				GUILayout.ExpandHeight(true),
				GUILayout.ExpandWidth(true)
			});
			if (selectedTab.drawFunc != null)
			{
				selectedTab.drawFunc();
			}
			GUILayout.EndVertical();
		}

		// Token: 0x0400784E RID: 30798
		private int selectedTabID;

		// Token: 0x0400784F RID: 30799
		private List<TabbedPanel.Tab> tabs = new List<TabbedPanel.Tab>();

		// Token: 0x0200160A RID: 5642
		public struct Tab
		{
			// Token: 0x04007850 RID: 30800
			public string name;

			// Token: 0x04007851 RID: 30801
			public Action drawFunc;
		}
	}
}
