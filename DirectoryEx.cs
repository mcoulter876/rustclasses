using System;
using System.IO;
using System.Threading;

// Token: 0x02001288 RID: 4744
public static class DirectoryEx
{
	// Token: 0x06006F0A RID: 28426 RVA: 0x00276568 File Offset: 0x00274768
	public static void Backup(DirectoryInfo parent, params string[] names)
	{
		for (int i = 0; i < names.Length; i++)
		{
			names[i] = Path.Combine(parent.FullName, names[i]);
		}
		global::DirectoryEx.Backup(names);
	}

	// Token: 0x06006F0B RID: 28427 RVA: 0x0027659C File Offset: 0x0027479C
	public static bool MoveToSafe(this DirectoryInfo parent, string target, int retries = 10)
	{
		for (int i = 0; i < retries; i++)
		{
			try
			{
				parent.MoveTo(target);
			}
			catch (Exception)
			{
				Thread.Sleep(5);
				goto IL_19;
			}
			return true;
			IL_19:;
		}
		return false;
	}

	// Token: 0x06006F0C RID: 28428 RVA: 0x002765DC File Offset: 0x002747DC
	public static void Backup(params string[] names)
	{
		for (int i = names.Length - 2; i >= 0; i--)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(names[i]);
			DirectoryInfo directoryInfo2 = new DirectoryInfo(names[i + 1]);
			if (directoryInfo.Exists)
			{
				if (directoryInfo2.Exists)
				{
					double totalHours = (DateTime.Now - directoryInfo2.LastWriteTime).TotalHours;
					int num = (i == 0) ? 0 : (1 << i - 1);
					if (totalHours >= (double)num)
					{
						directoryInfo2.Delete(true);
						directoryInfo.MoveToSafe(directoryInfo2.FullName, 10);
					}
				}
				else
				{
					if (!directoryInfo2.Parent.Exists)
					{
						directoryInfo2.Parent.Create();
					}
					directoryInfo.MoveToSafe(directoryInfo2.FullName, 10);
				}
			}
		}
	}

	// Token: 0x06006F0D RID: 28429 RVA: 0x00276690 File Offset: 0x00274890
	public static void CopyAll(string sourceDirectory, string targetDirectory)
	{
		DirectoryInfo source = new DirectoryInfo(sourceDirectory);
		DirectoryInfo target = new DirectoryInfo(targetDirectory);
		global::DirectoryEx.CopyAll(source, target);
	}

	// Token: 0x06006F0E RID: 28430 RVA: 0x002766B0 File Offset: 0x002748B0
	public static void CopyAll(DirectoryInfo source, DirectoryInfo target)
	{
		if (source.FullName.ToLower() == target.FullName.ToLower())
		{
			return;
		}
		if (!source.Exists)
		{
			return;
		}
		if (!target.Exists)
		{
			target.Create();
		}
		foreach (FileInfo fileInfo in source.GetFiles())
		{
			FileInfo fileInfo2 = new FileInfo(Path.Combine(target.FullName, fileInfo.Name));
			fileInfo.CopyTo(fileInfo2.FullName, true);
			try
			{
				fileInfo2.CreationTime = fileInfo.CreationTime;
				fileInfo2.LastAccessTime = fileInfo.LastAccessTime;
				fileInfo2.LastWriteTime = fileInfo.LastWriteTime;
			}
			catch (IOException)
			{
			}
		}
		foreach (DirectoryInfo directoryInfo in source.GetDirectories())
		{
			DirectoryInfo directoryInfo2 = target.CreateSubdirectory(directoryInfo.Name);
			global::DirectoryEx.CopyAll(directoryInfo, directoryInfo2);
			try
			{
				directoryInfo2.CreationTime = directoryInfo.CreationTime;
				directoryInfo2.LastAccessTime = directoryInfo.LastAccessTime;
				directoryInfo2.LastWriteTime = directoryInfo.LastWriteTime;
			}
			catch (IOException)
			{
			}
		}
	}
}
