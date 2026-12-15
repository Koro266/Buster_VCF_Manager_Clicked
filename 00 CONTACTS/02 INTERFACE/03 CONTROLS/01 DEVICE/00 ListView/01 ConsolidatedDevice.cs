//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using DEVICE_ROW		= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;
using XDEVICE_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Row;
//INTERFACE
using LVW_CONTROL		= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_DEVICE			= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C0_PkDevice;
using DIAL_NUMBER		= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C1_DialNumber;
using COUNTRY			= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C2_Country;
using AREA_CODE			= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C3_AreaCode;
using LEADING_DIGITS	= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C4_LeadingDigits;
using TRAILING_DIGITS	= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C5_TrailingDigits;
using LOCATION			= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C6_Location;
using TYPE				= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C7_Type;
using NOTES				= CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW.C8_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public class ConsolidatedDevice : LVW_CONTROL
	{
		private PK_DEVICE _PkDevice;
		private DIAL_NUMBER _Number;
		private COUNTRY _Country;
		private AREA_CODE _AreaCode;
		private LEADING_DIGITS _LeadingDigits;
		private TRAILING_DIGITS _TrailingDigits;
		private LOCATION _Location;
		private TYPE _Type;
		private NOTES _Notes;

		//___________________________________________________________________________________________________________________________________________
		public ConsolidatedDevice( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				XDEVICE_ROW xdevice_row = ( XDEVICE_ROW )base_row;
				DEVICE_ROW address_row = xdevice_row.AttachedAddress;

				ConstructColumns( address_row );
				base.SetRootItem( _PkDevice.Text, address_row );

				DisplayAddressRow();
				base.AddListViewItem();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddressRow()
		{
			NextSubItem = LinearText;
		}
		//___________________________________________________________________________________________________________________________________________
		public void ConstructColumns( DEVICE_ROW device_row )
		{
			_PkDevice = new PK_DEVICE( device_row );
			_Number = new DIAL_NUMBER( device_row );
			_Country = new COUNTRY( device_row );
			_AreaCode = new AREA_CODE( device_row );
			_LeadingDigits = new LEADING_DIGITS( device_row );
			_TrailingDigits = new TRAILING_DIGITS( device_row );
			_Location = new LOCATION( device_row );
			_Type = new TYPE( device_row );
			_Notes = new NOTES( device_row );
		}
		//___________________________________________________________________________________________________________________________________________
		private string LinearText
		{
			get
			{
				string s =
					$"{_Number.Text} " +
					$"{_AreaCode.Text} " +
					$"{_LeadingDigits.Text} " +
					$"{_TrailingDigits.Text} " +
					$"{_Location.Text} " +
					$"{_Type.Text}" +
					$"{_Notes.Text}";
				//+
				//	$"(PK Address = {_PkAddress.Text} " +
				//	$"PK Nation = {_PkNation.Text})";

				return s;
			}
		}
	}
}
