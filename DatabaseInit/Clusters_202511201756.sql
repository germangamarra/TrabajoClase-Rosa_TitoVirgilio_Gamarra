USE MainDB;
GO
INSERT INTO MainDB.dbo.Clusters (CanonicalItemId,OwnerUserID,StockTotal,UmbralCluster,UmbralMaxCluster,CatalogId) VALUES
	 (14,N'lucia.revisor@empresa.com',80,3,10,4),
	 (12,N'lucia.revisor@empresa.com',0,5,100,5),
	 (2,N'lucia.revisor@empresa.com',20,7,30,6),
	 (5,N'lucia.revisor@empresa.com',32,4,30,6),
	 (7,N'lucia.revisor@empresa.com',51,20,21,7),
	 (10,N'lucia.revisor@empresa.com',29,2,22,7);
