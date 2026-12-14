//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using LVW_ITEM		= System.Windows.Forms.ListViewItem;
using SUB_ITEM		= System.Windows.Forms.ListViewItem.ListViewSubItem;
using VIEW_TYPE		= System.Windows.Forms.View;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	//___________________________________________________________________________________________________________________________________________________
	public class BaseControl<TControl>
		where TControl : Control
	{
		private readonly TControl _Control;

		//___________________________________________________________________________________________________________________________________________________
		protected BaseControl( TControl control )
		{
			_Control = control;
		}
		//___________________________________________________________________________________________________________________________________________
		virtual protected TControl GetControl
		{
			get { return _Control; }
		}
	}

	#region LIST_VIEW
	//___________________________________________________________________________________________________________________________________________________
	public class ListViewControl : BaseControl<ListView>
	{
		private ListViewItem _ListViewItem;
		private int _SubItemIndex;

		//___________________________________________________________________________________________________________________________________________________
		public ListViewControl( ListView list_view ) : base( list_view )
		{
			SetControlProperties();
			InitialiseControl();
		}
		//___________________________________________________________________________________________________________________________________________________
		protected void InitialiseControl()
		{
			_SubItemIndex = 0;
			LvwControl.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void SetControlProperties()
		{
			LvwControl.View = View.Details;
		}
		//___________________________________________________________________________________________________________________________________________________
		protected void IncrementIndex()
		{
			_SubItemIndex += 1;
		}
		//___________________________________________________________________________________________________________________________________________
		public void SetRootItem( string root_item_text, BASE_ROW base_row )
		{
			_ListViewItem = new LVW_ITEM( root_item_text );
			_ListViewItem.Tag = base_row;
		}
		//___________________________________________________________________________________________________________________________________________
		protected string NextSubItem
		{
			set 
			{
				SUB_ITEM sub_item = new SUB_ITEM( _ListViewItem, value );
				LvwControl.Items[_SubItemIndex].SubItems.Add( sub_item ); 
			}
		}
		//___________________________________________________________________________________________________________________________________________
		protected int SubItemIndex
		{
			set { _SubItemIndex = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private ListView LvwControl
		{
			get { return ( ListView )base.GetControl; }
		}
	}
	#endregion


	#region LIST_BOX
	//___________________________________________________________________________________________________________________________________________________
	public class ListBoxControl : BaseControl<ListBox>
	{
		//___________________________________________________________________________________________________________________________________________________
		public ListBoxControl( ListBox list_box ) : base( list_box )
		{
			InitialiseControl();
		}
		//___________________________________________________________________________________________________________________________________________________
		protected void InitialiseControl()
		{
			LbxControl.Items.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		public void AddItem( string item_value )
		{
			LbxControl.Items.Add( item_value );
		}
		//___________________________________________________________________________________________________________________________________________
		private ListBox LbxControl
		{
			get { return ( ListBox )base.GetControl; }
		}
	}
	#endregion


	#region TEXT_BOX
	//___________________________________________________________________________________________________________________________________________________
	public class TextBoxControl : BaseControl<TextBox>
	{
		//___________________________________________________________________________________________________________________________________________________
		public TextBoxControl( TextBox text_box ) : base( text_box )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public void PutText( string value )
		{
			TbxControl.Text = value;
		}
		//___________________________________________________________________________________________________________________________________________
		public void PutLine( string value )
		{
			TbxControl.AppendText( value + Environment.NewLine );
		}
		//___________________________________________________________________________________________________________________________________________
		private TextBox TbxControl
		{
			get { return ( TextBox )base.GetControl; }
		}
	}
	#endregion


	#region COMBO_BOX
	//___________________________________________________________________________________________________________________________________________________
	public class ComboBoxControl : BaseControl<ComboBox>
	{
		//___________________________________________________________________________________________________________________________________________________
		public ComboBoxControl( ComboBox combo_box, List<string> items ) : base( combo_box )
		{
			GetControl.Items.Clear();
			GetControl.Items.AddRange( items.ToArray() );
		}
	}
	#endregion
}
