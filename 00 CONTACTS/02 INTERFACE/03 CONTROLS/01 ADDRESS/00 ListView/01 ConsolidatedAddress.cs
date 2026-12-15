//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using XADDRESS_ROW	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
//INTERFACE
using LVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C6_PkCountry;
using NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.C9_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public class ConsolidatedAddress : LVW_CONTROL
	{
		private PK_ADDRESS _PkAddress;
		private STREET _Street;
		private CITY _City;
		private METRO _Metro;
		private POSTAL _Postal;
		private EXTENSIONS _Extensions;
		private PK_NATION _PkNation;
		private NATION _Country;
		private ISOCODES _IsoCodes;
		private NOTES _Notes;

		//___________________________________________________________________________________________________________________________________________
		public ConsolidatedAddress( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				XADDRESS_ROW xaddress_row = ( XADDRESS_ROW )base_row;
				ADDRESS_ROW address_row = xaddress_row.AttachedAddress;

				ConstructColumns( address_row );
				base.SetRootItem( _PkAddress.Text, address_row );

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
		private void ConstructColumns( ADDRESS_ROW address_row )
		{
			_PkAddress	= new PK_ADDRESS( address_row );
			_Street		= new STREET( address_row );
			_City		= new CITY( address_row );
			_Metro		= new METRO( address_row );
			_Postal		= new POSTAL( address_row );
			_Extensions	= new EXTENSIONS( address_row );
			_PkNation	= new PK_NATION( address_row );
			_Country	= new NATION( address_row );
			_IsoCodes	= new ISOCODES( address_row );
			_Notes		= new NOTES( address_row );
		}
		//___________________________________________________________________________________________________________________________________________
		private string LinearText
		{
			get
			{
				string s =
					$"{_Street.Text} " +
					$"{_City.Text} " +
					$"{_Metro.Text} " +
					$"{_Postal.Text} " +
					$"{_Extensions.Text} " +
					$"{_Country.Text}";
				//+
				//	$"(PK Address = {_PkAddress.Text} " +
				//	$"PK Nation = {_PkNation.Text})";

				return s;
			}
		}
	}
}
