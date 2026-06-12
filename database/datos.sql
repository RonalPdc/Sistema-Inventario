-- DML - Datos de Prueba para el Sistema de Gestión de Inventario

-- 1. Insertar 5 Categorías
INSERT INTO Categorias (Nombre, Descripcion, FechaCreacion, Activo) VALUES
('Electrónica', 'Dispositivos electrónicos, teléfonos inteligentes, laptops y accesorios.', GETDATE(), 1),
('Electrodomésticos', 'Equipos para el hogar como neveras, estufas y lavadoras.', GETDATE(), 1),
('Oficina', 'Artículos de papelería, escritorios, sillas y suministros de oficina.', GETDATE(), 1),
('Alimentos', 'Productos alimenticios enlatados, bebidas y despensa en general.', GETDATE(), 1),
('Limpieza', 'Productos químicos y herramientas para limpieza del hogar e industrial.', GETDATE(), 1);

-- 2. Insertar 5 Suplidores (Teléfonos con formato dominicano: 809/829/849-XXX-XXXX)
INSERT INTO Suplidores (NombreEmpresa, NombreContacto, Telefono, Email, SitioWeb, FechaCreacion, Activo) VALUES
('Distribuidora Corripio', 'Manuel Corripio', '809-539-1515', 'contacto@corripio.com.do', 'https://www.corripio.com.do', GETDATE(), 1),
('Importadora Trébol', 'Ana Martínez', '829-234-5678', 'ventas@trebol.com.do', NULL, GETDATE(), 1),
('Suministros del Caribe', 'Carlos Gómez', '849-876-5432', 'carlos@suministroscaribe.com', 'https://www.suministroscaribe.com', GETDATE(), 1),
('Almacenes El Nacional', 'Sofía Rodríguez', '809-472-2444', 'srodriguez@elnacional.com.do', 'https://www.elnacional.com.do', GETDATE(), 1),
('Química Dominicana', 'Luis Pérez', '829-999-1111', 'lperez@quimidom.com', 'https://www.quimidom.com', GETDATE(), 1);

-- 3. Insertar 20 Productos
-- CategoriaId: 1 (Electrónica), 2 (Electrodomésticos), 3 (Oficina), 4 (Alimentos), 5 (Limpieza)
-- SuplidorId: 1 (Corripio), 2 (Trébol), 3 (Caribe), 4 (El Nacional), 5 (Química Dom)
INSERT INTO Productos (Nombre, PrecioUnitario, CategoriaId, SuplidorId, FechaCreacion, Activo) VALUES
-- Electrónica
('Televisor Smart LED 55"', 25000.00, 1, 1, GETDATE(), 1),
('Laptop Core i5 8GB RAM', 35000.00, 1, 3, GETDATE(), 1),
('Teléfono Inteligente Android', 12500.00, 1, 2, GETDATE(), 1),
('Mouse Inalámbrico USB', 650.00, 1, 3, GETDATE(), 1),
('Teclado Mecánico RGB', 2100.00, 1, 3, GETDATE(), 1),

-- Electrodomésticos
('Nevera No Frost 14p', 45000.00, 2, 1, GETDATE(), 1),
('Estufa de Gas 4 Hornillas', 18500.00, 2, 1, GETDATE(), 1),
('Microondas Digital 20L', 5200.00, 2, 1, GETDATE(), 1),
('Licuadora de 3 Velocidades', 2300.00, 2, 2, GETDATE(), 1),

-- Oficina
('Escritorio de Madera 1.20m', 6800.00, 3, 2, GETDATE(), 1),
('Silla Ejecutiva Ergonómica', 8500.00, 3, 3, GETDATE(), 1),
('Caja de Resma de Papel A4', 1800.00, 3, 3, GETDATE(), 1),
('Grapadora Metálica de Oficina', 350.00, 3, 2, GETDATE(), 1),

-- Alimentos
('Arroz Premium 10 Lbs', 380.00, 4, 4, GETDATE(), 1),
('Aceite de Cocina 1 Galón', 650.00, 4, 4, GETDATE(), 1),
('Caja de Leche UHT 12 Uds', 960.00, 4, 4, GETDATE(), 1),
('Café Molido Dominicano 1 Lb', 280.00, 4, 4, GETDATE(), 1),

-- Limpieza
('Cloro Líquido 1 Galón', 150.00, 5, 5, GETDATE(), 1),
('Detergente en Polvo 5 Kg', 480.00, 5, 5, GETDATE(), 1),
('Desinfectante de Lavanda 1 Galón', 220.00, 5, 5, GETDATE(), 1);
