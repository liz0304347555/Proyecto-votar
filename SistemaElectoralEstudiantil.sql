Create database SistemaEletoralEstudiantil


-- Tabla de Usuarios
CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Matricula NVARCHAR(50) UNIQUE NOT NULL,
    Curso NVARCHAR(50),
    Seccion NVARCHAR(10),
    Rol NVARCHAR(20) CHECK (Rol IN ('Admin','Profesor','Estudiante')),
    Usuario NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL
);

-- Tabla de Padrón Electoral
CREATE TABLE Padron (
    IdPadron INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(200)
);

-- Tabla de Planchas
CREATE TABLE Planchas (
    IdPlancha INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Logo NVARCHAR(200) NULL, -- ruta o URL
    Descripcion NVARCHAR(200)
);

-- Tabla de Votaciones
CREATE TABLE Votaciones (
    IdVotacion INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    FechaInicio DATETIME NOT NULL,
    FechaFin DATETIME NOT NULL,
    IdPadron INT NOT NULL,
    FOREIGN KEY (IdPadron) REFERENCES Padron(IdPadron)
);

-- Relación entre Votaciones y Planchas
CREATE TABLE VotacionPlanchas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdVotacion INT NOT NULL,
    IdPlancha INT NOT NULL,
    FOREIGN KEY (IdVotacion) REFERENCES Votaciones(IdVotacion),
    FOREIGN KEY (IdPlancha) REFERENCES Planchas(IdPlancha)
);

-- Tabla de Candidatos
CREATE TABLE Candidatos (
    IdCandidato INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Cargo NVARCHAR(50) NOT NULL,
    IdPlancha INT NOT NULL,
    FOREIGN KEY (IdPlancha) REFERENCES Planchas(IdPlancha)
);

-- Tabla de Votos
CREATE TABLE Votos (
    IdVoto INT PRIMARY KEY IDENTITY(1,1),
    IdUsuario INT NOT NULL,
    IdVotacion INT NOT NULL,
    IdPlancha INT NULL,
    EsNulo BIT DEFAULT 0,
    Fecha DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    FOREIGN KEY (IdVotacion) REFERENCES Votaciones(IdVotacion),
    FOREIGN KEY (IdPlancha) REFERENCES Planchas(IdPlancha)
);


--Usuarios--
INSERT INTO Usuarios (Nombre, Matricula, Curso, Seccion, Rol, Usuario, Password) VALUES
('Carlos Alberto Ramirez','A0001','Académico','A1','Admin','admin','admin123'),
('Ana Maria Lopez','P0001','Informática','A1','Profesor','ana.lopez','1234'),
('Luis Fernando Perez','P0002','Gestión','A2','Profesor','luis.perez','1234'),
('Marta Elena Gomez','P0003','Gastronomía','B1','Profesor','marta.gomez','1234'),
('Jose Antonio Diaz','P0004','Música','B2','Profesor','jose.diaz','1234'),
('Elena Patricia Ruiz','P0005','Electrónica','C1','Profesor','elena.ruiz','1234'),
('Juan Carlos Martinez','E0001','Informática','A1','Estudiante','user1','1234'),
('Maria Fernanda Rodriguez','E0002','Gestión','A2','Estudiante','user2','1234'),
('Pedro Luis Sanchez','E0003','Gastronomía','B1','Estudiante','user3','1234'),
('Laura Beatriz Gomez','E0004','Música','B2','Estudiante','user4','1234'),
('Andres Felipe Cruz','E0005','Electrónica','C1','Estudiante','user5','1234'),
('Sofia Alexandra Herrera','E0006','Académico','C2','Estudiante','user6','1234'),
('Diego Armando Torres','E0007','Informática','A1','Estudiante','user7','1234'),
('Camila Andrea Flores','E0008','Gestión','A2','Estudiante','user8','1234'),
('Daniel Esteban Morales','E0009','Gastronomía','B1','Estudiante','user9','1234'),
('Valeria Nicole Castro','E0010','Música','B2','Estudiante','user10','1234'),
('Jorge Luis Reyes','E0011','Electrónica','C1','Estudiante','user11','1234'),
('Paola Andrea Medina','E0012','Académico','C2','Estudiante','user12','1234'),
('Miguel Angel Vargas','E0013','Informática','A1','Estudiante','user13','1234'),
('Daniela Sofia Rojas','E0014','Gestión','A2','Estudiante','user14','1234'),
('Kevin Alexander Ortiz','E0015','Gastronomía','B1','Estudiante','user15','1234'),
('Natalia Beatriz Silva','E0016','Música','B2','Estudiante','user16','1234'),
('Ricardo Jose Peña','E0017','Electrónica','C1','Estudiante','user17','1234'),
('Alejandra Lucia Vega','E0018','Académico','C2','Estudiante','user18','1234'),
('Fernando David Castillo','E0019','Informática','A1','Estudiante','user19','1234'),
('Gabriela Andrea Navarro','E0020','Gestión','A2','Estudiante','user20','1234'),
('Samuel Antonio Guerrero','E0021','Gastronomía','B1','Estudiante','user21','1234'),
('Isabella Fernanda Ramos','E0022','Música','B2','Estudiante','user22','1234'),
('Oscar Eduardo Mendoza','E0023','Electrónica','C1','Estudiante','user23','1234'),
('Lucia Fernanda Castro','E0024','Académico','C2','Estudiante','user24','1234'),
('Victor Manuel Herrera','E0025','Informática','A1','Estudiante','user25','1234'),
('Carolina Beatriz Soto','E0026','Gestión','A2','Estudiante','user26','1234'),
('Julian Andres Paredes','E0027','Gastronomía','B1','Estudiante','user27','1234'),
('Mariana Lopez Diaz','E0028','Música','B2','Estudiante','user28','1234'),
('Eduardo Jose Cabrera','E0029','Electrónica','C1','Estudiante','user29','1234'),
('Daniela Andrea Salazar','E0030','Académico','C2','Estudiante','user30','1234'),
('Luis Angel Moreno','E0031','Informática','A1','Estudiante','user31','1234'),
('Andrea Valentina Campos','E0032','Gestión','A2','Estudiante','user32','1234'),
('Cristian David Romero','E0033','Gastronomía','B1','Estudiante','user33','1234'),
('Paula Andrea Herrera','E0034','Música','B2','Estudiante','user34','1234'),
('Jose Luis Gutierrez','E0035','Electrónica','C1','Estudiante','user35','1234'),
('Camila Fernanda Duarte','E0036','Académico','C2','Estudiante','user36','1234'),
('Angel David Rivas','E0037','Informática','A1','Estudiante','user37','1234'),
('Santiago Perez Molina','E0038','Gestión','A2','Estudiante','user38','1234'),
('Valentina Ruiz Castro','E0039','Gastronomía','B1','Estudiante','user39','1234'),
('Sebastian Torres Diaz','E0040','Música','B2','Estudiante','user40','1234'),
('Javier Eduardo Flores','E0041','Electrónica','C1','Estudiante','user41','1234'),
('Natalia Andrea Vega','E0042','Académico','C2','Estudiante','user42','1234'),
('Carlos Andres Peña','E0043','Informática','A1','Estudiante','user43','1234'),
('Fernanda Lopez Castillo','E0044','Gestión','A2','Estudiante','user44','1234'),
('Diego Fernando Ramos','E0045','Gastronomía','B1','Estudiante','user45','1234'),
('Lucia Andrea Morales','E0046','Música','B2','Estudiante','user46','1234'),
('Kevin Jose Herrera','E0047','Electrónica','C1','Estudiante','user47','1234'),
('Paola Fernanda Cruz','E0048','Académico','C2','Estudiante','user48','1234'),
('Miguel Andres Navarro','E0049','Informática','A1','Estudiante','user49','1234'),
('Sofia Valentina Diaz','E0050','Gestión','A2','Estudiante','user50','1234'),
('Juan Esteban Castillo','E0051','Gastronomía','B1','Estudiante','user51','1234'),
('Daniela Fernanda Torres','E0052','Música','B2','Estudiante','user52','1234'),
('Luis Fernando Vega','E0053','Electrónica','C1','Estudiante','user53','1234'),
('Carolina Andrea Reyes','E0054','Académico','C2','Estudiante','user54','1234'),
('Andres David Rojas','E0055','Informática','A1','Estudiante','user55','1234'),
('Valeria Fernanda Medina','E0056','Gestión','A2','Estudiante','user56','1234'),
('Cristian Andres Castro','E0057','Gastronomía','B1','Estudiante','user57','1234'),
('Paula Andrea Mendoza','E0058','Música','B2','Estudiante','user58','1234'),
('Ricardo Andres Silva','E0059','Electrónica','C1','Estudiante','user59','1234'),
('Maria Jose Navarro','E0060','Académico','C2','Estudiante','user60','1234'),
('Sebastian Andres Perez','E0061','Informática','A1','Estudiante','user61','1234'),
('Lucia Fernanda Castillo','E0062','Gestión','A2','Estudiante','user62','1234'),
('Daniel Andres Herrera','E0063','Gastronomía','B1','Estudiante','user63','1234'),
('Sofia Andrea Ramos','E0064','Música','B2','Estudiante','user64','1234'),
('Kevin Andres Diaz','E0065','Electrónica','C1','Estudiante','user65','1234'),
('Natalia Fernanda Cruz','E0066','Académico','C2','Estudiante','user66','1234'),
('Juan David Morales','E0067','Informática','A1','Estudiante','user67','1234'),
('Camila Andrea Perez','E0068','Gestión','A2','Estudiante','user68','1234'),
('Diego Andres Silva','E0069','Gastronomía','B1','Estudiante','user69','1234'),
('Valentina Andrea Vega','E0070','Música','B2','Estudiante','user70','1234'),
('Miguel Andres Torres','E0071','Electrónica','C1','Estudiante','user71','1234'),
('Laura Fernanda Rojas','E0072','Académico','C2','Estudiante','user72','1234'),
('Carlos Andres Medina','E0073','Informática','A1','Estudiante','user73','1234'),
('Daniela Andrea Castro','E0074','Gestión','A2','Estudiante','user74','1234'),
('Andres Felipe Navarro','E0075','Gastronomía','B1','Estudiante','user75','1234'),
('Sofia Fernanda Perez','E0076','Música','B2','Estudiante','user76','1234'),
('Jose Andres Herrera','E0077','Electrónica','C1','Estudiante','user77','1234'),
('Paola Andrea Silva','E0078','Académico','C2','Estudiante','user78','1234'),
('Fernando Andres Cruz','E0079','Informática','A1','Estudiante','user79','1234'),
('Gabriela Fernanda Diaz','E0080','Gestión','A2','Estudiante','user80','1234'),
('Luis Andres Morales','E0081','Gastronomía','B1','Estudiante','user81','1234'),
('Valeria Andrea Herrera','E0082','Música','B2','Estudiante','user82','1234'),
('Jorge Andres Vega','E0083','Electrónica','C1','Estudiante','user83','1234'),
('Natalia Andrea Perez','E0084','Académico','C2','Estudiante','user84','1234'),
('Sebastian Andres Rivas','E0085','Informática','A1','Estudiante','user85','1234'),
('Lucia Andrea Medina','E0086','Gestión','A2','Estudiante','user86','1234'),
('Daniel Andres Castillo','E0087','Gastronomía','B1','Estudiante','user87','1234'),
('Sofia Andrea Torres','E0088','Música','B2','Estudiante','user88','1234'),
('Kevin Andres Navarro','E0089','Electrónica','C1','Estudiante','user89','1234'),
('Maria Fernanda Cruz','E0090','Académico','C2','Estudiante','user90','1234'),
('Juan Andres Perez','E0091','Informática','A1','Estudiante','user91','1234'),
('Daniela Andrea Rojas','E0092','Gestión','A2','Estudiante','user92','1234'),
('Luis Fernando Herrera','E0093','Gastronomía','B1','Estudiante','user93','1234'),
('Camila Fernanda Diaz','E0094','Música','B2','Estudiante','user94','1234');

--Padron electoral--
INSERT INTO Padron (Nombre, Descripcion) VALUES
('Padron General','Todos los estudiantes habilitados para votar'),
('Informática A1','Estudiantes del curso Informática sección A1'),
('Informática A2','Estudiantes del curso Informática sección A2'),
('Gestión A1','Estudiantes del curso Gestión sección A1'),
('Gestión A2','Estudiantes del curso Gestión sección A2'),
('Gastronomía B1','Estudiantes del curso Gastronomía sección B1'),
('Gastronomía B2','Estudiantes del curso Gastronomía sección B2'),
('Música B1','Estudiantes del curso Música sección B1'),
('Música B2','Estudiantes del curso Música sección B2'),
('Electrónica C1','Estudiantes del curso Electrónica sección C1'),
('Electrónica C2','Estudiantes del curso Electrónica sección C2'),
('Académico C1','Estudiantes del curso Académico sección C1'),
('Académico C2','Estudiantes del curso Académico sección C2'),
('Profesores','Personal docente habilitado para votar'),
('Administrativos','Personal administrativo habilitado para votar');

--Planchas--
INSERT INTO Planchas (Nombre, Logo, Descripcion) VALUES
('Innovación Estudiantil', Null,'Propuestas enfocadas en tecnología y modernización'),
('Jóvenes al Poder', Null,'Participación activa y liderazgo juvenil'),
('Unión Académica', Null,'Mejorar el rendimiento y apoyo estudiantil'),
('Futuro Seguro', Null,'Seguridad y bienestar en la institución'),
('Voz Estudiantil', Null,'Representar las ideas de todos los estudiantes'),
('Cambio Positivo', Null,'Impulsar cambios positivos en la escuela'),
('Generación Líder', Null,'Formar líderes responsables'),
('Acción Estudiantil', Null,'Soluciones rápidas y efectivas'),
('Progreso Joven', Null,'Desarrollo académico y personal'),
('Alianza Escolar', Null,'Trabajo en equipo y unión estudiantil');

INSERT INTO VotacionPlanchas (IdVotacion, IdPlancha) VALUES
(1,1),(1,2),(1,3),(1,4),(1,5),(1,6),(1,7),(1,8),(1,9),(1,10),

(2,1),(2,3),(2,5),(2,7),
(3,1),(3,2),(3,3),
(4,2),(4,4),(4,6),
(5,2),(5,4),(5,6),(5,8),

(6,1),(6,4),(6,7),
(7,3),(7,6),(7,9),

(8,2),(8,5),(8,8),
(9,3),(9,5),(9,9),

(10,2),(10,6),(10,10),
(11,1),(11,7),(11,9),

(12,2),(12,4),(12,8),
(13,1),(13,8),(13,9),

(14,3),(14,5),(14,7),
(15,2),(15,4);

--Candidatos--
INSERT INTO Candidatos (Nombre, Cargo, IdPlancha) VALUES
('Luis Alberto Gomez','Presidente',1),
('Maria Fernanda Ruiz','Vicepresidente',1),
('Carlos Andres Lopez','Secretario',1),
('Jose Miguel Perez','Presidente',2),
('Ana Sofia Castillo','Vicepresidente',2),
('Daniel Torres','Secretario',2),
('Juan David Herrera','Presidente',3),
('Camila Andrea Rojas','Vicepresidente',3),
('Pedro Luis Martinez','Secretario',3),
('Andres Felipe Navarro','Presidente',4),
('Laura Beatriz Diaz','Vicepresidente',4),
('Miguel Angel Cruz','Secretario',4),
('Fernando Jose Morales','Presidente',5),
('Valeria Andrea Vega','Vicepresidente',5),
('Ricardo Andres Soto','Secretario',5),
('Sebastian Torres','Presidente',6),
('Paola Fernanda Medina','Vicepresidente',6),
('Jorge Luis Ramirez','Secretario',6),
('Diego Andres Silva','Presidente',7),
('Natalia Fernanda Perez','Vicepresidente',7),
('Kevin Alexander Ortiz','Secretario',7),
('Oscar Eduardo Mendoza','Presidente',8),
('Lucia Andrea Castro','Vicepresidente',8),
('Samuel Antonio Guerrero','Secretario',8),
('Victor Manuel Herrera','Presidente',9),
('Carolina Beatriz Soto','Vicepresidente',9),
('Julian Andres Paredes','Secretario',9),
('Eduardo Jose Cabrera','Presidente',10),
('Daniela Andrea Salazar','Vicepresidente',10),
('Luis Angel Moreno','Secretario',10);


--Votaciones--
INSERT INTO Votaciones (Nombre, FechaInicio, FechaFin, IdPadron) VALUES
('Elección General Estudiantil','2026-05-01 08:00','2026-05-01 18:00',1),
('Delegado Informática A1','2026-05-02 08:00','2026-05-02 16:00',2),
('Delegado Informática A2','2026-05-02 08:00','2026-05-02 16:00',3),
('Delegado Gestión A1','2026-05-03 08:00','2026-05-03 16:00',4),
('Delegado Gestión A2','2026-05-03 08:00','2026-05-03 16:00',5),
('Delegado Gastronomía B1','2026-05-04 08:00','2026-05-04 16:00',6),
('Delegado Gastronomía B2','2026-05-04 08:00','2026-05-04 16:00',7),
('Delegado Música B1','2026-05-05 08:00','2026-05-05 16:00',8),
('Delegado Música B2','2026-05-05 08:00','2026-05-05 16:00',9),
('Delegado Electrónica C1','2026-05-06 08:00','2026-05-06 16:00',10),
('Delegado Electrónica C2','2026-05-06 08:00','2026-05-06 16:00',11),
('Delegado Académico C1','2026-05-07 08:00','2026-05-07 16:00',12),
('Delegado Académico C2','2026-05-07 08:00','2026-05-07 16:00',13),
('Votación Profesores','2026-05-08 08:00','2026-05-08 14:00',14),
('Votación Administrativos','2026-05-08 08:00','2026-05-08 14:00',15);


--Votos--
INSERT INTO Votos (IdUsuario, IdVotacion, IdPlancha, EsNulo) VALUES

--ELECCIÓN GENERAL (IdVotacion = 1)
(7,1,1,0),
(8,1,2,0),
(9,1,3,0),
(10,1,4,0),
(11,1,5,0),
(12,1,NULL,1),
(13,1,2,0),
(14,1,3,0),
(15,1,1,0),
(16,1,6,0),

--INFORMÁTICA A1 (IdVotacion = 2)
(7,2,1,0),
(13,2,3,0),
(19,2,5,0),
(25,2,7,0),
(31,2,NULL,1),

--GESTIÓN A2 (IdVotacion = 5)
(8,5,2,0),
(14,5,4,0),
(20,5,6,0),
(26,5,8,0),
(32,5,NULL,1),

--GASTRONOMÍA B1 (IdVotacion = 6)
(9,6,1,0),
(15,6,4,0),
(21,6,7,0),
(27,6,NULL,1),

--MÚSICA B2 (IdVotacion = 9)
(10,9,3,0),
(16,9,5,0),
(22,9,9,0),
(28,9,NULL,1),

--ELECTRÓNICA C1 (IdVotacion = 10)
(11,10,2,0),
(17,10,6,0),
(23,10,10,0),
(29,10,NULL,1),

--ACADÉMICO C2 (IdVotacion = 13)
(12,13,1,0),
(18,13,8,0),
(24,13,9,0),
(30,13,NULL,1),

--PROFESORES (IdVotacion = 14)
(2,14,3,0),
(3,14,5,0),
(4,14,7,0),
(5,14,NULL,1),

--ADMINISTRATIVOS (IdVotacion = 15)
(1,15,2,0),
(1,15,NULL,1);