//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using LVW_ITEM		= System.Windows.Forms.ListViewItem;
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//INTERFACE
using LVW_CONTROL	= CONTACTS.INTERFACE.CONTROLS.ListViewControl;
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col6_PkCountry;
using NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW.Col9_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.HORIZONTAL.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class ListViewAddress : LVW_CONTROL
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
		public ListViewAddress( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddresses( Dictionary<int, BASE_ROW> base_rows )
		{
			int item_index = 0;
			base.InitialiseControl();

			foreach ( KeyValuePair<int, BASE_ROW> row in base_rows )
			{
				ConstructColumns( ( ADDRESS_ROW )row.Value );

				LVW_ITEM lvw_item = base.SetRootItem( _PkAddress.ItemText, row );
				//lvw_item.Tag = address_row;

				DisplayAddressRow();
				base.SubItemIndex = ++item_index;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayAddressRow()
		{
			AddSubItem = _Street.SubItemText;
			AddSubItem = _City.SubItemText;
			AddSubItem = _Metro.SubItemText;
			AddSubItem = _Postal.SubItemText;
			AddSubItem = _Extensions.SubItemText;
			AddSubItem = _PkNation.SubItemText;
			AddSubItem = _Country.SubItemText;
			AddSubItem = _IsoCodes.SubItemText;
			AddSubItem = _Notes.SubItemText;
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
	}
}
