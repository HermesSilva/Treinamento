-- MODxFN_PrecoComDesconto — versão 1
-- Recebe um preço e um percentual de desconto; devolve o preço com desconto, arredondado em 2 casas.
--
-- ARQUIVO IMUTÁVEL: depois que uma migração aplicou esta versão, ela não se edita. Mudou a regra?
-- Crie MODxFN_PrecoComDesconto.v2.sql e uma migração nova que troque a v1 pela v2 (veja o README).
--
-- DETERMINISTIC + NO SQL são obrigatórios: com o binary log ligado (padrão do MySQL 8), o servidor recusa
-- function que não declare que não altera dados (erro 1418).
CREATE FUNCTION MODxFN_PrecoComDesconto(pPreco DECIMAL(18,2), pPercentualDesconto DECIMAL(5,2))
RETURNS DECIMAL(18,2)
DETERMINISTIC
NO SQL
COMMENT 'Preço com desconto percentual (0 a 100), arredondado em 2 casas.'
BEGIN
    DECLARE vMensagem VARCHAR(255);

    IF pPercentualDesconto IS NULL OR pPercentualDesconto < 0 OR pPercentualDesconto > 100 THEN
        SET vMensagem = CONCAT('O percentual de desconto deve estar entre 0 e 100; foi informado ',
                               COALESCE(CAST(pPercentualDesconto AS CHAR), 'nulo'), '.');
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = vMensagem;
    END IF;

    RETURN ROUND(pPreco * (100 - pPercentualDesconto) / 100, 2);
END
