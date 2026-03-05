/*
  Script: 02_seed_data_utm_market.sql
  PropÃ³sito: Carga de 250 productos de alta rotaciÃ³n (Market Mix MÃ©xico 2025)
  Motor: Microsoft SQL Server 2022 Express
*/

USE [SomeeJV];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Limpieza previa para idempotencia
    -- Usamos DELETE en lugar de TRUNCATE por posibles FKs en DetalleVenta
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    -- Permitir inserciÃ³n explÃ­cita de IDs
    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Iniciando carga de 250 productos...';


-- =============================================
-- Bloque 1: Refrescos (Kantar Brand Footprint 2025)
-- =============================================
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(1, 'Coca-Cola Original 600ml', '7501055300075', 'Coca-Cola', 20.50, 120),
(2, 'Coca-Cola Sin Azúcar 600ml', '7501055319329', 'Coca-Cola', 19.50, 80),
(3, 'Coca-Cola Original 2.5L', '7501055300525', 'Coca-Cola', 42.00, 45),
(4, 'Pepsi Black 600ml', '7501011115590', 'Pepsi', 17.50, 90),
(5, 'Pepsi 600ml NR', '7501011115507', 'Pepsi', 18.00, 100),
(6, 'Sidral Mundet 600ml', '7501055301386', 'Sidral Mundet', 17.00, 60),
(7, 'Sprite Limón 600ml', '7501055301171', 'Sprite', 17.50, 55),
(8, 'Fanta Naranja 600ml', '7501055300600', 'Fanta', 17.50, 50),
(9, 'Jarritos Sabor Ponche 600ml', '7501014500010', 'Jarritos', 14.50, 75),
(10, 'Jarritos Sabor Mandarina 600ml', '7501014500027', 'Jarritos', 14.50, 75),
(11, 'Jarritos Sabor Tamarindo 600ml', '7501014500034', 'Jarritos', 14.50, 75),
(12, 'Peñafiel Agua Mineral 600ml', '7501004100220', 'Peñafiel', 16.50, 85),
(13, 'Peñafiel Naranjada 600ml', '7501004100343', 'Peñafiel', 17.00, 60),
(14, 'Squirt 600ml', '7501004100152', 'Squirt', 17.50, 70),
(15, '7 Up 600ml', '7501011116245', '7 Up', 17.50, 65),
(16, 'Manzanita Sol 600ml', '7501011116177', 'Manzanita Sol', 17.00, 55),
(17, 'Mirinda Naranja 600ml', '7501011115170', 'Mirinda', 17.00, 50),
(18, 'Fresca Toronja 600ml', '7501055300303', 'Fresca', 17.50, 45),
(19, 'Dr Pepper 600ml', '7501004101340', 'Dr Pepper', 19.50, 40),
(20, 'Sangría Casera 600ml', '7501011115316', 'Sangría Casera', 18.50, 35),
(21, 'Coca-Cola Original 3L', '7501055300532', 'Coca-Cola', 48.00, 30),
(22, 'Pepsi 3L', '7501011115538', 'Pepsi', 44.00, 25),
(23, 'Lulú Sabor Manzana 400ml', '7501011115111', 'Lulú', 11.00, 100),
(24, 'Boing Guayaba 500ml', '7501014800011', 'Boing', 16.00, 90),
(25, 'Boing Mango 500ml', '7501014800028', 'Boing', 16.00, 90),
(26, 'Red Bull Energy Drink 250ml', '9002490100070', 'Red Bull', 48.00, 60),
(27, 'Monster Energy 473ml', '0708470123543', 'Monster', 45.00, 55),
(28, 'Volt Blue Energy 473ml', '7501011115444', 'Volt', 22.00, 80),
(29, 'Vive 100 500ml', '7501011115455', 'Vive 100', 18.50, 110),
(30, 'Electrolit Sabor Coco 625ml', '7501004100222', 'Electrolit', 32.50, 70),
(31, 'Electrolit Sabor Fresa 625ml', '7501004100223', 'Electrolit', 32.50, 70),
(32, 'Gatorade Sabor Ponche 1L', '7501011116244', 'Gatorade', 35.00, 50),
(33, 'Powerade Frutas Tropicales 1L', '7501055301172', 'Powerade', 34.50, 45),
(34, 'Ciel Agua Purificada 600ml', '7501055301232', 'Ciel', 12.00, 200),
(35, 'Bonafont Agua Natural 600ml', '7501031120002', 'Bonafont', 13.00, 180),
(36, 'BeLight Limón 1.5L', '7501011115171', 'BeLight', 21.00, 40),
(37, 'Jumex Néctar de Durazno 450ml', '7501011115172', 'Jumex', 18.50, 60),
(38, 'Del Valle Mango 413ml', '7501055301173', 'Del Valle', 17.50, 65),
(39, 'Ameyal Fresa-Kiwi 600ml', '7501011115174', 'Ameyal', 14.00, 50),
(40, 'Topo Chico Agua Mineral 355ml', '7501055301175', 'Topo Chico', 21.00, 40),
(41, 'Sidral Mundet Manzana Verde 600ml', '7501055301176', 'Sidral Mundet', 17.00, 30),
(42, 'Clorets Pastillas 10.5g', '7501011115177', 'Clorets', 11.50, 150),
(43, 'Trident Yerbabuena 4s', '7501011115178', 'Trident', 8.50, 200),
(44, 'Canel''s Goma de Mascar 12s', '7501011115179', 'Canel''s', 6.00, 300),
(45, 'Vero Elotes 16g', '7501011115180', 'Vero', 4.50, 400),
(46, 'Pelon Pelo Rico 30g', '7501011115181', 'Pelon', 12.50, 250),
(47, 'Pulparindo Original 14g', '7501011115182', 'De La Rosa', 6.50, 300),
(48, 'Mazapán De La Rosa 28g', '7501011115183', 'De La Rosa', 8.50, 200),
(49, 'Bubbaloo Fresa 1s', '7501011115184', 'Bubbaloo', 2.00, 500),
(50, 'Tutsi Pop Original 20g', '7501011115185', 'Tutsi', 7.50, 350);

-- =============================================
-- Bloque 2: Continuación Refrescos y Botanas
-- =============================================
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(51, 'Coca-Cola Café 235ml', '7501055301186', 'Coca-Cola', 16.50, 40),
(52, 'Pepsi Lime 600ml', '7501011115187', 'Pepsi', 17.50, 35),
(53, 'Mountain Dew 600ml', '7501011115188', 'Pepsi', 19.50, 25),
(54, 'Sangría Señorial 600ml', '7501011115189', 'Mezgo', 18.00, 45),
(55, 'Sidral Mundet Sangría 600ml', '7501055301190', 'Sidral Mundet', 17.00, 30),
(56, 'Sprite Zero 600ml', '7501055301191', 'Sprite', 17.50, 40),
(57, 'Jarritos Sabor Piña 600ml', '7501014500041', 'Jarritos', 14.50, 50),
(58, 'Jarritos Sabor Limón 600ml', '7501014500058', 'Jarritos', 14.50, 50),
(59, 'Topo Chico Sangría 600ml', '7501055301192', 'Topo Chico', 22.00, 35),
(60, 'Peñafiel Fresa 600ml', '7501004100344', 'Peñafiel', 17.00, 40),
(61, 'Dr Pepper Cherry 600ml', '7501004101345', 'Dr Pepper', 20.00, 20),
(62, 'Coca-Cola Vainilla 355ml', '7501055301193', 'Coca-Cola', 22.50, 15),
(63, 'Squirt Light 600ml', '7501004100153', 'Squirt', 18.50, 25),
(64, 'Sabritas Original Sal 42g', '7501011115194', 'Sabritas', 24.50, 120),
(65, 'Ruffles Queso 45g', '7501011115195', 'Sabritas', 25.50, 100),
(66, 'Doritos Nacho 58g', '7501011115196', 'Sabritas', 26.50, 150),
(67, 'Cheetos Torciditos 52g', '7501011115197', 'Sabritas', 21.50, 130),
(68, 'Tostitos Salsa Verde 65g', '7501011115198', 'Sabritas', 28.50, 80),
(69, 'Fritos Sal y Limón 55g', '7501011115199', 'Sabritas', 22.50, 90),
(70, 'Takis Fuego 56g', '7501011115200', 'Barcel', 24.00, 200),
(71, 'Chips Sal de Mar 42g', '7501011115201', 'Barcel', 27.50, 110),
(72, 'Runners Hot 62g', '7501011115202', 'Barcel', 22.00, 95),
(73, 'Hot Nuts Original 50g', '7501011115203', 'Barcel', 18.50, 140),
(74, 'Cacahuates Sabritas Salado 50g', '7501011115204', 'Sabritas', 19.50, 160),
(75, 'Cacahuates Mafer Japonés 180g', '7501011115205', 'Mafer', 55.00, 40),
(76, 'Takis Original 56g', '7501011115206', 'Barcel', 24.00, 100),
(77, 'Karameladas Sabritas 50g', '7501011115207', 'Sabritas', 21.00, 60),
(78, 'Pake-T-Xo Sabritas 110g', '7501011115208', 'Sabritas', 55.00, 50),
(79, 'Sabritones 60g', '7501011115209', 'Sabritas', 22.50, 110),
(80, 'Churrumais con Limón 65g', '7501011115210', 'Sabritas', 18.50, 120),
(81, 'Takis Blue Heat 56g', '7501011115211', 'Barcel', 25.00, 150),
(82, 'Chips Jalapeño 42g', '7501011115212', 'Barcel', 27.50, 90),
(83, 'Totis Donitas Sal y Limón 25g', '7501011115213', 'Totis', 10.50, 200),
(84, 'Que Totis Salsa Inglesa 30g', '7501011115214', 'Totis', 11.50, 180),
(85, 'Palomitas ACT II Mantequilla 80g', '7501011115215', 'ACT II', 23.50, 70),
(86, 'Palomitas Sabritas Chile Limón 45g', '7501011115216', 'Sabritas', 22.00, 60),
(87, 'Cheetos Puffs 42g', '7501011115217', 'Sabritas', 21.50, 100),
(88, 'Rancheritos 50g', '7501011115218', 'Sabritas', 21.50, 120),
(89, 'Crujitos Hot 50g', '7501011115219', 'Sabritas', 21.50, 80),
(90, 'Doritos Dinamita Flamin Hot 56g', '7501011115220', 'Sabritas', 26.50, 140),
(91, 'Chips Adobadas 42g', '7501011115221', 'Barcel', 27.50, 70),
(92, 'Cacahuates Barcel Enchilados 50g', '7501011115222', 'Barcel', 19.50, 130),
(93, 'Big Mix Original 100g', '7501011115223', 'Barcel', 42.00, 50),
(94, 'Leo Papas Sal 40g', '7501011115224', 'Leo', 19.50, 90),
(95, 'Kiyakis Japonés 50g', '7501011115225', 'Barcel', 18.50, 150),
(96, 'Cheetos Flamin Hot 52g', '7501011115226', 'Sabritas', 22.50, 200),
(97, 'Doritos Pizzerola 58g', '7501011115227', 'Sabritas', 26.50, 90),
(98, 'Fritos Chorizo 55g', '7501011115228', 'Sabritas', 22.50, 60),
(99, 'Tostitos Flamin Hot 65g', '7501011115229', 'Sabritas', 28.50, 70),
(100, 'Sabritas Flamin Hot 42g', '7501011115230', 'Sabritas', 25.50, 80);

-- =============================================
-- Bloque 3: Botanas Restantes y Lácteos
-- =============================================
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(101, 'Chips Queso y Jalapeño 170g', '7501011115231', 'Barcel', 62.00, 30),
(102, 'Doritos Nacho Mega 245g', '7501011115232', 'Sabritas', 78.50, 20),
(103, 'Sabritas Sal Mega 170g', '7501011115233', 'Sabritas', 68.00, 25),
(104, 'Ruffles Queso Mega 185g', '7501011115234', 'Sabritas', 72.50, 20),
(105, 'Takis Fuego Mega 280g', '7501011115235', 'Barcel', 65.00, 35),
(106, 'Cacahuates Mafer Sal de Mar 180g', '7501011115236', 'Mafer', 58.00, 40),
(107, 'Hot Nuts Fuego 50g', '7501011115237', 'Barcel', 19.50, 100),
(108, 'Golden Nuts Japonés 50g', '7501011115238', 'Barcel', 17.50, 120),
(109, 'Papas Caseras Sabritas 45g', '7501011115239', 'Sabritas', 26.50, 60),
(110, 'Que Totis Chile Limón 110g', '7501011115240', 'Totis', 28.50, 50),
(111, 'Pop Karameladas 60g', '7501011115241', 'Sabritas', 28.50, 45),
(112, 'Cheetos Colmilitos 50g', '7501011115242', 'Sabritas', 21.00, 90),
(113, 'Takis Zombie 56g', '7501011115243', 'Barcel', 25.00, 60),
(114, 'Leche Lala Entera 1L', '7501011115244', 'Lala', 28.50, 150),
(115, 'Leche Lala Deslactosada 1L', '7501011115245', 'Lala', 30.50, 140),
(116, 'Leche Alpura Clásica 1L', '7501011115246', 'Alpura', 27.50, 130),
(117, 'Leche Alpura Deslactosada 1L', '7501011115247', 'Alpura', 29.50, 120),
(118, 'Leche Santa Clara Entera 1L', '7501055301194', 'Santa Clara', 34.00, 80),
(119, 'Yoghurt Lala Fresa Beber 220g', '7501011115249', 'Lala', 14.50, 100),
(120, 'Yoghurt Danone Fresa Beber 220g', '7501011115250', 'Danone', 13.50, 90),
(121, 'Yoplait Griego Natural 145g', '7501011115251', 'Yoplait', 19.50, 60),
(122, 'Yakult Original 80ml', '7501011115252', 'Yakult', 11.50, 250),
(123, 'Queso Panela Lala 400g', '7501011115253', 'Lala', 82.00, 40),
(124, 'Mantequilla Lala con Sal 90g', '7501011115254', 'Lala', 22.50, 70),
(125, 'Media Crema Nestle 190g', '7501011115255', 'Nestle', 18.50, 110),
(126, 'Yoghurt Nutrileche Fresa 220g', '7501011115256', 'Nutrileche', 10.50, 80),
(127, 'Leche Carnation Clavel 360g', '7501011115257', 'Nestle', 26.50, 130),
(128, 'Leche Condensada La Lechera 375g', '7501011115258', 'Nestle', 32.00, 100),
(129, 'Queso Oaxaca Alpura 200g', '7501011115259', 'Alpura', 55.00, 50),
(130, 'Yoghurt Chobani Fresa 150g', '7501011115260', 'Chobani', 28.50, 40),
(131, 'Activia Ciruela Pasa 225g', '7501011115261', 'Danone', 16.50, 70),
(132, 'Leche Nido FortiCrece 360g', '7501011115262', 'Nestle', 85.00, 45),
(133, 'Chiquitín Fresa 42g', '7501011115263', 'Danone', 8.50, 120),
(134, 'Danonino Fresa 42g', '7501011115264', 'Danone', 9.50, 150),
(135, 'Leche Hershey Chocolate 236ml', '7501011115265', 'Hershey', 16.50, 100),
(136, 'Leche Santa Clara Vainilla 250ml', '7501055301195', 'Santa Clara', 18.00, 60),
(137, 'Leche Alpura Frut Fresa 250ml', '7501011115267', 'Alpura', 14.50, 90),
(138, 'Crema Alpura Acidificada 200ml', '7501011115268', 'Alpura', 21.00, 85),
(139, 'Margarina Primavera 200g', '7501011115269', 'Primavera', 28.50, 60),
(140, 'Leche Lala Light 1L', '7501011115270', 'Lala', 30.50, 70),
(141, 'Yoghurt Lala Griego Fresa 120g', '7501011115271', 'Lala', 17.50, 50),
(142, 'Leche Nutrileche 1L', '7501011115272', 'Nutrileche', 22.50, 180),
(143, 'Petit Suisse Alpura Fresa 42g', '7501011115273', 'Alpura', 7.50, 130),
(144, 'Leche Silk Almendra 1L', '7501011115274', 'Silk', 52.00, 40),
(145, 'Leche AdeS Soya Natural 1L', '7501055301196', 'AdeS', 38.50, 45),
(146, 'Queso Americano Lala 144g', '7501011115276', 'Lala', 24.50, 100),
(147, 'Yoghurt DanUp Fresa 450g', '7501011115277', 'Danone', 24.50, 80),
(148, 'Leche Santa Clara Chocolate 1L', '7501055301197', 'Santa Clara', 42.00, 30),
(149, 'Yakult LT 80ml', '7501011115279', 'Yakult', 13.00, 100),
(150, 'Queso Philadelphia 190g', '7501011115280', 'Kraft', 45.50, 90);

-- =============================================
-- Bloque 4: Panadería y Abarrotes
-- =============================================
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(151, 'Pan Blanco Bimbo Grande 680g', '7501000111206', 'Bimbo', 54.50, 100),
(152, 'Pan Integral Bimbo Grande 620g', '7501000111213', 'Bimbo', 58.50, 80),
(153, 'Pan Bimbo Cero Cero 610g', '7501000111220', 'Bimbo', 68.00, 45),
(154, 'Pan Tostado Bimbo Clásico 210g', '7501000111237', 'Bimbo', 38.50, 60),
(155, 'Donas Bimbo Espolvoreadas 4s', '7501000111244', 'Bimbo', 25.50, 70),
(156, 'Mantecadas Bimbo Vainilla 4s', '7501000111251', 'Bimbo', 28.50, 75),
(157, 'Nito Bimbo 1s', '7501000111268', 'Bimbo', 22.00, 110),
(158, 'Gansito Marinela 50g', '7501000111275', 'Marinela', 23.50, 150),
(159, 'Pingüinos Marinela 2s', '7501000111282', 'Marinela', 28.50, 120),
(160, 'Choco Roles Marinela 2s', '7501000111299', 'Marinela', 28.50, 100),
(161, 'Barritas Marinela Fresa 75g', '7501000111305', 'Marinela', 24.50, 90),
(162, 'Galletas Marías Gamesa 170g', '7501000111312', 'Gamesa', 19.50, 200),
(163, 'Galletas Saladitas Gamesa 186g', '7501000111329', 'Gamesa', 26.50, 130),
(164, 'Galletas Emperador Chocolate 101g', '7501000111336', 'Gamesa', 22.50, 150),
(165, 'Galletas Oreo Original 114g', '7501000111343', 'Oreo', 24.50, 140),
(166, 'Tortillinas Tía Rosa 12s', '7501000111350', 'Tía Rosa', 32.50, 90),
(167, 'Doraditas Tía Rosa 4s', '7501000111367', 'Tía Rosa', 28.50, 60),
(168, 'Pan Molido Bimbo Clásico 175g', '7501000111374', 'Bimbo', 26.50, 85),
(169, 'Bimbuñuelos Bimbo 6s', '7501000111381', 'Bimbo', 28.50, 55),
(170, 'Submarinos Marinela Vainilla 3s', '7501000111398', 'Marinela', 25.50, 70),
(171, 'Polvorones Marinela 113g', '7501000111404', 'Marinela', 22.50, 80),
(172, 'Canelitas Marinela 120g', '7501000111411', 'Marinela', 22.50, 80),
(173, 'Galletas Ritz Original 89g', '7501000111428', 'Ritz', 18.50, 100),
(174, 'Galletas Chokis Chocolate 57g', '7501000111435', 'Gamesa', 18.50, 120),
(175, 'Galletas Triki-Trakes 104g', '7501000111442', 'Marinela', 21.50, 95),
(176, 'Cupcakes Bimbo Vainilla 2s', '7501000111459', 'Bimbo', 22.50, 65),
(177, 'Panqué Bimbo Nuez 255g', '7501000111466', 'Bimbo', 68.00, 40),
(178, 'Roles Bimbo Canela/Pasas 6s', '7501000111473', 'Bimbo', 42.50, 50),
(179, 'Bollos Bimbo para Hamburguesa 8s', '7501000111480', 'Bimbo', 58.50, 45),
(180, 'Medias Noches Bimbo 8s', '7501000111497', 'Bimbo', 52.00, 60),
(181, 'Arroz SOS Blanco 900g', '7501000111503', 'SOS', 35.50, 120),
(182, 'Frijol Isadora Mayocoba Refrito 430g', '7501000111510', 'Isadora', 26.50, 140),
(183, 'Aceite Capullo 1L', '7501000111527', 'Capullo', 58.00, 90),
(184, 'Aceite Nutrioli 1L', '7501000111534', 'Nutrioli', 52.00, 100),
(185, 'Atún Herdez en Agua 130g', '7501000111541', 'Herdez', 22.50, 200),
(186, 'Atún Dolores en Aceite 130g', '7501000111558', 'Dolores', 21.50, 180),
(187, 'Pasta La Moderna Espagueti 200g', '7501000111565', 'La Moderna', 11.50, 300),
(188, 'Pasta La Moderna Codo No. 2 200g', '7501000111572', 'La Moderna', 11.50, 250),
(189, 'Puré de Tomate Del Fuerte 210g', '7501000111589', 'Del Fuerte', 9.50, 280),
(190, 'Chiles Jalapeños La Costeña 220g', '7501000111596', 'La Costeña', 18.50, 150),
(191, 'Salsa Valentina Amarilla 370ml', '7501000111602', 'Valentina', 16.50, 200),
(192, 'Salsa Búfalo Clásica 150g', '7501000111619', 'Búfalo', 14.50, 120),
(193, 'Mayonesa McCormick con Limón 190g', '7501000111626', 'McCormick', 32.50, 110),
(194, 'Mostaza McCormick 115g', '7501000111633', 'McCormick', 18.50, 90),
(195, 'Catsup Del Monte 320g', '7501000111640', 'Del Monte', 24.50, 100),
(196, 'Café Nescafé Clásico 42g', '7501000111657', 'Nescafé', 42.00, 150),
(197, 'Azúcar Zulka Morena 1kg', '7501000111664', 'Zulka', 38.50, 120),
(198, 'Sal La Fina 1kg', '7501000111671', 'La Fina', 22.50, 100),
(199, 'Caldo de Pollo Knorr 8 Cubos', '7501000111688', 'Knorr', 18.50, 200),
(200, 'Chocolate Abuelita 90g 1 Tablilla', '7501000111695', 'Nestle', 19.50, 150);

-- =============================================
-- Bloque 5: Abarrotes e Higiene Personal
-- =============================================
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(201, 'Maseca Harina Maíz 1kg', '7501000111701', 'Maseca', 24.50, 200),
(202, 'Harina Selecta Trigo 1kg', '7501000111718', 'Selecta', 22.50, 150),
(203, 'Avena Quaker Quick Oats 475g', '7501000111725', 'Quaker', 45.00, 80),
(204, 'Cereal Zucaritas Kellogg''s 300g', '7501000111732', 'Kellogg''s', 52.00, 70),
(205, 'Corn Flakes Kellogg''s 150g', '7501000111749', 'Kellogg''s', 32.00, 90),
(206, 'Miel Carlota 150g', '7501000111756', 'Carlota', 38.50, 60),
(207, 'Mermelada McCormick Fresa 270g', '7501000111763', 'McCormick', 35.50, 75),
(208, 'Chocolate Carlos V 1s', '7501000111770', 'Nestle', 12.50, 200),
(209, 'Galletas Quaker Avena Frutos Rojos 60g', '7501000111787', 'Quaker', 22.50, 100),
(210, 'Palomita ACT II Microondas Natural 80g', '7501000111794', 'ACT II', 19.50, 120),
(211, 'Consomé de Pollo Knorr 360g', '7501000111800', 'Knorr', 65.00, 50),
(212, 'Salsa Maggi 100ml', '7501000111817', 'Maggi', 32.50, 80),
(213, 'Salsa Inglesa Crosse & Blackwell 145ml', '7501000111824', 'Nestle', 34.50, 70),
(214, 'Vinagre Blanco La Costeña 530ml', '7501000111831', 'La Costeña', 18.50, 100),
(215, 'Granola Kellogg''s Gran-Nola 300g', '7501000111848', 'Kellogg''s', 48.00, 55),
(216, 'Jabón Zote Blanco 400g', '7501000111855', 'Zote', 24.50, 180),
(217, 'Detergente Roma 500g', '7501000111862', 'Roma', 22.50, 150),
(218, 'Detergente Ariel Power Gel 1L', '7501000111879', 'Ariel', 58.00, 70),
(219, 'Suavizante Downy Libre Enjuague 700ml', '7501000111886', 'Downy', 35.50, 90),
(220, 'Cloro Cloralex El Rendidor 950ml', '7501000111893', 'Cloralex', 19.50, 200),
(221, 'Limpiador Fabuloso Fresca Lavanda 1L', '7501000111909', 'Fabuloso', 24.50, 140),
(222, 'Jabón de Tocador Palmolive Naturae 120g', '7501000111916', 'Palmolive', 18.50, 250),
(223, 'Jabón Dove Original 135g', '7501000111923', 'Dove', 28.50, 100),
(224, 'Crema Dental Colgate Triple Acción 75ml', '7501000111930', 'Colgate', 32.50, 200),
(225, 'Crema Dental Colgate Total 12 100ml', '7501000111947', 'Colgate', 58.00, 120),
(226, 'Shampoo Pantene Restauración 400ml', '7501000111954', 'Pantene', 72.00, 80),
(227, 'Shampoo Head & Shoulders Limpieza Profunda 375ml', '7501000111961', 'H&S', 85.00, 70),
(228, 'Desodorante Speed Stick Men 50g', '7501000111978', 'Speed Stick', 45.00, 100),
(229, 'Desodorante Lady Speed Stick 45g', '7501000111985', 'Lady Speed Stick', 45.00, 90),
(230, 'Papel Higiénico Regio Luxury 4 Rollos', '7501000111992', 'Regio', 38.50, 150),
(231, 'Papel Higiénico Cottonelle 4 Rollos', '7501000112005', 'Cottonelle', 42.50, 120),
(232, 'Servilletas Pétalo 100s', '7501000112012', 'Pétalo', 28.50, 180),
(233, 'Toallas Femeninas Kotex Nocturna 10s', '7501000112029', 'Kotex', 48.00, 110),
(234, 'Toallitas Húmedas Huggies Supreme 80s', '7501000112036', 'Huggies', 55.00, 90),
(235, 'Rastrillo Gillette Prestobarba 3 2s', '7501000112043', 'Gillette', 45.00, 130),
(236, 'Gel Ego Force 250ml', '7501000112050', 'Ego', 32.00, 85),
(237, 'Jabón Líquido Palmolive Aqualis 221ml', '7501000112067', 'Palmolive', 28.50, 100),
(238, 'Crema Líquida Nivea Milk Nutritiva 400ml', '7501000112074', 'Nivea', 78.50, 60),
(239, 'Talco para Pies Mexsana 150g', '7501000112081', 'Mexsana', 55.00, 70),
(240, 'Cepillo Dental Colgate Premier 1s', '7501000112098', 'Colgate', 16.50, 150),
(241, 'Enjuague Bucal Listerine Original 250ml', '7501000112104', 'Listerine', 58.00, 80),
(242, 'Jabón para Trastes Salvo Limón 750ml', '7501000112111', 'Salvo', 42.50, 130),
(243, 'Fibras para Trastes Scotch-Brite 2s', '7501000112128', '3M', 22.50, 160),
(244, 'Toallas de Cocina Regio 1 Rollo', '7501000112135', 'Regio', 24.50, 140),
(245, 'Insecticida Raid Hogar y Plantas 400ml', '7501000112142', 'Raid', 85.00, 50),
(246, 'Velas Veladora de Vaso 1s', '7501000112159', 'Genérico', 18.50, 200),
(247, 'Pilas Duracell AA 4s', '041333000715', 'Duracell', 125.00, 60),
(248, 'Focos LED Philips 9W 1s', '7501000112173', 'Philips', 38.50, 100),
(249, 'Encendedor Bic Grande 1s', '7501000112180', 'Bic', 18.50, 150),
(250, 'Escoba Económica 1s', '7501000112197', 'Genérico', 45.00, 40);

    -- Finalizar inserción de identidad
    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    -- Reseed para sincronizar con el último registro (250)
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    COMMIT TRANSACTION;
    PRINT 'Carga masiva completada exitosamente (250 productos).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR en la carga masiva: ' + ERROR_MESSAGE();
    THROW;
END CATCH;
GO

