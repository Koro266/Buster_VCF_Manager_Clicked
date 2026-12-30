using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


//___________________________________________________________________________________________________________________________________________________
//LOCAL:TAGS
using TAG_ROW = CONTACTS.LOCAL.TERTIARY.TAG.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.TAG.TREEVIEW
{
	//___________________________________________________________________________________________________________________________________________________
	public class TagNode
	{
		#region DECLARATIONS
		private TreeNode _TreeNode;
		private TAG_ROW _TagRow;
		private bool _IsRootNode = false;
		#endregion


		#region CONSTANTS
		private const int _RootPk = 1;
		#endregion


		#region CONSTRUCTORS
		//___________________________________________________________________________________________________________________________________________________
		public TagNode( TAG_ROW tag_row )
		{
			_TagRow = tag_row;
			_TreeNode = new TreeNode( TagRow.TagText.AsIs );
			_TreeNode.Name = TagRow.NodeName;
			_TreeNode.Tag = tag_row;
			_IsRootNode = tag_row.IsRootTag.Value;
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the TagRow associated with this TagNode.
		/// </summary>
		public TAG_ROW TagRow
		{
			get { return _TagRow; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the TreeNode associated with this TagNode.
		/// </summary>
		public TreeNode TagTreeNode
		{
			get { return _TreeNode; }
		}
		//___________________________________________________________________________________________________________________________________________________
		/// <summary>
		/// Returns true if this TagNode is the root node of the tag tree.
		/// </summary>
		public bool IsRootNode
		{
			get { return _IsRootNode; }
		}
		#endregion
	}
}
