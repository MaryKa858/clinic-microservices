-- Создаем базу данных для услуг
CREATE DATABASE clinic_services;

\c clinic_services;

-- Таблица услуг
CREATE TABLE services (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(300) NOT NULL,
    description TEXT,
    duration_minutes INTEGER NOT NULL CHECK (duration_minutes > 0),
    price DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITHOUT TIME ZONE
);

-- Индексы
CREATE INDEX idx_services_name ON services(name);
CREATE INDEX idx_services_price ON services(price);
CREATE INDEX idx_services_is_active ON services(is_active);

-- Функция для автоматического обновления updated_at
CREATE OR REPLACE FUNCTION update_services_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Триггер для обновления updated_at
CREATE TRIGGER update_services_updated_at 
    BEFORE UPDATE ON services 
    FOR EACH ROW 
    EXECUTE FUNCTION update_services_updated_at();

-- Комментарии
COMMENT ON TABLE services IS 'Таблица медицинских услуг';
COMMENT ON COLUMN services.name IS 'Название услуги';
COMMENT ON COLUMN services.description IS 'Описание услуги';
COMMENT ON COLUMN services.duration_minutes IS 'Длительность в минутах';
COMMENT ON COLUMN services.price IS 'Стоимость услуги';

-- Тестовые данные
INSERT INTO services (name, description, duration_minutes, price, is_active) VALUES
('Первичная консультация', 'Первичный прием врача-специалиста', 30, 1500.00, true),
('Повторная консультация', 'Повторный прием врача-специалиста', 30, 1200.00, true),
('УЗИ диагностика', 'Ультразвуковое исследование', 30, 2000.00, true),
('ЭКГ', 'Электрокардиограмма', 15, 800.00, true),
('Общий анализ крови', 'Лабораторное исследование крови', 10, 500.00, true),
('Биохимический анализ крови', 'Расширенное исследование крови', 15, 1500.00, true),
('МРТ', 'Магнитно-резонансная томография', 45, 4500.00, true),
('КТ', 'Компьютерная томография', 30, 4000.00, true),
('Массаж', 'Лечебный массаж', 60, 2000.00, true),
('Физиотерапия', 'Физиотерапевтические процедуры', 30, 1200.00, true),
('Стоматология - лечение', 'Лечение зубов', 60, 3000.00, true),
('Стоматология - удаление', 'Удаление зуба', 30, 2500.00, true),
('Вакцинация', 'Профилактическая вакцинация', 20, 1000.00, true),
('Медицинская справка', 'Оформление медицинской справки', 15, 800.00, true),
('Диспансеризация', 'Комплексное медицинское обследование', 90, 5000.00, true);

-- Проверка добавленных данных
SELECT 
    id,
    name,
    duration_minutes,
    price,
    is_active,
    created_at
FROM services 
ORDER BY price;