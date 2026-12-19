using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MeloongCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageOtherLeft : MyPageLeft, IComponentConnector
{
	private bool IsLoad;

	private bool IsPageSwitched;

	public FormMain.PageSubType PageID;

	[CompilerGenerated]
	[AccessedThroughProperty("PanItem")]
	private StackPanel _PanItem;

	[CompilerGenerated]
	[AccessedThroughProperty("ItemHelp")]
	private MyListItem _ItemHelp;

	[CompilerGenerated]
	[AccessedThroughProperty("ItemAbout")]
	private MyListItem _ItemAbout;

	[CompilerGenerated]
	[AccessedThroughProperty("ItemTest")]
	private MyListItem _ItemTest;

	private void Hook_PanItem(StackPanel value)
	{
		_PanItem = value;
		
	}


	private void Hook_ItemHelp(MyListItem value)
	{
		IMyRadio.CheckEventHandler obj = [SpecialName] (object a0, ModBase.RouteEventArgs a1) =>
		{
			PageCheck((FrameworkElement)a0, a1);
		};
		MyListItem myListItem = _ItemHelp;
		if (myListItem != null)
		{
			myListItem.Check -= obj;
		}
		_ItemHelp = value;
		myListItem = _ItemHelp;
		if (myListItem != null)
		{
			myListItem.Check += obj;
		}
		
	}


	private void Hook_ItemAbout(MyListItem value)
	{
		IMyRadio.CheckEventHandler obj = [SpecialName] (object a0, ModBase.RouteEventArgs a1) =>
		{
			PageCheck((FrameworkElement)a0, a1);
		};
		MyListItem myListItem = _ItemAbout;
		if (myListItem != null)
		{
			myListItem.Check -= obj;
		}
		_ItemAbout = value;
		myListItem = _ItemAbout;
		if (myListItem != null)
		{
			myListItem.Check += obj;
		}
		
	}


	private void Hook_ItemTest(MyListItem value)
	{
		IMyRadio.CheckEventHandler obj = [SpecialName] (object a0, ModBase.RouteEventArgs a1) =>
		{
			PageCheck((FrameworkElement)a0, a1);
		};
		MyListItem myListItem = _ItemTest;
		if (myListItem != null)
		{
			myListItem.Check -= obj;
		}
		_ItemTest = value;
		myListItem = _ItemTest;
		if (myListItem != null)
		{
			myListItem.Check += obj;
		}
		
	}



	private void PageOtherLeft_Loaded(object sender, RoutedEventArgs e)
	{
		bool flag = false;
		if (ItemHelp.Checked && Settings.Get<bool>("UiHiddenOtherHelp"))
		{
			flag = true;
		}
		if (ItemAbout.Checked && Settings.Get<bool>("UiHiddenOtherAbout"))
		{
			flag = true;
		}
		if (ItemTest.Checked && Settings.Get<bool>("UiHiddenOtherTest"))
		{
			flag = true;
		}
		if (PageSetupUI.HiddenForceShow)
		{
			flag = false;
		}
		if (IsLoad && !flag)
		{
			return;
		}
		IsLoad = true;
		PageSetupUI.HiddenRefresh();
		if (!IsPageSwitched)
		{
			if (!Settings.Get<bool>("UiHiddenOtherHelp"))
			{
				ItemHelp.SetChecked(value: true, user: false, anime: false);
			}
			else if (!Settings.Get<bool>("UiHiddenOtherAbout"))
			{
				ItemAbout.SetChecked(value: true, user: false, anime: false);
			}
			else
			{
				ItemTest.SetChecked(value: true, user: false, anime: false);
			}
		}
	}

	private void PageOtherLeft_Unloaded(object sender, RoutedEventArgs e)
	{
		IsPageSwitched = false;
	}

	public PageOtherLeft()
	{
		Loaded += PageOtherLeft_Loaded;
		Unloaded += PageOtherLeft_Unloaded;
		IsLoad = false;
		IsPageSwitched = false;
		InitializeComponent();
			Hook_PanItem(PanItem);
			Hook_ItemHelp(ItemHelp);
			Hook_ItemAbout(ItemAbout);
			Hook_ItemTest(ItemTest);
		if (!Settings.Get<bool>("UiHiddenOtherHelp"))
		{
			PageID = FormMain.PageSubType.Default;
		}
		else if (!Settings.Get<bool>("UiHiddenOtherAbout"))
		{
			PageID = FormMain.PageSubType.SetupLink;
		}
		else
		{
			PageID = FormMain.PageSubType.DownloadMod;
		}
	}

	private void PageCheck(FrameworkElement sender, ModBase.RouteEventArgs e)
	{
		if (sender.Tag != null)
		{
			PageChange((FormMain.PageSubType)checked((int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(sender.Tag)))));
		}
	}

	public object PageGet(FormMain.PageSubType ID = (FormMain.PageSubType)(-1))
	{
		if (ID == (FormMain.PageSubType)(-1))
		{
			ID = PageID;
		}
		switch (ID)
		{
		case FormMain.PageSubType.Default:
			if (ModMain.FrmOtherHelp == null)
			{
				ModMain.FrmOtherHelp = new PageOtherHelp();
			}
			return ModMain.FrmOtherHelp;
		case FormMain.PageSubType.SetupLink:
			if (ModMain.FrmOtherAbout == null)
			{
				ModMain.FrmOtherAbout = new PageOtherAbout();
			}
			return ModMain.FrmOtherAbout;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmOtherTest == null)
			{
				ModMain.FrmOtherTest = new PageOtherTest();
			}
			return ModMain.FrmOtherTest;
		default:
			throw new Exception("未知的更多子页面种类：" + Conversions.ToString((int)ID));
		}
	}

	public void PageChange(FormMain.PageSubType ID)
	{
		if (PageID == ID)
		{
			return;
		}
		checked
		{
			ModAnimation.AniControlEnabled++;
			IsPageSwitched = true;
			try
			{
				PageChangeRun((MyPageRight)PageGet(ID));
				PageID = ID;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"切换分页面失败（ID {ID}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherLeft.xaml.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModAnimation.AniControlEnabled--;
			}
		}
	}

	private static void PageChangeRun(MyPageRight Target)
	{
		ModAnimation.AniStop("FrmMain PageChangeRight");
		if (Target.Parent != null)
		{
			Target.SetValue(ContentPresenter.ContentProperty, null);
		}
		ModMain.FrmMain.PageRight = Target;
		((MyPageRight)ModMain.FrmMain.PanMainRight.Child).PageOnExit();
		ModAnimation.AniStart(new ModAnimation.AniData[2]
		{
			ModAnimation.AaCode([SpecialName] () =>
			{
				((MyPageRight)ModMain.FrmMain.PanMainRight.Child).PageOnForceExit();
				ModMain.FrmMain.PanMainRight.Child = ModMain.FrmMain.PageRight;
				ModMain.FrmMain.PageRight.Opacity = 0.0;
			}, 130),
			ModAnimation.AaCode([SpecialName] () =>
			{
				ModMain.FrmMain.PageRight.Opacity = 1.0;
				ModMain.FrmMain.PageRight.PageOnEnter();
			}, 30, After: true)
		}, "PageLeft PageChange");
	}

	public void Refresh(object sender, EventArgs e)
	{
		if (ModBase.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Tag", new object[0], null, null, null))) == 0.0)
		{
			RefreshHelp();
			ItemHelp.Checked = true;
		}
		ModMain.Hint("正在刷新……", ModMain.HintType.Blue, Log: false);
	}

	public static void RefreshHelp()
	{
		Settings.Set("SystemHelpVersion", 0);
		ModMain.FrmOtherHelp.PageLoaderRestart();
		ModMain.FrmOtherHelp.SearchBox.Text = "";
	}

}
