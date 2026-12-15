//___________________________________________________________________________________________________________________________________________________
//LOCAL
using DEVICE_ROW	= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;
using DEVICE_COL	= CONTACTS.LOCAL.TERTIARY.DEVICE.Column.ST_TrailingDigits;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW
{
	//___________________________________________________________________________________________________________________________________________
	public class C5_TrailingDigits
	{
		private DEVICE_COL _TrailingDigits;
		private static string _NoValue = "no trail";

		//___________________________________________________________________________________________________________________________________________
		public C5_TrailingDigits( DEVICE_ROW device_row )
		{
			_TrailingDigits = device_row.TrailingDigits;
		}
		//___________________________________________________________________________________________________________________________________________
		public string Text
		{
			get { return _TrailingDigits.IsNotNull ? _TrailingDigits.AsIs : _NoValue; }
		}
	}
}
