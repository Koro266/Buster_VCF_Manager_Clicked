//___________________________________________________________________________________________________________________________________________________
using System.Data.OleDb;
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using BASE_READER	= CONTACTS.GLOBAL.DATABASE.READ.BaseReader;
//LOCAL
using TAG_ROW		= CONTACTS.LOCAL.TERTIARY.TAGS.Row;
using FIELD			= CONTACTS.LOCAL.TERTIARY.TAGS.Column;
using ORDINAL		= CONTACTS.LOCAL.TERTIARY.TAGS.Constants.OrdinalByName;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAGS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public class TagReader : BASE_READER
		{
			//___________________________________________________________________________________________________________________________________________
			public TagReader( string sql_text ) : base( sql_text )
			{
			}
			//_______________________________________________________________________________________________________________________________________
			public TAG_ROW ReadTag()
			{
				TAG_ROW tag;

				try
				{
					base.Connection.Open();
					OleDbDataReader reader = base.ExecuteReader();
					reader.Read();

					tag = ReadRow();

					reader.Close();
					base.Connection.Close();
					return tag;
				}
				catch ( Exception e )
				{
					base.Connection.Close();
					return null;
				}
			}
			//_______________________________________________________________________________________________________________________________________
			public Dictionary<int, BASE_ROW> ReadTags()
			{
				Dictionary<int, BASE_ROW> all_tags = new Dictionary<int, BASE_ROW>();
				TAG_ROW tag;

				try
				{
					base.Connection.Open();
					OleDbDataReader reader = base.ExecuteReader();

					while ( reader.Read() )
					{
						tag = ReadRow();
						all_tags.Add( tag.PkTag.Value, tag );
					}

					reader.Close();
					base.Connection.Close();
				}
				catch ( Exception e )
				{
					base.Connection.Close();
				}

				return all_tags;
			}
			//___________________________________________________________________________________________________________________________________________
			private TAG_ROW ReadRow()
			{
				TAG_ROW tag_row = new TAG_ROW();

				tag_row.Append( new FIELD.PK_Tag			( base.GetPrimaryKey	( ORDINAL.PkTag )			) );
				tag_row.Append( new FIELD.FK_ParentTag		( base.GetForeignKey	( ORDINAL.FkParentTag )		) );
				tag_row.Append( new FIELD.ST_TagText		( base.GetShortText		( ORDINAL.TagText )			) );
				tag_row.Append( new FIELD.ST_Notes			( base.GetShortText		( ORDINAL.Notes )			) );
				tag_row.Append( new FIELD.IS_Selected		( base.GetBoolean		( ORDINAL.Selected)			) );
				tag_row.Append( new FIELD.IS_DirectAccess	( base.GetBoolean		( ORDINAL.DirectAccess )	) );
				tag_row.Append( new FIELD.IS_RootTag		( base.GetBoolean		( ORDINAL.RootTag )			) );
				tag_row.Append( new FIELD.IS_RootChild		( base.GetBoolean		( ORDINAL.RootChild )		) );

				return tag_row;
			}
		}
	}
}
