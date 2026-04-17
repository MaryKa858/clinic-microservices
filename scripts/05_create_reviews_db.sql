-- Создаем базу данных для отзывов
CREATE DATABASE clinic_reviews;

\c clinic_reviews;

-- Таблица отзывов
CREATE TABLE reviews (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    appointment_id UUID NOT NULL,
    rating INTEGER NOT NULL CHECK (rating >= 1 AND rating <= 5),
    comment TEXT,
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Индексы
CREATE INDEX idx_reviews_appointment_id ON reviews(appointment_id);
CREATE INDEX idx_reviews_rating ON reviews(rating);
CREATE INDEX idx_reviews_created_at ON reviews(created_at);

-- Комментарии
COMMENT ON TABLE reviews IS 'Таблица отзывов пациентов';
COMMENT ON COLUMN reviews.appointment_id IS 'ID записи из Appointment Service';
COMMENT ON COLUMN reviews.rating IS 'Оценка от 1 до 5';
COMMENT ON COLUMN reviews.comment IS 'Текст отзыва';

-- Тестовые данные
INSERT INTO reviews (appointment_id, rating, comment) VALUES
('dde5c3e7-04ad-4dbc-ab51-2df48f5e7565', 5, 'Отличный врач! Все подробно объяснил, назначил правильное лечение.'),
('31a33d85-c4f7-44d8-84a0-3893a6f01275', 4, 'Хороший прием, но пришлось немного подождать.'),
('f3adbe3d-efd0-4385-bcf5-7860bcf66142', 3, 'В целом нормально, но могли бы уделить больше времени.');