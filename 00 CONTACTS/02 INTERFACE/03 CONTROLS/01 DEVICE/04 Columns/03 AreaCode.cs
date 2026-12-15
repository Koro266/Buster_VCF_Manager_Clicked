//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using PRESET		= CONTACTS.GLOBAL.VALUES.CONSTANT.Preset;
//LOCAL
using DEVICE_ROW	= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;
using DEVICE_SHORT	= CONTACTS.LOCAL.TERTIARY.DEVICE.Column.ST_ShortAreaCode;
using DEVICE_LONG	= CONTACTS.LOCAL.TERTIARY.DEVICE.Column.ST_LongAreaCode;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW
{
	//___________________________________________________________________________________________________________________________________________
	public class C3_AreaCode
	{
		private DEVICE_SHORT _ShortAreaCode;
		private DEVICE_LONG _LongAreaCode;
		private static string _Rule = "#0, #1";

		//___________________________________________________________________________________________________________________________________________
		public C3_AreaCode( DEVICE_ROW device_row )
		{
			_ShortAreaCode = device_row.ShortAreaCode;
			_LongAreaCode = device_row.LongAreaCode;
		}
		//___________________________________________________________________________________________________________________________________________
		public string Text
		{
			get 
			{
				string s = _Rule;

				s = s.Replace( PRESET.S0, _ShortAreaCode.AsIs );
				s = s.Replace( PRESET.S1, _LongAreaCode.AsIs );

				return s; 
			}
		}
	}
}
