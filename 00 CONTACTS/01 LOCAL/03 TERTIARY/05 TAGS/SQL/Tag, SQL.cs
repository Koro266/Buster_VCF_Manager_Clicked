////___________________________________________________________________________________________________________________________________________________
//using System.Data;
//using System.Data.OleDb;
////GLOBAL
//using CONTACT.GLOBAL.BASE;
//using CONTACT.GLOBAL.SQL;
////LOCAL
//using LOCAL_ENTITY = CONTACT.LOCAL.TDF.TAG.ENTITY.Tag;
//using LOCAL_ENTITYS = CONTACT.LOCAL.TDF.TAG.ENTITY.TAG;
//using LOCAL_NAME = CONTACT.LOCAL.TDF.TAG.CONST.FieldName;

////___________________________________________________________________________________________________________________________________________________
//namespace CONTACT.LOCAL.TDF.TAG.SQL
//{
//	//___________________________________________________________________________________________________________________________________________
//	public static class Select
//	{
//		//___________________________________________________________________________________________________________________________________
//		public class Designated
//		{
//			//___________________________________________________________________________________________________________________________________
//			/// <summary>
//			/// Returns the designated DEFAULT TDF_Tags row. 
//			/// </summary>
//			public class DefaultRow : SELECT
//			{
//				private const string sql_text =
//				@"
//					SELECT 
//						TDF_Tags.* 
//					FROM 
//						TDF_Tags 
//					WHERE 
//						(((TDF_Tags.is_DefaultRow)=True));
//				";

//				//_______________________________________________________________________________________________________________________________
//				public DefaultRow() : base( sql_text ) { }
//				//_______________________________________________________________________________________________________________________________
//				public LOCAL_ENTITY Execute
//				{
//					get
//					{
//						try
//						{
//							base.DbConnection.Open();
//							OleDbDataReader db_reader = base.ExecuteReader();

//							if ( db_reader.HasRows )
//							{
//								db_reader.Read();
//								LOCAL_ENTITY entity = new LOCAL_ENTITY
//								(
//									new LOCAL_ENTITY.PK_Tag( base.GetPrimaryKey( LOCAL_NAME.PkTag ) ),
//									new LOCAL_ENTITY.ST_TagText( base.GetShortText( LOCAL_NAME.StTagText ) ),
//									new LOCAL_ENTITY.IS_Selected( base.GetBoolean( LOCAL_NAME.IsSelected ) ),
//									new LOCAL_ENTITY.IS_Deletable( base.GetBoolean( LOCAL_NAME.IsDeletable ) ),
//									new LOCAL_ENTITY.IS_DataIssue( base.GetBoolean( LOCAL_NAME.IsDataIssue ) ),
//									new LOCAL_ENTITY.IS_DefaultRow( base.GetBoolean( LOCAL_NAME.IsDefaultRow ) ),
//									new LOCAL_ENTITY.IS_NewRow( base.GetBoolean( LOCAL_NAME.IsNewRow ) ),
//									new LOCAL_ENTITY.IS_NullRow( base.GetBoolean( LOCAL_NAME.IsNullRow ) )
//								);
//								//Success
//								base.DbConnection.Close();
//								return entity;
//							}
//							else
//							{
//								//no rows
//								base.DbConnection.Close();
//								return LOCAL_ENTITYS.NullRow;
//							}
//						}
//						catch ( Exception e )
//						{
//							//exception
//							DbConnection.Close();
//							return LOCAL_ENTITYS.NullRow;
//						}
//					}
//				}
//			}
//			//___________________________________________________________________________________________________________________________________
//			/// <summary>
//			/// Returns the designated NEW TDF_Tags row. 
//			/// </summary>
//			public class NewRow : SELECT
//			{
//				private const string sql_text =
//				@"
//					SELECT 
//						TDF_Tags.* 
//					FROM 
//						TDF_Tags 
//					WHERE 
//						(((TDF_Tags.is_NewRow)=True));
//				";

//				//_______________________________________________________________________________________________________________________________
//				public NewRow() : base( sql_text ) { }
//				//_______________________________________________________________________________________________________________________________
//				public LOCAL_ENTITY Execute
//				{
//					get
//					{
//						try
//						{
//							base.DbConnection.Open();
//							OleDbDataReader db_reader = base.ExecuteReader();

//							if ( db_reader.HasRows )
//							{
//								db_reader.Read();
//								LOCAL_ENTITY entity = new LOCAL_ENTITY
//								(
//									new LOCAL_ENTITY.PK_Tag( base.GetPrimaryKey( LOCAL_NAME.PkTag ) ),
//									new LOCAL_ENTITY.ST_TagText( base.GetShortText( LOCAL_NAME.StTagText ) ),
//									new LOCAL_ENTITY.IS_Selected( base.GetBoolean( LOCAL_NAME.IsSelected ) ),
//									new LOCAL_ENTITY.IS_Deletable( base.GetBoolean( LOCAL_NAME.IsDeletable ) ),
//									new LOCAL_ENTITY.IS_DataIssue( base.GetBoolean( LOCAL_NAME.IsDataIssue ) ),
//									new LOCAL_ENTITY.IS_DefaultRow( base.GetBoolean( LOCAL_NAME.IsDefaultRow ) ),
//									new LOCAL_ENTITY.IS_NewRow( base.GetBoolean( LOCAL_NAME.IsNewRow ) ),
//									new LOCAL_ENTITY.IS_NullRow( base.GetBoolean( LOCAL_NAME.IsNullRow ) )
//								);
//								//Success
//								base.DbConnection.Close();
//								return entity;
//							}
//							else
//							{
//								//no rows
//								base.DbConnection.Close();
//								return LOCAL_ENTITYS.NullRow;
//							}
//						}
//						catch ( Exception e )
//						{
//							//exception
//							DbConnection.Close();
//							return LOCAL_ENTITYS.NullRow;
//						}
//					}
//				}
//			}
//			//___________________________________________________________________________________________________________________________________
//			/// <summary>
//			/// Returns the designated NULL TDF_Tags row. 
//			/// </summary>
//			public class NullRow : SELECT
//			{
//				private const string sql_text =
//				@"
//					SELECT 
//						TDF_Tags.* 
//					FROM 
//						TDF_Tags 
//					WHERE 
//						(((TDF_Tags.is_NullRow)=True));
//				";

//				//_______________________________________________________________________________________________________________________________
//				public NullRow() : base( sql_text ) { }
//				//_______________________________________________________________________________________________________________________________
//				public LOCAL_ENTITY Execute
//				{
//					get
//					{
//						try
//						{
//							base.DbConnection.Open();
//							OleDbDataReader db_reader = base.ExecuteReader();

//							if ( db_reader.HasRows )
//							{
//								db_reader.Read();
//								LOCAL_ENTITY entity = new LOCAL_ENTITY
//								(
//									new LOCAL_ENTITY.PK_Tag( base.GetPrimaryKey( LOCAL_NAME.PkTag ) ),
//									new LOCAL_ENTITY.ST_TagText( base.GetShortText( LOCAL_NAME.StTagText ) ),
//									new LOCAL_ENTITY.IS_Selected( base.GetBoolean( LOCAL_NAME.IsSelected ) ),
//									new LOCAL_ENTITY.IS_Deletable( base.GetBoolean( LOCAL_NAME.IsDeletable ) ),
//									new LOCAL_ENTITY.IS_DataIssue( base.GetBoolean( LOCAL_NAME.IsDataIssue ) ),
//									new LOCAL_ENTITY.IS_DefaultRow( base.GetBoolean( LOCAL_NAME.IsDefaultRow ) ),
//									new LOCAL_ENTITY.IS_NewRow( base.GetBoolean( LOCAL_NAME.IsNewRow ) ),
//									new LOCAL_ENTITY.IS_NullRow( base.GetBoolean( LOCAL_NAME.IsNullRow ) )
//								);
//								//Success
//								base.DbConnection.Close();
//								return entity;
//							}
//							else
//							{
//								//no rows
//								base.DbConnection.Close();
//								return LOCAL_ENTITYS.NullRow;
//							}
//						}
//						catch ( Exception e )
//						{
//							//exception
//							DbConnection.Close();
//							return LOCAL_ENTITYS.NullRow;
//						}
//					}
//				}
//			}
//		}


//		//___________________________________________________________________________________________________________________________________
//		public class ByPrimaryKey : SELECT
//		{
//			private const string sql_text =
//			@"
//				SELECT 
//					TDF_Tags.* 
//				FROM 
//					TDF_Tags 
//				WHERE 
//					(((TDF_Tags.pk_Tag)=@pk_tag));
//			";

//			//_______________________________________________________________________________________________________________________________
//			public ByPrimaryKey( int pk_tag ) : base( sql_text )
//			{
//				base.DbCommand.Parameters.Add( new LOCAL_ENTITY.PK_Tag( pk_tag ).Parameter );
//			}
//			//_______________________________________________________________________________________________________________________________
//			public ByPrimaryKey( LOCAL_ENTITY.PK_Tag pk_tag ) : base( sql_text )
//			{
//				base.DbCommand.Parameters.Add( pk_tag.Parameter );
//			}
//			//_______________________________________________________________________________________________________________________________
//			public LOCAL_ENTITY Execute 
//			{
//				get
//				{
//					try
//					{
//						base.DbConnection.Open();
//						OleDbDataReader db_reader = base.ExecuteReader();

//						if ( db_reader.HasRows )
//						{
//							db_reader.Read();
//							LOCAL_ENTITY entity = new LOCAL_ENTITY
//							(
//								new LOCAL_ENTITY.PK_Tag( base.GetPrimaryKey( LOCAL_NAME.PkTag ) ),
//								new LOCAL_ENTITY.ST_TagText( base.GetShortText( LOCAL_NAME.StTagText ) ),
//								new LOCAL_ENTITY.IS_Selected( base.GetBoolean( LOCAL_NAME.IsSelected ) ),
//								new LOCAL_ENTITY.IS_Deletable( base.GetBoolean( LOCAL_NAME.IsDeletable ) ),
//									new LOCAL_ENTITY.IS_DataIssue( base.GetBoolean( LOCAL_NAME.IsDataIssue ) ),
//									new LOCAL_ENTITY.IS_DefaultRow( base.GetBoolean( LOCAL_NAME.IsDefaultRow ) ),
//									new LOCAL_ENTITY.IS_NewRow( base.GetBoolean( LOCAL_NAME.IsNewRow ) ),
//									new LOCAL_ENTITY.IS_NullRow( base.GetBoolean( LOCAL_NAME.IsNullRow ) )
//							);
//							//Success
//							base.DbConnection.Close();
//							return entity;
//						}
//						else
//						{
//							//no rows
//							base.DbConnection.Close();
//							return LOCAL_ENTITYS.NullRow;
//						}
//					}
//					catch ( Exception e )
//					{
//						//exception
//						DbConnection.Close();
//						return LOCAL_ENTITYS.NullRow;
//					}
//				}
//			}
//		}
//	}
//	//___________________________________________________________________________________________________________________________________________
//	public static class Insert
//	{
//	}
//	//___________________________________________________________________________________________________________________________________________
//	public static class Update
//	{
//	}
//	//___________________________________________________________________________________________________________________________________________
//	public static class Count
//	{
//	}
//	//___________________________________________________________________________________________________________________________________________
//	public static class Delete
//	{
//	}
//}
