-- ============================================================
--  Resident Management System - Database Setup Script (MySQL)
--  Run this whole script once in phpMyAdmin (or MySQL Workbench)
--  BEFORE running the application.
-- ============================================================

-- 1. Create the database
CREATE DATABASE IF NOT EXISTS apartment_management;
USE apartment_management;

-- 2. Residents table (people who register at the office)
CREATE TABLE IF NOT EXISTS residents (
    id                  INT AUTO_INCREMENT PRIMARY KEY,
    block_name          VARCHAR(5),
    apartment_number    VARCHAR(10),
    number_of_residents INT,
    resident_name       VARCHAR(100),
    phone_number        VARCHAR(15),
    email               VARCHAR(100),
    password            VARCHAR(100)
);

-- 3. Visitors table (visitor requests sent from residents to security)
CREATE TABLE IF NOT EXISTS visitors (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    apartment_number VARCHAR(10),      -- which resident sent the request
    visitor_type     VARCHAR(50),      -- Uber / Uber Eats / PickMe / Helago / Other
    visitor_name     VARCHAR(100),
    vehicle_number   VARCHAR(50),
    arrival_time     VARCHAR(50),      -- stored as text, e.g. "1.00pm"
    status           VARCHAR(20) DEFAULT 'Pending'   -- Pending / Accepted / Reject
);

-- 4. Sample resident (matches the original screenshots)
--    Login as a resident with:  username = 101   password = 1qaz2wsx
INSERT INTO residents
    (block_name, apartment_number, number_of_residents, resident_name, phone_number, email, password)
VALUES
    ('A', '101', 4, 'John Silva', '0771234567', 'john@example.com', '1qaz2wsx');

-- 5. A few sample visitor requests (optional)
INSERT INTO visitors
    (apartment_number, visitor_type, visitor_name, vehicle_number, arrival_time, status)
VALUES
    ('101', 'PickMe',    'banuka',  'QW235',   '12PM',    'Pending'),
    ('101', 'Other',     'Dineshi', 'ABC2345', '12.00PM', 'Pending'),
    ('101', 'PickMe',    'Ruwan',   'CD456',   '11.00pm', 'Pending'),
    ('101', 'Uber Eats', 'pradeep', 'TYU5678', '1.00pm',  'Pending');

-- ============================================================
--  LOGIN ACCOUNTS USED BY THE APPLICATION
--  --------------------------------------------------------
--  RESIDENT     : username = apartment number (e.g. 101)
--                 password = the password they registered with
--  SECURITY     : username must START WITH 's'  (e.g. s1, security)
--                 password = security123        (set in LoginForm.cs)
--  MANAGEMENT   : username = admin
--                 password = admin123           (set in LoginForm.cs)
-- ============================================================
