-- =============================================================
-- 06_seed.sql
-- Dados iniciais para teste
-- =============================================================

USE RestauranteDB;

CALL SP_InserirMesa(1, 2, 1);
CALL SP_InserirMesa(2, 4, 1);
CALL SP_InserirMesa(3, 4, 1);
CALL SP_InserirMesa(4, 6, 1);
CALL SP_InserirMesa(5, 8, 1);

CALL SP_InserirPedido('João Silva',    NOW(), 45.90,  'Aberto',    1);
CALL SP_InserirPedido('Maria Souza',   NOW(), 120.50, 'Aberto',    2);
CALL SP_InserirPedido('Carlos Mendes', NOW(), 87.00,  'Fechado',   3);
CALL SP_InserirPedido('Ana Lima',      NOW(), 32.00,  'Cancelado', 4);
