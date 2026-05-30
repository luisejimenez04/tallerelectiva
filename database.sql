CREATE DATABASE IF NOT EXISTS taller_final CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE taller_final;

CREATE TABLE IF NOT EXISTS categorias (
    id          INT          NOT NULL AUTO_INCREMENT,
    nombre      VARCHAR(100) NOT NULL,
    descripcion VARCHAR(255)     NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS productos (
    id           INT           NOT NULL AUTO_INCREMENT,
    nombre       VARCHAR(100)  NOT NULL,
    descripcion  VARCHAR(255)      NULL,
    precio       DECIMAL(10,2) NOT NULL,
    stock        INT           NOT NULL DEFAULT 0,
    categoria_id INT           NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_producto_categoria
        FOREIGN KEY (categoria_id) REFERENCES categorias(id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

INSERT INTO categorias (nombre, descripcion) VALUES
('Electrónica',  'Dispositivos y gadgets tecnológicos'),
('Ropa',         'Prendas de vestir para todo público'),
('Alimentación', 'Productos comestibles y bebidas');

INSERT INTO productos (nombre, descripcion, precio, stock, categoria_id) VALUES
('Laptop Dell 15"', '16GB RAM, SSD 512GB',  1200.00, 10, 1),
('Mouse Logitech',  'Inalámbrico ergonómico',  35.50, 50, 1),
('Camisa Oxford',   'Talla M, color blanco',   45.00, 30, 2),
('Arroz Integral',  'Bolsa 1kg sin gluten',     3.20, 200, 3);
