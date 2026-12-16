//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using DEVICE_ROW		= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;
using XDEVICE_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Row;
//INTERFACE
using LVW_CONTROL		= CONTACTS.INTERFACE.CONTROLS.ListViewControl;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public class ConsolidatedDevice : LVW_CONTROL
	{
		//___________________________________________________________________________________________________________________________________________
		public ConsolidatedDevice( ListView list_view ) : base( list_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayDevices( Dictionary<int, BASE_ROW> base_rows )
		{
			base.InitialiseControl();

			foreach ( BASE_ROW base_row in base_rows.Values )
			{
				XDEVICE_ROW xdevice_row = ( XDEVICE_ROW )base_row;
				DEVICE_ROW device_row = xdevice_row.AttachedDevice;

				base.SetRootItem( device_row.PkDevice.AsString, device_row );

				NextSubItem = device_row.LinearText;
				base.AddListViewItem();
			}
		}
	}
}
