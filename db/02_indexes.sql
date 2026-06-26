-- =============================================================
-- 02_indexes.sql
-- Índices para otimização de consultas
-- =============================================================

USE RestauranteDB;

-- Acelera consultas de pedidos filtrados por mesa
CREATE INDEX IX_Pedido_Mesa
    ON Pedido(id_mesa);

-- Acelera consultas de pedidos filtrados por status (Aberto, Fechado, Cancelado)
CREATE INDEX IX_Pedido_Status
    ON Pedido(status);

-- Acelera consultas de pedidos em um intervalo de datas
CREATE INDEX IX_Pedido_Data
    ON Pedido(data);
