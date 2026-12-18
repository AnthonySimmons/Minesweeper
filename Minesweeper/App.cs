using System;
using Xamarin.Forms;

namespace Minesweeper
{
	public class App : Application
	{
		public App ()
		{
			MainPage = Android.MineFieldFactory.GameGrid;
		}
	}
}

