-- MODxSP_ListarExemplosPorSituacao — versão 1
-- Recebe o código de uma situação; devolve a LISTA de exemplos nela, em ordem de nome.
--
-- ARQUIVO IMUTÁVEL: depois que uma migração aplicou esta versão, ela não se edita. Mudou a consulta?
-- Crie MODxSP_ListarExemplosPorSituacao.v2.sql e uma migração nova que troque a v1 pela v2 (veja o README).
--
-- Os NOMES das colunas do SELECT são o contrato com o C#: cada um casa com uma propriedade de
-- ExemploPorSituacaoLinha. Renomear coluna aqui exige renomear a propriedade lá.
CREATE PROCEDURE MODxSP_ListarExemplosPorSituacao(IN pSituacaoID SMALLINT)
READS SQL DATA
COMMENT 'Lista os exemplos de uma situação, em ordem de nome.'
BEGIN
    SELECT e.MODxExemploID AS ID,
           e.Nome          AS Nome,
           e.Preco         AS Preco,
           s.Valor         AS Situacao
    FROM MODxExemplo e
    INNER JOIN MODxSituacao s ON s.MODxSituacaoID = e.MODxSituacaoID
    WHERE e.MODxSituacaoID = pSituacaoID
    ORDER BY e.Nome;
END
