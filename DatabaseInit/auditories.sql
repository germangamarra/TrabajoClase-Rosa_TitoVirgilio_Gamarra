USE MainDB;
GO
INSERT INTO MainDB.dbo.Auditories (Timestamp,[User],[Action],Detail) VALUES
	 ('2025-11-20 17:35:37.6619100',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''Nexo Watch Pro'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:36:42.7874940',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''Nexo Watch Pro S'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:44:14.8794310',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''FocusX Band Slim'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:44:17.1254670',N'admin@admin.com',N'Eliminación de ítem',N'Se eliminó el ítem ''Nexo Watch Pro'' del catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:44:29.7830470',N'Sistema',N'Actualización de ítem',N'Ítem ''Nexo Watch Pro S'' actualizado en catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:44:35.0756850',N'admin@admin.com',N'Eliminación de ítem',N'Se eliminó el ítem ''FocusX Band Slim'' del catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:45:46.5931450',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''Nexo Watch Pro'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:47:09.2047600',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''FocusX Band Slim'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:48:21.7154320',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''FocusX Band slim'' al catálogo ''Fitness y Wearables''.'),
	 ('2025-11-20 17:49:38.5876860',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''SoundBeat Air X'' al catálogo ''Audio y Sonido''.');
INSERT INTO MainDB.dbo.Auditories (Timestamp,[User],[Action],Detail) VALUES
	 ('2025-11-20 17:51:04.0092790',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''Soundbeat air X'' al catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 17:52:25.9456950',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''BassCube Mini'' al catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 17:55:01.6993700',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''BassCube Mini plus'' al catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 17:56:09.3681070',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''TechLite Office 14'' al catálogo ''Informática y Accesorios''.'),
	 ('2025-11-20 17:57:52.1364370',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''TechLite Office 14 pulgadas'' al catálogo ''Informática y Accesorios''.'),
	 ('2025-11-20 17:59:18.4020790',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''BrightLED Pro'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:00:50.7088600',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''BrightLED Pro'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:03:33.2556400',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Lucia Fernandez'' con email ''lucia.revisor@empresa.com'' y rol ''Revisor'''),
	 ('2025-11-20 18:06:56.5757560',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''BrightLED Pro'' y ''BrightLED Pro'' en catálogo ''Electrónica Hogar''. Imagen: sin imagen, Precio: 18, Umbral: 3-10.'),
	 ('2025-11-20 18:07:17.6830500',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''TechLite Office 14'' y ''TechLite Office 14 pulgadas'' en catálogo ''Informática y Accesorios''. Imagen: sin imagen, Precio: 15, Umbral: 5-100.');
INSERT INTO MainDB.dbo.Auditories (Timestamp,[User],[Action],Detail) VALUES
	 ('2025-11-20 18:07:49.2779490',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''Nexo Watch Pro S'' y ''Nexo Watch Pro'' en catálogo ''Fitness y Wearables''. Imagen: asignada, Precio: 25, Umbral: 7-30.'),
	 ('2025-11-20 18:08:09.3782450',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''FocusX Band Slim'' y ''FocusX Band slim'' en catálogo ''Fitness y Wearables''. Imagen: asignada, Precio: 37, Umbral: 4-30.'),
	 ('2025-11-20 18:08:27.1599170',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''SoundBeat Air X'' y ''Soundbeat air X'' en catálogo ''Audio y Sonido''. Imagen: sin imagen, Precio: 20, Umbral: 20-21.'),
	 ('2025-11-20 18:08:38.5825110',N'Lucia Fernandez',N'Confirmación de duplicado',N'Confirmado duplicado entre ''BassCube Mini'' y ''BassCube Mini plus'' en catálogo ''Audio y Sonido''. Imagen: sin imagen, Precio: 18, Umbral: 2-22.'),
	 ('2025-11-20 18:09:24.7201860',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Pablo Martinez'' con email ''pablo.revisor@empresa.com'' y rol ''Revisor'''),
	 ('2025-11-20 18:09:42.6513240',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Sofia  Mendez'' con email ''sofia.revisor@empresa.com'' y rol ''Admin'''),
	 ('2025-11-20 18:09:47.1105990',N'Admin Admin',N'Edición de usuario',N'Edición de usuario ''Sofia  Mendez'' email actualizado a ''sofia.revisor@empresa.com'' y rol ''Revisor'''),
	 ('2025-11-20 18:10:07.1662170',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Mario Lopez'' con email ''mario.op@empresa.com'' y rol ''Admin'''),
	 ('2025-11-20 18:10:11.7875400',N'Admin Admin',N'Edición de usuario',N'Edición de usuario ''Mario Lopez'' email actualizado a ''mario.op@empresa.com'' y rol ''Operario'''),
	 ('2025-11-20 18:10:48.0414670',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Carla Suarez'' con email ''carla.op@empresa.com'' y rol ''Operario''');
INSERT INTO MainDB.dbo.Auditories (Timestamp,[User],[Action],Detail) VALUES
	 ('2025-11-20 18:11:12.4015580',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Damian Kuc'' con email ''damian.op@empresa.com'' y rol ''Admin'''),
	 ('2025-11-20 18:11:18.2144980',N'Admin Admin',N'Edición de usuario',N'Edición de usuario ''Damian Kuc'' email actualizado a ''damian.op@empresa.com'' y rol ''Operario'''),
	 ('2025-11-20 18:11:49.7419580',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Agustin TinTin'' con email ''agustin.op@empresa.com'' y rol ''Operario'''),
	 ('2025-11-20 18:12:58.9249190',N'Admin Admin',N'Alta de usuario',N'Alta de usuario ''Pepe Argento'' con email ''pepe.op@empresa.co'' y rol ''Operario'''),
	 ('2025-11-20 18:15:07.7726250',N'pepe.op@empresa.co',N'Reserva creada',N'Se reservaron 12 unidades del ítem ''TechLite Office 14 pulgadas''.'),
	 ('2025-11-20 18:15:52.3399700',N'pepe.op@empresa.co',N'Reserva creada',N'Se reservaron 6 unidades del ítem ''TechLite Office 14 pulgadas''.'),
	 ('2025-11-20 18:27:52.3473370',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''HomeClean 3000'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:28:54.8200180',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''BrightLED Pro'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:30:09.5126220',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''UltraDrive SSD 512GB'' al catálogo ''Informática y Accesorios''.'),
	 ('2025-11-20 18:31:07.0571370',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''KeyMaster Pro'' al catálogo ''Informática y Accesorios''.');
INSERT INTO MainDB.dbo.Auditories (Timestamp,[User],[Action],Detail) VALUES
	 ('2025-11-20 18:32:37.7974180',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''FlexDrill 18V'' al catálogo ''Herramientas y Equipamiento''.'),
	 ('2025-11-20 18:34:52.1509020',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''PureSound Studio'' al catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 18:38:01.8796590',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''AirFlow Max  Ventilador inteligente'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:43:35.2726420',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''TrackMe Mini'' al catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 18:44:53.9437570',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''PowerTool Set 5pcs  Kit herramientas'' al catálogo ''Herramientas y Equipamiento''.'),
	 ('2025-11-20 18:45:58.8877250',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''OfficePrint 220 '' al catálogo ''Informática y Accesorios''.'),
	 ('2025-11-20 18:47:25.7746100',N'admin@admin.com',N'Alta de ítem',N'Se agregó el ítem ''PureSound Studio'' al catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 18:47:57.7413030',N'Sistema',N'Actualización de ítem',N'Ítem ''PureSound Studio'' actualizado en catálogo ''Audio y Sonido''.'),
	 ('2025-11-20 19:30:38.3336020',N'Sistema',N'Actualización de ítem',N'Ítem ''BrightLED Pro'' actualizado en catálogo ''Electrónica Hogar''.'),
	 ('2025-11-20 19:30:45.3475090',N'Sistema',N'Actualización de ítem',N'Ítem ''BrightLED Pro'' actualizado en catálogo ''Electrónica Hogar''.');
