-- =============================================================
-- 05_triggers.sql
-- Triggers para manutenção automática de regras de negócio
-- =============================================================

USE RestauranteDB;

DELIMITER $$

-- -------------------------------------------------------
-- TR_OcuparMesa
-- Ao inserir um pedido com status 'Aberto', marca a mesa
-- como indisponível automaticamente.
-- -------------------------------------------------------
DROP TRIGGER IF EXISTS TR_OcuparMesa$$
CREATE TRIGGER TR_OcuparMesa
AFTER INSERT ON Pedido
FOR EACH ROW
BEGIN
    IF NEW.status = 'Aberto' THEN
        UPDATE Mesa
        SET disponivel = 0
        WHERE id_mesa = NEW.id_mesa;
    END IF;
END$$

-- -------------------------------------------------------
-- TR_LiberarMesa
-- Ao atualizar um pedido (Fechado ou Cancelado), verifica
-- se ainda há pedidos Abertos na mesma mesa. Se não houver,
-- marca a mesa como disponível.
-- -------------------------------------------------------
DROP TRIGGER IF EXISTS TR_LiberarMesa$$
CREATE TRIGGER TR_LiberarMesa
AFTER UPDATE ON Pedido
FOR EACH ROW
BEGIN
    DECLARE pedidos_abertos INT;

    -- Reocupa se o novo status for Aberto
    IF NEW.status = 'Aberto' THEN
        UPDATE Mesa SET disponivel = 0 WHERE id_mesa = NEW.id_mesa;
    ELSE
        -- Verifica se ainda há pedidos abertos nessa mesa
        SELECT COUNT(*) INTO pedidos_abertos
        FROM Pedido
        WHERE id_mesa = NEW.id_mesa
          AND status  = 'Aberto';

        IF pedidos_abertos = 0 THEN
            UPDATE Mesa SET disponivel = 1 WHERE id_mesa = NEW.id_mesa;
        END IF;
    END IF;
END$$

-- -------------------------------------------------------
-- TR_ValidarStatusPedido
-- Bloqueia inserção/atualização com status inválido.
-- -------------------------------------------------------
DROP TRIGGER IF EXISTS TR_ValidarStatusInsert$$
CREATE TRIGGER TR_ValidarStatusInsert
BEFORE INSERT ON Pedido
FOR EACH ROW
BEGIN
    IF NEW.status NOT IN ('Aberto', 'Fechado', 'Cancelado') THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Status inválido. Use: Aberto, Fechado ou Cancelado.';
    END IF;
END$$

DROP TRIGGER IF EXISTS TR_ValidarStatusUpdate$$
CREATE TRIGGER TR_ValidarStatusUpdate
BEFORE UPDATE ON Pedido
FOR EACH ROW
BEGIN
    IF NEW.status NOT IN ('Aberto', 'Fechado', 'Cancelado') THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Status inválido. Use: Aberto, Fechado ou Cancelado.';
    END IF;
END$$

DELIMITER ;
