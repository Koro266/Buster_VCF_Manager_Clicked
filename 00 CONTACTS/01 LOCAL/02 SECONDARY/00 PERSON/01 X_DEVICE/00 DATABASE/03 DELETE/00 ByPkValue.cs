//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public partial class Delete
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// DELETEs the Person_X_Address row defined by pk_Person_X_Address. Returns TRUE iff DELETE succeeds.
			/// </summary>
			public class ByPkValue : DB_CONNECTION
			{
				private const string sql_text =
				@"
					DELETE 
						FROM
							TDF_Persons_X_Devices
						WHERE
						(
							((TDF_Persons_X_Devices.fk_Person) = @fk_person)
							AND 
							((TDF_Persons_X_Devices.fk_Device) = @fk_device)
						);
				";
				//_______________________________________________________________________________________________________________________________
				public ByPkValue( int fk_person, int fk_device ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.FK_Person( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new Column.FK_Device( fk_device ).DbParameter );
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
