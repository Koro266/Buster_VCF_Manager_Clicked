//___________________________________________________________________________________________________________________________________________________
//SYSTEM
using TREE_NODE		= System.Windows.Forms.TreeNode;
using LVW_ITEM		= System.Windows.Forms.ListViewItem;
using SUB_ITEM		= System.Windows.Forms.ListViewItem.ListViewSubItem;
using VIEW_TYPE		= System.Windows.Forms.View;
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using TAG_NODE		= CONTACTS.INTERFACE.CONTROLS.TAG.TREEVIEW.TagNode;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	//_______________________________________________________________________________________________________________________________________________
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

	#region TREE_VIEW
	//_______________________________________________________________________________________________________________________________________________
	public class TreeViewControl : BaseControl<TreeView>
	{
		private TREE_NODE _RootNode;

		//___________________________________________________________________________________________________________________________________________
		public TreeViewControl( TreeView tree_view ) : base( tree_view )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		public TREE_NODE RootNode
		{
			get { return _RootNode; }
			set { _RootNode = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Creates a root TreeNode, 
		/// assigns base_row (derived type: TagRow) to the node's Tag property, 
		/// adds the root node the Nodes property of the TreeView.
		/// </summary>
		public TREE_NODE InitialiseRootNode( string root_node_text, BASE_ROW base_row )
		{
			RootNode = new TREE_NODE( root_node_text );
			RootNode.Tag = base_row;
			base.GetControl.Nodes.Add( RootNode );
			return RootNode;
		}
	}
	#endregion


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
