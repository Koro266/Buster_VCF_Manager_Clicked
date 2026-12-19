namespace CONTACTS.INTERFACE.CONNECTORS
{
	partial class Person_X_Tags
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing )
		{
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			TreeNode treeNode1 = new TreeNode( "Child 1" );
			TreeNode treeNode2 = new TreeNode( "Child 2" );
			TreeNode treeNode3 = new TreeNode( "ROOT", new TreeNode[] { treeNode1, treeNode2 } );
			tvw_Tags = new TreeView();
			SuspendLayout();
			// 
			// tvw_Tags
			// 
			tvw_Tags.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tvw_Tags.ItemHeight = 20;
			tvw_Tags.Location = new Point( 12, 23 );
			tvw_Tags.Name = "tvw_Tags";
			treeNode1.Name = "nde_RootChild_01";
			treeNode1.Text = "Child 1";
			treeNode2.Name = "nde_RootChild_02";
			treeNode2.Text = "Child 2";
			treeNode3.Name = "nde_Root";
			treeNode3.NodeFont = new Font( "Rockwell", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			treeNode3.Text = "ROOT";
			tvw_Tags.Nodes.AddRange( new TreeNode[] { treeNode3 } );
			tvw_Tags.Size = new Size( 603, 564 );
			tvw_Tags.TabIndex = 0;
			// 
			// Person_X_Tags
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size( 629, 603 );
			Controls.Add( tvw_Tags );
			Name = "Person_X_Tags";
			Text = "Person_X_Tags";
			ResumeLayout( false );
		}

		#endregion

		private TreeView tvw_Tags;
	}
}