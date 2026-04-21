CREATE TABLE sala (
    id SERIAL PRIMARY KEY,
    nome TEXT NOT NULL UNIQUE,
    capacidade INT NOT NULL,
    CONSTRAINT nome_nao_vazio CHECK (TRIM(nome) <> '')
);


CREATE TABLE agendamento (
    id SERIAL PRIMARY KEY,
    sala_id INT NOT NULL,
    data_inicio TIMESTAMP NOT NULL,
    data_fim TIMESTAMP NOT NULL,

    CONSTRAINT fk_sala
        FOREIGN KEY (sala_id)
        REFERENCES sala(id),

    CONSTRAINT chk_data
        CHECK (data_fim > data_inicio)
);


CREATE TABLE log_operacao (
    id SERIAL PRIMARY KEY,
    tabela TEXT NOT NULL,
    operacao TEXT NOT NULL,
    data_hora TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


CREATE OR REPLACE FUNCTION verificar_sobreposicao()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM agendamento
        WHERE sala_id = NEW.sala_id
        AND (NEW.data_inicio, NEW.data_fim)
            OVERLAPS (data_inicio, data_fim)
    ) THEN
        RAISE EXCEPTION 'Já existe agendamento nesse horário';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_sobreposicao
BEFORE INSERT OR UPDATE ON agendamento
FOR EACH ROW
EXECUTE FUNCTION verificar_sobreposicao();


CREATE OR REPLACE FUNCTION controlar_exclusao_sala()
RETURNS TRIGGER AS $$
BEGIN
    -- Bloqueia se houver agendamento futuro
    IF EXISTS (
        SELECT 1 FROM agendamento
        WHERE sala_id = OLD.id
        AND data_inicio > NOW()
    ) THEN
        RAISE EXCEPTION 'Não pode excluir sala com agendamento futuro';
    END IF;

    -- Remove apenas agendamentos passados
    DELETE FROM agendamento
    WHERE sala_id = OLD.id
    AND data_inicio < NOW();

    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_delete_sala
BEFORE DELETE ON sala
FOR EACH ROW
EXECUTE FUNCTION controlar_exclusao_sala();


CREATE OR REPLACE FUNCTION log_operacoes()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO log_operacao (tabela, operacao)
    VALUES (TG_TABLE_NAME, TG_OP);

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;


CREATE TRIGGER log_sala
AFTER INSERT OR UPDATE OR DELETE ON sala
FOR EACH ROW
EXECUTE FUNCTION log_operacoes();

CREATE TRIGGER log_agendamento
AFTER INSERT OR UPDATE OR DELETE ON agendamento
FOR EACH ROW
EXECUTE FUNCTION log_operacoes();