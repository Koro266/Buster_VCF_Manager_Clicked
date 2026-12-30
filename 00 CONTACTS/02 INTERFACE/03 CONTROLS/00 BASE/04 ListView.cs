//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using LVW_ITEM = System.Windows.Forms.ListViewItem;
using SUB_ITEM = System.Windows.Forms.ListViewItem.ListViewSubItem;
//GLOBAL
using BASE_ROW = CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	#region LIST_VIEW
	//_______________________________________________________________________________________________________________________________________________
	public class ListViewControl : BaseControl<ListView>
	{
		private ListViewItem _ListViewItem;

		//___________________________________________________________________________________________________________________________________________
		public ListViewControl( ListView list_view ) : base( list_view )
		{
			SetControlProperties();
			InitialiseControl();
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Creates the ListViewItem, adds the root item and attachs base_row to the Tag property.
		/// </summary>
		public void SetRootItem( string root_item_text, BASE_ROW base_row )
		{
			_ListViewItem = new LVW_ITEM( root_item_text );
			_ListViewItem.Tag = base_row;
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Adds the ListViewItem after it has been completely assembled.
		/// </summary>
		protected void AddListViewItem()
		{
			LvwControl.Items.Add( _ListViewItem );
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Creates a ListViewSubItem with supplied text and adds it to ListViewItem.SubItems.
		/// </summary>
		protected string NextSubItem
		{
			set
			{
				SUB_ITEM sub_item = new SUB_ITEM( _ListViewItem, value );
				_ListViewItem.SubItems.Add( sub_item );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private ListView LvwControl
		{
			get { return ( ListView )base.GetControl; }
		}
		//___________________________________________________________________________________________________________________________________________________
		protected void InitialiseControl()
		{
			LvwControl.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void SetControlProperties()
		{
			LvwControl.View = View.Details;
		}
	}
	#endregion
}
