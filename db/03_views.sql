-- =============================================================
-- 03_views.sql
-- Views para consultas combinadas
-- =============================================================

USE RestauranteDB;

-- View principal: pedidos enriquecidos com dados da mesa
CREATE OR REPLACE VIEW VW_PedidosMesa AS
    SELECT
        p.id_pedido,
        p.cliente,
        p.data,
        p.valor_total,
        p.status,
        p.id_mesa,
        m.numero     AS numero_mesa,
        m.capacidade AS capacidade_mesa,
        m.disponivel AS mesa_disponivel
    FROM Pedido p
    INNER JOIN Mesa m ON p.id_mesa = m.id_mesa;

-- View de resumo: total de pedidos e faturamento por mesa
CREATE OR REPLACE VIEW VW_ResumoMesas AS
    SELECT
        m.id_mesa,
        m.numero,
        m.capacidade,
        m.disponivel,
        COUNT(p.id_pedido)          AS total_pedidos,
        COALESCE(SUM(p.valor_total), 0) AS faturamento_total,
        COUNT(CASE WHEN p.status = 'Aberto'    THEN 1 END) AS pedidos_abertos,
        COUNT(CASE WHEN p.status = 'Fechado'   THEN 1 END) AS pedidos_fechados,
        COUNT(CASE WHEN p.status = 'Cancelado' THEN 1 END) AS pedidos_cancelados
    FROM Mesa m
    LEFT JOIN Pedido p ON p.id_mesa = m.id_mesa
    GROUP BY m.id_mesa, m.numero, m.capacidade, m.disponivel;
