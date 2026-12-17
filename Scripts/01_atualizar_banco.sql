USE PetMatch
GO
ALTER TABLE Usuario ADD SenhaHash VARCHAR(255) NULL,
    ReceberNoticias BIT NOT NULL DEFAULT 0;
GO
CREATE UNIQUE INDEX ux_Usuario_Email ON Usuario(Email);
