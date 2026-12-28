//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION	= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public class Insert
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// INSERTs Person_X_Tag row.
			/// </summary>
			public class Person_X_Tag : DB_CONNECTION
			{
				private const string sql_text =
				@"
					INSERT INTO
						TDF_Persons_X_Tags
						(
							fk_Person,
							fk_Tag,
							st_ExpandedTag,
							st_Note
						)
						VALUES
						(
							= @fk_person,
							= @fk_tag,
							= @st_expandedtag,
							= @st_note
						);	
				";
				//_______________________________________________________________________________________________________________________________
				public Person_X_Tag( int fk_person, int fk_tag, string expanded_tag, string notes ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.FK_Person( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new Column.FK_Tag( fk_tag ).DbParameter );
					//base.DbCommand.Parameters.Add( new Column.ST_ExpandedTag( expanded_tag ).DbParameter );
					//base.DbCommand.Parameters.Add( new Column.ST_Note( notes ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns true if INSERT succeeds, false otherwise.
				/// </summary>
				public bool Execute
				{
					get
					{
						try
						{
							base.Connection.Open();
							base.DbCommand.ExecuteNonQuery();
							base.Connection.Close();
							return true;
						}
						catch ( Exception e )
						{
							Connection.Close();
							return false;
						}
					}
				}
			}
		}
	}
}
