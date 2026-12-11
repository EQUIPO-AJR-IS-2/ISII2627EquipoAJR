USE [AppForSEII_Web-26-27];
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF (SELECT COUNT(*) FROM dbo.ClasesDeportivas) <> 3
   OR (SELECT COUNT(DISTINCT Descripcion) FROM dbo.ClasesDeportivas
       WHERE Descripcion IN (
           N'Entrenamiento de técnica y posesión',
           N'Iniciación al baloncesto',
           N'Perfeccionamiento de saque y volea'
       )) <> 3
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50001, N'El catálogo no coincide con las tres clases de prueba.', 1;
END;

UPDATE dbo.ClasesDeportivas
SET PlazasDisponibles = CASE Descripcion
    WHEN N'Entrenamiento de técnica y posesión' THEN 20
    WHEN N'Iniciación al baloncesto' THEN 30
    WHEN N'Perfeccionamiento de saque y volea' THEN 8
END;

COMMIT TRANSACTION;

SELECT Descripcion, PlazasDisponibles
FROM dbo.ClasesDeportivas
ORDER BY Descripcion;