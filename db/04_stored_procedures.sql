-- =============================================================
-- 04_stored_procedures.sql
-- Stored Procedures para CRUD de Mesa e Pedido
-- Todos os INSERT, UPDATE, DELETE e SELECT passam por aqui.
-- =============================================================

USE RestauranteDB;

DELIMITER $$

-- -------------------------------------------------------
-- MESA
-- -------------------------------------------------------

DROP PROCEDURE IF EXISTS SP_InserirMesa$$
CREATE PROCEDURE SP_InserirMesa(
    IN  p_numero     INT,
    IN  p_capacidade INT,
    IN  p_disponivel TINYINT(1)
)
BEGIN
    INSERT INTO Mesa (numero, capacidade, disponivel)
    VALUES (p_numero, p_capacidade, p_disponivel);

    SELECT LAST_INSERT_ID() AS id_mesa;
END$$

DROP PROCEDURE IF EXISTS SP_AtualizarMesa$$
CREATE PROCEDURE SP_AtualizarMesa(
    IN p_id_mesa    INT,
    IN p_numero     INT,
    IN p_capacidade INT,
    IN p_disponivel TINYINT(1)
)
BEGIN
    UPDATE Mesa
    SET numero     = p_numero,
        capacidade = p_capacidade,
        disponivel = p_disponivel
    WHERE id_mesa = p_id_mesa;
END$$

DROP PROCEDURE IF EXISTS SP_ExcluirMesa$$
CREATE PROCEDURE SP_ExcluirMesa(
    IN p_id_mesa INT
)
BEGIN
    DELETE FROM Mesa WHERE id_mesa = p_id_mesa;
END$$

DROP PROCEDURE IF EXISTS SP_BuscarMesa$$
CREATE PROCEDURE SP_BuscarMesa(
    IN p_id_mesa INT
)
BEGIN
    SELECT id_mesa, numero, capacidade, disponivel
    FROM Mesa
    WHERE id_mesa = p_id_mesa;
END$$

DROP PROCEDURE IF EXISTS SP_ListarMesas$$
CREATE PROCEDURE SP_ListarMesas()
BEGIN
    SELECT id_mesa, numero, capacidade, disponivel
    FROM Mesa
    ORDER BY numero;
END$$

DROP PROCEDURE IF EXISTS SP_ListarMesasDisponiveis$$
CREATE PROCEDURE SP_ListarMesasDisponiveis()
BEGIN
    SELECT id_mesa, numero, capacidade, disponivel
    FROM Mesa
    WHERE disponivel = 1
    ORDER BY numero;
END$$

DROP PROCEDURE IF EXISTS SP_ExisteNumeroMesa$$
CREATE PROCEDURE SP_ExisteNumeroMesa(
    IN p_numero   INT,
    IN p_id_mesa  INT
)
BEGIN
    SELECT COUNT(*) AS total
    FROM Mesa
    WHERE numero = p_numero
      AND (p_id_mesa IS NULL OR id_mesa <> p_id_mesa);
END$$

DROP PROCEDURE IF EXISTS SP_MesaPossuiPedidos$$
CREATE PROCEDURE SP_MesaPossuiPedidos(
    IN p_id_mesa INT
)
BEGIN
    SELECT COUNT(*) AS total
    FROM Pedido
    WHERE id_mesa = p_id_mesa;
END$$

-- -------------------------------------------------------
-- PEDIDO
-- -------------------------------------------------------

DROP PROCEDURE IF EXISTS SP_InserirPedido$$
CREATE PROCEDURE SP_InserirPedido(
    IN  p_cliente     VARCHAR(100),
    IN  p_data        DATETIME,
    IN  p_valor_total DECIMAL(10, 2),
    IN  p_status      VARCHAR(20),
    IN  p_id_mesa     INT
)
BEGIN
    INSERT INTO Pedido (cliente, data, valor_total, status, id_mesa)
    VALUES (p_cliente, p_data, p_valor_total, p_status, p_id_mesa);

    SELECT LAST_INSERT_ID() AS id_pedido;
END$$

DROP PROCEDURE IF EXISTS SP_AtualizarPedido$$
CREATE PROCEDURE SP_AtualizarPedido(
    IN p_id_pedido   INT,
    IN p_cliente     VARCHAR(100),
    IN p_data        DATETIME,
    IN p_valor_total DECIMAL(10, 2),
    IN p_status      VARCHAR(20),
    IN p_id_mesa     INT
)
BEGIN
    UPDATE Pedido
    SET cliente     = p_cliente,
        data        = p_data,
        valor_total = p_valor_total,
        status      = p_status,
        id_mesa     = p_id_mesa
    WHERE id_pedido = p_id_pedido;
END$$

DROP PROCEDURE IF EXISTS SP_ExcluirPedido$$
CREATE PROCEDURE SP_ExcluirPedido(
    IN p_id_pedido INT
)
BEGIN
    DELETE FROM Pedido WHERE id_pedido = p_id_pedido;
END$$

DROP PROCEDURE IF EXISTS SP_BuscarPedido$$
CREATE PROCEDURE SP_BuscarPedido(
    IN p_id_pedido INT
)
BEGIN
    SELECT id_pedido, cliente, data, valor_total, status, id_mesa,
           numero_mesa, capacidade_mesa, mesa_disponivel
    FROM VW_PedidosMesa
    WHERE id_pedido = p_id_pedido;
END$$

DROP PROCEDURE IF EXISTS SP_ListarPedidos$$
CREATE PROCEDURE SP_ListarPedidos()
BEGIN
    SELECT id_pedido, cliente, data, valor_total, status, id_mesa,
           numero_mesa, capacidade_mesa, mesa_disponivel
    FROM VW_PedidosMesa
    ORDER BY data DESC;
END$$

DROP PROCEDURE IF EXISTS SP_ListarPedidosPorMesa$$
CREATE PROCEDURE SP_ListarPedidosPorMesa(
    IN p_id_mesa INT
)
BEGIN
    SELECT id_pedido, cliente, data, valor_total, status, id_mesa,
           numero_mesa, capacidade_mesa, mesa_disponivel
    FROM VW_PedidosMesa
    WHERE id_mesa = p_id_mesa
    ORDER BY data DESC;
END$$

DELIMITER ;
