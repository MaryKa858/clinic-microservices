-- Таблица пациентов
CREATE TABLE IF NOT EXISTS patients (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    telegram_id BIGINT UNIQUE,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    phone VARCHAR(20) NOT NULL UNIQUE,
    email VARCHAR(255),
    birth_date DATE,
    passport VARCHAR(10),
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Индексы
CREATE INDEX IF NOT EXISTS idx_patients_last_name ON patients(last_name);
CREATE INDEX IF NOT EXISTS idx_patients_phone ON patients(phone);
CREATE INDEX IF NOT EXISTS idx_patients_email ON patients(email);
CREATE INDEX IF NOT EXISTS idx_patients_telegram_id ON patients(telegram_id);

-- Функция для автоматического обновления updated_at
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Триггер
DROP TRIGGER IF EXISTS update_patients_updated_at ON patients;
CREATE TRIGGER update_patients_updated_at 
    BEFORE UPDATE ON patients 
    FOR EACH ROW 
    EXECUTE FUNCTION update_updated_at_column();

-- Тестовые данные
INSERT INTO patients (id, first_name, last_name, middle_name, phone, email, birth_date)
SELECT 'a9d6f337-f6f3-4d37-bce8-c3edd40a1ba2', 'Иван', 'Иванов', 'Иванович', '+79161234567', 'ivanov@email.com', '1985-05-15'
WHERE NOT EXISTS (SELECT 1 FROM patients WHERE id = 'a9d6f337-f6f3-4d37-bce8-c3edd40a1ba2');

INSERT INTO patients (id, first_name, last_name, middle_name, phone, email, birth_date)
SELECT 'b97802a4-6ecd-4b7c-abe6-8da532302dca', 'Петр', 'Петров', 'Петрович', '+79167654321', 'petrov@email.com', '1990-08-20'
WHERE NOT EXISTS (SELECT 1 FROM patients WHERE id = 'b97802a4-6ecd-4b7c-abe6-8da532302dca');

INSERT INTO patients (id, first_name, last_name, middle_name, phone, email, birth_date)
SELECT 'a8d11ffb-a705-46c9-9c77-a6da945137e0', 'Сидор', 'Сидоров', 'Сидорович', '+79169876543', 'sidorov@email.com', '1978-03-10'
WHERE NOT EXISTS (SELECT 1 FROM patients WHERE id = 'a8d11ffb-a705-46c9-9c77-a6da945137e0');

INSERT INTO patients (id, first_name, last_name, middle_name, phone, email, birth_date)
SELECT '4e42f812-cbab-404b-9598-ee98e547b671', 'Анна', 'Смирнова', 'Ивановна', '+79165554433', 'smirnova@email.com', '1995-11-25'
WHERE NOT EXISTS (SELECT 1 FROM patients WHERE id = '4e42f812-cbab-404b-9598-ee98e547b671');

INSERT INTO patients (id, first_name, last_name, middle_name, phone, email, birth_date)
SELECT 'a4275809-c4b0-42a4-a800-75f09289cf2e', 'Елена', 'Козлова', 'Петровна', '+79163332211', 'kozlova@email.com', '1988-07-07'
WHERE NOT EXISTS (SELECT 1 FROM patients WHERE id = 'a4275809-c4b0-42a4-a800-75f09289cf2e');