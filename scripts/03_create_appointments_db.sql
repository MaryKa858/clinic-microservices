-- Таблица записей на прием
CREATE TABLE IF NOT EXISTS appointments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    patient_id UUID NOT NULL,
    doctor_id UUID NOT NULL,
    service_id UUID NOT NULL,
    appointment_date DATE NOT NULL,
    appointment_time TIME NOT NULL,
    status VARCHAR(20) DEFAULT 'scheduled',
    notes TEXT,
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(doctor_id, appointment_date, appointment_time)
);

-- Индексы
CREATE INDEX IF NOT EXISTS idx_appointments_patient_id ON appointments(patient_id);
CREATE INDEX IF NOT EXISTS idx_appointments_doctor_id ON appointments(doctor_id);
CREATE INDEX IF NOT EXISTS idx_appointments_date ON appointments(appointment_date);
CREATE INDEX IF NOT EXISTS idx_appointments_doctor_date ON appointments(doctor_id, appointment_date);
CREATE INDEX IF NOT EXISTS idx_appointments_status ON appointments(status);

-- Функция для автоматического обновления updated_at
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Триггер
DROP TRIGGER IF EXISTS update_appointments_updated_at ON appointments;
CREATE TRIGGER update_appointments_updated_at 
    BEFORE UPDATE ON appointments 
    FOR EACH ROW 
    EXECUTE FUNCTION update_updated_at_column();

-- Тестовые данные
INSERT INTO appointments (patient_id, doctor_id, service_id, appointment_date, appointment_time, status)
SELECT 
    'a9d6f337-f6f3-4d37-bce8-c3edd40a1ba2', 
    'f787189b-10c7-4339-b2e9-7ce853d822d7', 
    '00000000-0000-0000-0000-000000000001', 
    CURRENT_DATE + 1, 
    '10:00:00'::TIME, 
    'scheduled'
WHERE NOT EXISTS (SELECT 1 FROM appointments WHERE patient_id = 'a9d6f337-f6f3-4d37-bce8-c3edd40a1ba2' AND appointment_date = CURRENT_DATE + 1);

INSERT INTO appointments (patient_id, doctor_id, service_id, appointment_date, appointment_time, status)
SELECT 
    'b97802a4-6ecd-4b7c-abe6-8da532302dca', 
    'e84850c1-7427-4992-99e7-e3ba4eb9cf73', 
    '00000000-0000-0000-0000-000000000001', 
    CURRENT_DATE + 1, 
    '11:00:00'::TIME, 
    'scheduled'
WHERE NOT EXISTS (SELECT 1 FROM appointments WHERE patient_id = 'b97802a4-6ecd-4b7c-abe6-8da532302dca' AND appointment_date = CURRENT_DATE + 1);