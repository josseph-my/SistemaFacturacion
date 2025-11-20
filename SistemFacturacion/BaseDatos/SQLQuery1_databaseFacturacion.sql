create database Facturacion
go
use Facturacion
go

create table Cliente
(
	id int primary key identity(100,100),
	nombre varchar(50) not null,
	telefono varchar(10) null,
	direccion varchar(100)
)

create table Factura
(
	id int identity(1,1),
	fecha datetime default Getdate(),
	cajero varchar(50) not null,
	idCliente int,
	constraint FK_IDCLIENTE foreign key (idCliente) references Cliente(id),
	constraint PK_ID primary key (id)
)

create table DetalleFactura
(
	id int,
	articulo varchar(100),
	precio decimal(12,8) not null default 1,
	cantidad int not null default 1,
	subtotal decimal(12,8) not null default 1,
	constraint FK_IDDETALLEFACTURA foreign key (id) references Factura(id)
)
