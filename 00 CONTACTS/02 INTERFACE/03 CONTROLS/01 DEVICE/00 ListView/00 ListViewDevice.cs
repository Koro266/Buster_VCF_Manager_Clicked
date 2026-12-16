//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using LIST_ITEM			= System.Windows.Forms.ListViewItem;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using DEVICE_ROW		= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.DEVICE.LISTVIEW
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class ListViewDevice
	{
		private ListView _Control;
		private Dictionary<int, BASE_ROW> _BaseRows;
		private int lvi_Index = 0;

		//___________________________________________________________________________________________________________________________________________
		public ListViewDevice( ListView list_view )
		{
			_Control = list_view;
			_Control.Items.Clear();
			DisplayDevice( this.DefaultDevice );
		}
		//___________________________________________________________________________________________________________________________________________
		public void ClearDevices()
		{
			_Control.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayDevices( Dictionary<int, BASE_ROW> base_rows )
		{
			ClearDevices();
			lvi_Index = 0;

			foreach ( KeyValuePair<int, BASE_ROW> row in base_rows )
			{
				DEVICE_ROW device_row = ( DEVICE_ROW )row.Value;
				DisplayDevice( device_row );
				lvi_Index++;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public void DisplayDevice( DEVICE_ROW device_row )
		{
			LIST_ITEM lvi = new LIST_ITEM( device_row.PkDevice.AsString );

			lvi.Tag = device_row;

			_Control.Items.Add( lvi );
			_Control.Items[lvi_Index].SubItems.Add( device_row.DialNumber.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.CountryCode.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.ShortAreaCode.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.LeadingDigits.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.TrailingDigits.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.DeviceLocation.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.DeviceType.AsIs );
			_Control.Items[lvi_Index].SubItems.Add( device_row.Notes.AsIs );
		}
	}
}
