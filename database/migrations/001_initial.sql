CREATE TABLE IF NOT EXISTS messages (
    id CHAR(36) NOT NULL PRIMARY KEY,
    sender VARCHAR(100) NOT NULL,
    content TEXT NOT NULL,
    sent_at DATETIME(6) NOT NULL,
    INDEX ix_messages_sent_at (sent_at)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
