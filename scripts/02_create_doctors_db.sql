-- Таблица врачей
CREATE TABLE IF NOT EXISTS doctors (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    specialization VARCHAR(200) NOT NULL,
    license_number VARCHAR(50) NOT NULL UNIQUE,
    phone VARCHAR(20) NOT NULL,
    email VARCHAR(255),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Таблица расписания врачей
CREATE TABLE IF NOT EXISTS doctor_schedules (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    doctor_id UUID NOT NULL REFERENCES doctors(id) ON DELETE CASCADE,
    day_of_week INTEGER NOT NULL CHECK (day_of_week >= 1 AND day_of_week <= 7),
    start_time TIME NOT NULL,
    end_time TIME NOT NULL,
    is_active BOOLEAN DEFAULT true,
    UNIQUE(doctor_id, day_of_week)
);

-- Индексы
CREATE INDEX IF NOT EXISTS idx_doctors_last_name ON doctors(last_name);
CREATE INDEX IF NOT EXISTS idx_doctors_specialization ON doctors(specialization);
CREATE INDEX IF NOT EXISTS idx_doctors_is_active ON doctors(is_active);
CREATE INDEX IF NOT EXISTS idx_schedules_doctor_id ON doctor_schedules(doctor_id);
CREATE INDEX IF NOT EXISTS idx_schedules_day_of_week ON doctor_schedules(day_of_week);

-- Тестовые данные для врачей
INSERT INTO doctors (id, first_name, last_name, middle_name, specialization, license_number, phone, email)
SELECT 'f787189b-10c7-4339-b2e9-7ce853d822d7', 'Иван', 'Петров', 'Сергеевич', 'Терапевт', 'LIC-12345', '+79161112233', 'petrov@clinic.ru'
WHERE NOT EXISTS (SELECT 1 FROM doctors WHERE id = 'f787189b-10c7-4339-b2e9-7ce853d822d7');

INSERT INTO doctors (id, first_name, last_name, middle_name, specialization, license_number, phone, email)
SELECT 'e84850c1-7427-4992-99e7-e3ba4eb9cf73', 'Мария', 'Сидорова', 'Александровна', 'Кардиолог', 'LIC-12346', '+79162223344', 'sidorova@clinic.ru'
WHERE NOT EXISTS (SELECT 1 FROM doctors WHERE id = 'e84850c1-7427-4992-99e7-e3ba4eb9cf73');

INSERT INTO doctors (id, first_name, last_name, middle_name, specialization, license_number, phone, email)
SELECT '41f8a229-e94b-4173-8d32-dbd19f90e9aa', 'Алексей', 'Иванов', 'Николаевич', 'Хирург', 'LIC-12347', '+79163334455', 'ivanov@clinic.ru'
WHERE NOT EXISTS (SELECT 1 FROM doctors WHERE id = '41f8a229-e94b-4173-8d32-dbd19f90e9aa');

INSERT INTO doctors (id, first_name, last_name, middle_name, specialization, license_number, phone, email)
SELECT '74a89e28-5e5e-45e2-8565-6e161aba03d5', 'Елена', 'Козлова', 'Дмитриевна', 'Педиатр', 'LIC-12348', '+79164445566', 'kozlova@clinic.ru'
WHERE NOT EXISTS (SELECT 1 FROM doctors WHERE id = '74a89e28-5e5e-45e2-8565-6e161aba03d5');

INSERT INTO doctors (id, first_name, last_name, middle_name, specialization, license_number, phone, email)
SELECT '3b55b6f4-962c-4555-a7a9-c39ff4709f26', 'Дмитрий', 'Смирнов', 'Владимирович', 'Невролог', 'LIC-12349', '+79165556677', 'smirnov@clinic.ru'
WHERE NOT EXISTS (SELECT 1 FROM doctors WHERE id = '3b55b6f4-962c-4555-a7a9-c39ff4709f26');

-- Тестовое расписание
INSERT INTO doctor_schedules (doctor_id, day_of_week, start_time, end_time)
SELECT id, 1, '09:00'::TIME, '18:00'::TIME FROM doctors WHERE last_name = 'Петров' 
AND NOT EXISTS (SELECT 1 FROM doctor_schedules WHERE doctor_id = 'f787189b-10c7-4339-b2e9-7ce853d822d7' AND day_of_week = 1);

INSERT INTO doctor_schedules (doctor_id, day_of_week, start_time, end_time)
SELECT id, 2, '09:00'::TIME, '18:00'::TIME FROM doctors WHERE last_name = 'Петров'
AND NOT EXISTS (SELECT 1 FROM doctor_schedules WHERE doctor_id = 'f787189b-10c7-4339-b2e9-7ce853d822d7' AND day_of_week = 2);