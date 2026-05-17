
CREATE DATABASE IF NOT EXISTS lostfounddb;
USE lostfounddb;

DROP TABLE IF EXISTS LostItems;

CREATE TABLE LostItems (
    ItemID        INT            NOT NULL AUTO_INCREMENT,
    ItemCode      VARCHAR(50)    NOT NULL UNIQUE,
    ItemName      VARCHAR(100)   NOT NULL,
    Description   VARCHAR(255)   DEFAULT '',
    LocationFound VARCHAR(100)   DEFAULT '',
    DateReported  DATE           NOT NULL,
    Status        VARCHAR(20)    NOT NULL DEFAULT 'Lost',
    QRCodeData    VARCHAR(500)   DEFAULT '',
    PRIMARY KEY (ItemID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO LostItems (ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData) VALUES
('LF-2024-8743', 'MacBook Pro 13"',  'Space Gray, covered in stickers. Serial #C02...', 'Library Study Hall',  '2024-10-26', 'Found',    'LF-2024-8743|MacBook Pro 13"|Found'),
('LF-2024-8741', 'MacBook',          'Space Gray, covered in stickers. Serial #C02...', 'Library Found',       '2024-10-26', 'Found',    'LF-2024-8741|MacBook|Found'),
('LF-2024-8742', 'MacBook',          'Space Gray, covered in stickers. Serial #C02...', 'Library Found',       '2024-10-26', 'Lost',     'LF-2024-8742|MacBook|Lost'),
('LF-2024-8744', 'Laptop Bag',       'Black Asus bag with charger inside.',             'Cafeteria',           '2024-10-27', 'Claimed',  'LF-2024-8744|Laptop Bag|Claimed'),
('LF-2024-8745', 'Student ID',       'Name: Juan dela Cruz. ID No: 2021-00123.',        'Main Gate',           '2024-10-28', 'Found',    'LF-2024-8745|Student ID|Found');

SELECT 'Database setup complete!' AS Message;
