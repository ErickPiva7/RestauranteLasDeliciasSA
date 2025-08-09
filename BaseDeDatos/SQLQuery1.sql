-- 1. Creacion de la base de datos--

create database db_RestauranteLasDelicias

use db_RestauranteLasDelicias;

-- 2. Creacion de la tabla --

CREATE TABLE tbl_Pedidos (
    CodigoDePedido int primary key identity(1,1) not null,
    Fecha datetime,
    Cantidad INT,
	MenuProducto VARCHAR(100),
    Precio DECIMAL(10,2),
    PrecioTotal DECIMAL(10,2),
    Propina DECIMAL(10,2),
    TotalPedido DECIMAL(10,2)
);

Insert into tbl_Pedidos( Fecha, Cantidad, MenuProducto, Precio, PrecioTotal, Propina, TotalPedido)
Values ( '01/12/2025', 3 ,'1-Personal' , 100, 300, 24, 324);

select * from tbl_Pedidos