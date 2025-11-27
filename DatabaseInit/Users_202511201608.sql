USE MainDB;
GO
INSERT INTO MainDB.dbo.Users (Name,Surname,Email,Birthdate,Password,[Role]) VALUES
	 (N'Admin',N'Admin',N'admin@admin.com','2025-11-19 22:39:03.3385480',N'Admin2025!',0),
	 (N'Lucia',N'Fernandez',N'lucia.revisor@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',1),
	 (N'Pablo',N'Martinez',N'pablo.revisor@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',1),
	 (N'Sofia ',N'Mendez',N'sofia.revisor@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',1),
	 (N'Mario',N'Lopez',N'mario.op@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',2),
	 (N'Carla',N'Suarez',N'carla.op@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',2),
	 (N'Damian',N'Kuc',N'damian.op@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',2),
	 (N'Agustin',N'TinTin',N'agustin.op@empresa.com','2025-11-20 00:00:00.0000000',N'Admin2025!!',2),
	 (N'Pepe',N'Argento',N'pepe.op@empresa.co','2025-11-20 00:00:00.0000000',N'Admin2025!!',2);
