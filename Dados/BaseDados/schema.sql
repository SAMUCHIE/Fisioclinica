/* ============================================================
   Sistema de Gestao de Clinica de Fisioterapia
   Script da base de dados (SQL Server)

   - Pode ser executado varias vezes sem dar erro.
   - Executar no SSMS (o GO so existe no SSMS, nao no codigo C#).
   - Cria a base de dados, as tabelas, as restricoes e os dados
     de exemplo (apenas se as tabelas estiverem vazias).

   Modelo registado com o docente:
     Entidades : Pacientes, Fisioterapeutas, Tratamentos
     Apoio     : Especialidades (das especialidades dos fisioterapeutas)
     Movimento : Consultas (cabecalho) e DetalhesConsulta (linhas)
   ============================================================ */

IF DB_ID(N'ClinicaFisio') IS NULL
    CREATE DATABASE ClinicaFisio;
GO

USE ClinicaFisio;
GO

/* ------------------------------------------------------------
   1. ESPECIALIDADES
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Especialidades', N'U') IS NULL
CREATE TABLE dbo.Especialidades (
    EspecialidadeID INT IDENTITY(1,1) PRIMARY KEY,
    Nome            NVARCHAR(100) NOT NULL,
    Descricao       NVARCHAR(250) NULL,
    CONSTRAINT UQ_Especialidades_Nome UNIQUE (Nome)
);
GO

/* ------------------------------------------------------------
   2. FISIOTERAPEUTAS  (cada um tem uma especialidade: 1 para N)
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Fisioterapeutas', N'U') IS NULL
CREATE TABLE dbo.Fisioterapeutas (
    FisioterapeutaID INT IDENTITY(1,1) PRIMARY KEY,
    Nome             NVARCHAR(150) NOT NULL,
    Telefone         NVARCHAR(20)  NULL,
    EspecialidadeID  INT           NOT NULL,
    Activo           BIT           NOT NULL DEFAULT 1,
    CONSTRAINT FK_Fisioterapeutas_Especialidades
        FOREIGN KEY (EspecialidadeID) REFERENCES dbo.Especialidades(EspecialidadeID)
);
GO

/* ------------------------------------------------------------
   3. PACIENTES  (entidade principal)
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Pacientes', N'U') IS NULL
CREATE TABLE dbo.Pacientes (
    PacienteID     INT IDENTITY(1,1) PRIMARY KEY,
    Nome           NVARCHAR(150) NOT NULL,
    Telefone       NVARCHAR(20)  NULL,
    DataNascimento DATE          NULL,
    Endereco       NVARCHAR(200) NULL,
    DataRegisto    DATETIME      NOT NULL DEFAULT GETDATE(),
    Activo         BIT           NOT NULL DEFAULT 1
);
GO

/* ------------------------------------------------------------
   4. TRATAMENTOS  (tipos de terapia, preco em Kwanza)
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Tratamentos', N'U') IS NULL
CREATE TABLE dbo.Tratamentos (
    TratamentoID   INT IDENTITY(1,1) PRIMARY KEY,
    Nome           NVARCHAR(100)  NOT NULL,
    Descricao      NVARCHAR(250)  NULL,
    DuracaoMinutos INT            NOT NULL,
    Preco          DECIMAL(18,2)  NOT NULL,
    Activo         BIT            NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Tratamentos_Nome UNIQUE (Nome),
    CONSTRAINT CK_Tratamentos_Preco CHECK (Preco >= 0),
    CONSTRAINT CK_Tratamentos_Duracao CHECK (DuracaoMinutos > 0)
);
GO

/* ------------------------------------------------------------
   5. CONSULTAS  (cabecalho do movimento central)
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Consultas', N'U') IS NULL
CREATE TABLE dbo.Consultas (
    ConsultaID       INT IDENTITY(1,1) PRIMARY KEY,
    PacienteID       INT           NOT NULL,
    FisioterapeutaID INT           NOT NULL,
    DataConsulta     DATE          NOT NULL,
    Diagnostico      NVARCHAR(250) NULL,
    Estado           NVARCHAR(20)  NOT NULL DEFAULT N'Aberta',
    DataRegisto      DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Consultas_Pacientes
        FOREIGN KEY (PacienteID) REFERENCES dbo.Pacientes(PacienteID),
    CONSTRAINT FK_Consultas_Fisioterapeutas
        FOREIGN KEY (FisioterapeutaID) REFERENCES dbo.Fisioterapeutas(FisioterapeutaID),
    CONSTRAINT CK_Consultas_Estado
        CHECK (Estado IN (N'Aberta', N'Concluida', N'Cancelada'))
);
GO

/* ------------------------------------------------------------
   6. DETALHES DA CONSULTA  (linhas do movimento)
      Resolve a relacao muitos para muitos entre Consultas e Tratamentos.
      PrecoUnitario e copiado do tratamento no momento da consulta
      (historico: se o preco mudar, as consultas antigas nao mudam).
      O total e calculado pela aplicacao: SessoesPrevistas x PrecoUnitario.
   ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.DetalhesConsulta', N'U') IS NULL
CREATE TABLE dbo.DetalhesConsulta (
    DetalheID         INT IDENTITY(1,1) PRIMARY KEY,
    ConsultaID        INT           NOT NULL,
    TratamentoID      INT           NOT NULL,
    SessoesPrevistas  INT           NOT NULL,
    SessoesRealizadas INT           NOT NULL DEFAULT 0,
    PrecoUnitario     DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Detalhes_Consultas
        FOREIGN KEY (ConsultaID) REFERENCES dbo.Consultas(ConsultaID),
    CONSTRAINT FK_Detalhes_Tratamentos
        FOREIGN KEY (TratamentoID) REFERENCES dbo.Tratamentos(TratamentoID),
    CONSTRAINT UQ_Detalhes_Consulta_Tratamento UNIQUE (ConsultaID, TratamentoID),
    CONSTRAINT CK_Detalhes_Previstas CHECK (SessoesPrevistas > 0),
    CONSTRAINT CK_Detalhes_Preco CHECK (PrecoUnitario >= 0),
    CONSTRAINT CK_Detalhes_Realizadas
        CHECK (SessoesRealizadas >= 0 AND SessoesRealizadas <= SessoesPrevistas)
);
GO

/* ============================================================
   DADOS DE EXEMPLO (so inserem se a tabela estiver vazia)
   ============================================================ */

IF NOT EXISTS (SELECT 1 FROM dbo.Especialidades)
INSERT INTO dbo.Especialidades (Nome, Descricao) VALUES
(N'Ortopedia e Traumatologia', N'Lesoes musculoesqueleticas, fracturas e pos-operatorio'),
(N'Neurologia',                N'Reabilitacao neurologica, AVC e lesoes nervosas'),
(N'Desportiva',                N'Lesoes de atletas e preparacao fisica'),
(N'Pediatria',                 N'Fisioterapia infantil e desenvolvimento motor'),
(N'Geriatria',                 N'Mobilidade e reabilitacao do idoso');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Fisioterapeutas)
INSERT INTO dbo.Fisioterapeutas (Nome, Telefone, EspecialidadeID) VALUES
(N'Carlos Neto',    N'923100100', (SELECT EspecialidadeID FROM dbo.Especialidades WHERE Nome = N'Ortopedia e Traumatologia')),
(N'Sofia Baptista', N'923100200', (SELECT EspecialidadeID FROM dbo.Especialidades WHERE Nome = N'Neurologia')),
(N'Rui Lopes',      N'923100300', (SELECT EspecialidadeID FROM dbo.Especialidades WHERE Nome = N'Desportiva')),
(N'Helena Gomes',   N'923100400', (SELECT EspecialidadeID FROM dbo.Especialidades WHERE Nome = N'Pediatria')),
(N'Manuel Pinto',   N'923100500', (SELECT EspecialidadeID FROM dbo.Especialidades WHERE Nome = N'Geriatria'));
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Pacientes)
INSERT INTO dbo.Pacientes (Nome, Telefone, DataNascimento, Endereco) VALUES
(N'Ana Miguel',      N'923111222', '19900415', N'Viana, Luanda'),
(N'Joao Cardoso',    N'923333444', '19850902', N'Cacuaco, Luanda'),
(N'Maria Fernandes', N'923555666', '19530120', N'Talatona, Luanda'),
(N'Pedro Domingos',  N'923777888', '19611130', N'Kilamba, Luanda'),
(N'Luzia Kiala',     N'923999000', '20010618', N'Viana, Luanda'),
(N'Teresa Mateus',   N'924111222', '19780307', N'Maianga, Luanda');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Tratamentos)
INSERT INTO dbo.Tratamentos (Nome, Descricao, DuracaoMinutos, Preco) VALUES
(N'Avaliacao fisioterapeutica', N'Primeira consulta de avaliacao funcional',  45,  5000.00),
(N'Massagem terapeutica',       N'Massagem para alivio de dor e tensao',      40,  8000.00),
(N'Electroterapia',             N'Estimulacao eletrica para dor e musculo',   30,  6000.00),
(N'Cinesioterapia',             N'Exercicios terapeuticos orientados',        60, 10000.00),
(N'Ultrassom terapeutico',      N'Tratamento com ultrassom em lesoes',        20,  7000.00),
(N'Hidroterapia',               N'Exercicios em meio aquatico',               45, 12000.00);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Consultas)
BEGIN
    DECLARE @c1 INT, @c2 INT, @c3 INT, @c4 INT;

    INSERT INTO dbo.Consultas (PacienteID, FisioterapeutaID, DataConsulta, Diagnostico, Estado)
    VALUES ((SELECT PacienteID FROM dbo.Pacientes WHERE Nome = N'Ana Miguel'),
            (SELECT FisioterapeutaID FROM dbo.Fisioterapeutas WHERE Nome = N'Carlos Neto'),
            '20261201', N'Lombalgia cronica', N'Aberta');
    SET @c1 = SCOPE_IDENTITY();

    INSERT INTO dbo.Consultas (PacienteID, FisioterapeutaID, DataConsulta, Diagnostico, Estado)
    VALUES ((SELECT PacienteID FROM dbo.Pacientes WHERE Nome = N'Joao Cardoso'),
            (SELECT FisioterapeutaID FROM dbo.Fisioterapeutas WHERE Nome = N'Rui Lopes'),
            '20261203', N'Entorse do tornozelo', N'Aberta');
    SET @c2 = SCOPE_IDENTITY();

    INSERT INTO dbo.Consultas (PacienteID, FisioterapeutaID, DataConsulta, Diagnostico, Estado)
    VALUES ((SELECT PacienteID FROM dbo.Pacientes WHERE Nome = N'Maria Fernandes'),
            (SELECT FisioterapeutaID FROM dbo.Fisioterapeutas WHERE Nome = N'Manuel Pinto'),
            '20261207', N'Artrose do joelho', N'Concluida');
    SET @c3 = SCOPE_IDENTITY();

    INSERT INTO dbo.Consultas (PacienteID, FisioterapeutaID, DataConsulta, Diagnostico, Estado)
    VALUES ((SELECT PacienteID FROM dbo.Pacientes WHERE Nome = N'Pedro Domingos'),
            (SELECT FisioterapeutaID FROM dbo.Fisioterapeutas WHERE Nome = N'Sofia Baptista'),
            '20261210', N'Recuperacao pos-AVC', N'Aberta');
    SET @c4 = SCOPE_IDENTITY();

    INSERT INTO dbo.DetalhesConsulta (ConsultaID, TratamentoID, SessoesPrevistas, SessoesRealizadas, PrecoUnitario) VALUES
    (@c1, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Avaliacao fisioterapeutica'),  1,  1,  5000.00),
    (@c1, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Cinesioterapia'),             10,  3, 10000.00),
    (@c1, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Electroterapia'),              5,  2,  6000.00),
    (@c2, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Massagem terapeutica'),        6,  2,  8000.00),
    (@c2, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Ultrassom terapeutico'),       4,  1,  7000.00),
    (@c3, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Cinesioterapia'),              8,  8, 10000.00),
    (@c4, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Avaliacao fisioterapeutica'),  1,  1,  5000.00),
    (@c4, (SELECT TratamentoID FROM dbo.Tratamentos WHERE Nome = N'Cinesioterapia'),             12,  0, 10000.00);
END
GO

/* ------------------------------------------------------------
   Verificacao rapida (opcional): total de cada consulta
   ------------------------------------------------------------
SELECT c.ConsultaID, p.Nome AS Paciente, f.Nome AS Fisioterapeuta,
       c.DataConsulta, SUM(d.SessoesPrevistas * d.PrecoUnitario) AS Total
FROM dbo.Consultas c
INNER JOIN dbo.Pacientes p        ON p.PacienteID = c.PacienteID
INNER JOIN dbo.Fisioterapeutas f  ON f.FisioterapeutaID = c.FisioterapeutaID
INNER JOIN dbo.DetalhesConsulta d ON d.ConsultaID = c.ConsultaID
GROUP BY c.ConsultaID, p.Nome, f.Nome, c.DataConsulta
ORDER BY c.ConsultaID;
*/
