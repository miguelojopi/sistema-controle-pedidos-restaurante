-- =============================================================
-- 01_create_tables.sql
-- Criação das tabelas do Sistema de Controle de Pedidos
-- =============================================================

USE RestauranteDB;

CREATE TABLE IF NOT EXISTS Mesa (
    id_mesa    INT          NOT NULL AUTO_INCREMENT,
    numero     INT          NOT NULL,
    capacidade INT          NOT NULL,
    disponivel TINYINT(1)   NOT NULL DEFAULT 1,
    CONSTRAINT PK_Mesa    PRIMARY KEY (id_mesa),
    CONSTRAINT UQ_Mesa_Numero UNIQUE (numero)
);

CREATE TABLE IF NOT EXISTS Pedido (
    id_pedido   INT            NOT NULL AUTO_INCREMENT,
    cliente     VARCHAR(100)   NOT NULL,
    data        DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    status      VARCHAR(20)    NOT NULL DEFAULT 'Aberto',
    id_mesa     INT            NOT NULL,
    CONSTRAINT PK_Pedido      PRIMARY KEY (id_pedido),
    CONSTRAINT FK_Pedido_Mesa FOREIGN KEY (id_mesa) REFERENCES Mesa(id_mesa)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
);
