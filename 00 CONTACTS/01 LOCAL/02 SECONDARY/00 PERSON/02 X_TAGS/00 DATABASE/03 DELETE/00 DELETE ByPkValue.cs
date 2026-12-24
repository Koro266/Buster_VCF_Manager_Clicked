//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public partial class Delete
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// DELETEs the Person_X_Tag row defined by pk_Person_X_Tags. Returns TRUE iff DELETE succeeds.
			/// </summary>
			public class ByPkValue : DB_CONNECTION
			{
				private const string sql_text =
				@"
					DELETE 
						FROM
							TDF_Persons_X_Tags
						WHERE
						(
							((TDF_Persons_X_Tags.fk_Person) = @fk_person)
							AND 
							((TDF_Persons_X_Tags.fk_Tag) = @fk_tag)
						);
				";
				//_______________________________________________________________________________________________________________________________
				public ByPkValue( int fk_person, int fk_tag) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.FK_Person( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new Column.FK_Tag( fk_tag ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns true iff DELETE succeeds.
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
