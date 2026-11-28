-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 28, 2026 at 01:17 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.6.0

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `amtsystem`
--

--
-- Dumping data for table `account_statuses`
--

INSERT INTO `account_statuses` (`id`, `status`) VALUES
(1, 'Active'),
(2, 'Inactive'),
(3, 'Suspended');

--
-- Dumping data for table `assets`
--

INSERT INTO `assets` (`id`, `name`, `tag`, `category_id`, `parent_asset_id`, `status_id`, `condition_id`, `description`, `serial_number`, `components`, `manufacturer`, `model`, `created_at`, `updated_at`) VALUES
(1, 'System Unit', 'AST-001', 2, NULL, 4, 5, 'Main computer system unit', 'SN-001', 'RAM, HDD, Fan', 'Dell', 'abc', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(2, 'Motherboard', 'AST-002', 2, NULL, 1, 2, 'System unit motherboard', 'SN-002', NULL, 'AMD', 'def', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(3, 'RAM', 'AST-003', 2, NULL, 1, 2, 'System unit memory', 'SN-003', NULL, 'Samsung', 'ghi', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(4, 'Storage', 'AST-004', 2, NULL, 1, 2, 'System unit storage', 'SN-004', NULL, 'SanDisk', 'mno', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(5, 'Laptop', 'TST-001', 2, NULL, 4, 2, NULL, 'SN-005', NULL, 'Dell', 'XPS 13', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(6, 'Monitor', 'TST-002', 1, NULL, 2, 2, NULL, 'SN-006', NULL, 'Asus', 'VA259HGA', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(8, 'Acer Nitro Laptop', 'AST-0008', 2, NULL, 1, 2, 'laptop', '1234567890', 'something', 'Acer', 'ANV-15-41', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(19, 'phone', '93526962', 4, NULL, 2, 4, 'phone', '12345678901', 'phone1', 'Tecno', 'KJ5', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(20, 'something', '46025178', 2, NULL, 2, 2, 'jsndkjns', '12345678jkjn', 'something1', 'Dell', 'mno', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(21, 'Dell Latitude 5520 Laptop', '10000001', 2, NULL, 2, 2, 'Business laptop issued to finance department', 'DL5520-8F3K29X', 'Laptop, 65W AC adapter, power cable', 'Dell', 'Latitude 5520', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(22, 'HP EliteDesk 800 G6 Desktop', '10000002', 2, NULL, 2, 1, 'Small form factor desktop for office use', 'HPED800-4TR82LQ', 'Desktop unit, keyboard, mouse, power cable', 'HP', 'EliteDesk 800 G6', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(23, 'Apple MacBook Pro 14\"', '10000003', 2, NULL, 4, 5, 'Laptop for design team, M2 Pro chip', 'C02ZK1QMLVDL', 'Laptop, 96W USB-C charger, USB-C cable', 'Apple', 'MacBook Pro 14-inch 2023', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(24, 'Lenovo ThinkPad T14', '10000004', 2, NULL, 2, 3, 'Under repair for faulty keyboard', 'PF3A7BXN', 'Laptop, 65W AC adapter', 'Lenovo', 'ThinkPad T14 Gen 3', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(25, 'HP LaserJet Pro M404dn', '10000005', 3, NULL, 4, 5, 'Monochrome laser printer for shared office area', 'VNB3K12958', 'Printer, toner cartridge, power cable, USB cable', 'HP', 'LaserJet Pro M404dn', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(26, 'Canon imageRUNNER 2630i', '10000006', 3, NULL, 2, 3, 'Multifunction printer/copier on 2nd floor', 'CNIR2630-JK58201', 'Printer, toner, paper tray, power cable', 'Canon', 'imageRUNNER 2630i', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(27, 'Epson EcoTank L3250', '10000007', 3, NULL, 5, 5, 'Disposed due to water damage', 'X3QK009812', 'Printer, ink bottles', 'Epson', 'EcoTank L3250', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(28, 'iPhone 14', '10000008', 4, NULL, 2, 2, 'Company phone issued to sales manager', 'F2LXK8MPQ1N9', 'Phone, USB-C to Lightning cable, charger, case', 'Apple', 'iPhone 14 128GB', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(29, 'Samsung Galaxy S23', '10000009', 4, NULL, 3, 2, 'Lent to visiting consultant for two weeks', 'R5CW31ABXYZ', 'Phone, USB-C cable, charger', 'Samsung', 'Galaxy S23 SM-S911B', '2026-11-28 13:13:57', '2026-11-28 13:13:57'),
(30, 'Dell OptiPlex 7090 Tower', '10000010', 2, NULL, 5, 4, 'Retired unit, motherboard failure', 'DOP7090-9HG45TW', 'Tower unit, power cable', 'Dell', 'OptiPlex 7090', '2026-11-28 13:13:57', '2026-11-28 13:13:57');

--
-- Dumping data for table `asset_categories`
--

INSERT INTO `asset_categories` (`id`, `category`, `parent_category_id`) VALUES
(1, 'Hardware', NULL),
(2, 'Computer', 1),
(3, 'Printers', 1),
(4, 'Phones', 1);

--
-- Dumping data for table `asset_conditions`
--

INSERT INTO `asset_conditions` (`id`, `condition`) VALUES
(1, 'New'),
(2, 'Good'),
(3, 'Fair'),
(4, 'Poor'),
(5, 'Damaged');

--
-- Dumping data for table `asset_statuses`
--

INSERT INTO `asset_statuses` (`id`, `status`) VALUES
(1, 'Available'),
(2, 'Issued'),
(3, 'Lent'),
(4, 'For Maintenance'),
(5, 'Disposed');

--
-- Dumping data for table `asset_transactions`
--

INSERT INTO `asset_transactions` (`id`, `batch_id`, `user_id`, `personnel_id`, `asset_id`, `transaction_date`, `remarks`, `transaction_type`, `returned_at`, `asset_condition_at_transaction`, `asset_condition_at_return`) VALUES
(1, 1, 1, 1, 1, '2026-11-03 13:07:23', 'Sample lending transaction | tossed off a cliff', 'Lent', '2026-11-25 10:12:30', 2, 5),
(14, 2, 6, 3, 5, '2026-11-17 14:30:51', 'dropped it', 'Issued', '2026-11-25 09:45:03', 2, 5),
(15, 3, 6, 1, 19, '2026-11-17 15:02:28', NULL, 'Issued', '2026-11-25 10:16:39', 4, 4),
(16, 3, 6, 1, 8, '2026-11-17 15:02:28', NULL, 'Issued', '2026-11-25 10:16:39', 2, 2),
(17, 4, 6, 1, 20, '2026-11-22 09:48:02', NULL, 'Lent', NULL, 2, NULL),
(18, 5, 6, 6, 25, '2026-11-24 01:05:20', 'drop kicked', 'Issued', '2026-11-25 10:02:42', 2, 5),
(19, 6, 6, 6, 22, '2026-11-24 01:07:03', NULL, 'Lent', NULL, 1, NULL),
(20, 6, 6, 6, 6, '2026-11-24 01:07:03', NULL, 'Lent', NULL, 2, NULL),
(21, 7, 6, 1, 21, '2026-11-24 02:07:37', NULL, 'Issued', NULL, 2, NULL),
(22, 7, 6, 1, 23, '2026-11-24 02:07:37', 'kicked by Asuka', 'Issued', '2026-11-25 10:18:23', 1, 5),
(23, 8, 6, 6, 24, '2026-11-24 02:07:56', NULL, 'Lent', '2026-11-26 08:46:09', 3, 3),
(24, 9, 6, 6, 8, '2026-11-26 08:52:02', NULL, 'Lent', '2026-11-26 08:58:06', 2, 2),
(25, 9, 6, 6, 24, '2026-11-26 08:52:02', NULL, 'Lent', NULL, 3, NULL),
(26, 10, 6, 4, 19, '2026-11-26 08:57:36', NULL, 'Issued', NULL, 4, NULL);

--
-- Dumping data for table `asset_transactions_batches`
--

INSERT INTO `asset_transactions_batches` (`id`, `user_id`, `personnel_id`, `transaction_date`, `remarks`) VALUES
(1, 1, 1, '2026-11-03 13:07:23', 'Sample lending transaction'),
(2, 6, 3, '2026-11-17 14:30:51', NULL),
(3, 6, 1, '2026-11-17 15:02:28', 'test issue 2_multiple items'),
(4, 6, 1, '2026-11-22 09:48:02', NULL),
(5, 6, 6, '2026-11-24 01:05:20', 'testing issue after comma removal'),
(6, 6, 6, '2026-11-24 01:07:03', 'testing lending after comma removal'),
(7, 6, 1, '2026-11-24 02:07:37', NULL),
(8, 6, 6, '2026-11-24 02:07:56', NULL),
(9, 6, 6, '2026-11-26 08:52:02', NULL),
(10, 6, 4, '2026-11-26 08:57:36', NULL);

--
-- Dumping data for table `departments`
--

INSERT INTO `departments` (`id`, `department`, `status`, `created_at`, `updated_at`) VALUES
(1, 'IT Department - Sample', 'Active', '2026-11-28 13:15:53', '2026-11-28 13:15:53'),
(2, 'HR', 'Archived', '2026-11-28 13:15:53', '2026-11-28 13:15:53'),
(3, 'Registrar', 'Active', '2026-11-28 13:15:53', '2026-11-28 13:15:53'),
(4, 'Finance', 'Active', '2026-11-28 13:15:53', '2026-11-28 13:15:53'),
(5, 'Admin', 'Active', '2026-11-28 13:15:53', '2026-11-28 13:15:53'),
(6, 'Dcs', 'Active', '2026-11-28 13:15:53', '2026-11-28 13:15:53');

--
-- Dumping data for table `personnels`
--

INSERT INTO `personnels` (`id`, `first_name`, `middle_name`, `last_name`, `account_status`, `department`, `employee_no`, `type`, `created_at`, `updated_at`) VALUES
(1, 'Juan', NULL, 'Dela Cruz', 1, 1, 'EMP-TEST-001', NULL, '2026-11-28 13:16:28', '2026-11-28 13:16:28'),
(3, 'v', NULL, 'c', 1, 1, '1010', NULL, '2026-11-28 13:16:28', '2026-11-28 13:16:28'),
(4, 'm', 'i', 'm', 1, 5, '2010', NULL, '2026-11-28 13:16:28', '2026-11-28 13:16:28'),
(5, 'a', NULL, 'e', 1, 2, '1228', NULL, '2026-11-28 13:16:28', '2026-11-28 13:16:28'),
(6, 'Leah', 'Mihares', 'Fernandex', 1, 6, '000007', NULL, '2026-11-28 13:16:28', '2026-11-28 13:16:28');

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `first_name`, `middle_name`, `last_name`, `username`, `password_hash`, `role`, `account_status`, `created_at`, `updated_at`) VALUES
(1, 'Test', NULL, 'Administrator', 'test_admin', 'TEST_ONLY_NOT_A_REAL_PASSWORD_HASH', 1, 1, '2026-11-02 15:00:51', '2026-11-02 15:00:51'),
(3, 'Ashley Mei', 'Ison', 'Madrid', 'amadrid55', '600000.oliIxV/GuB429KNldO8ygQ==.uyPBS5tFLpQsp/WMtZOrrZRa6iJxHsd4Ee3iMlsUNHY=', 2, 1, '2026-11-13 08:14:32', '2026-11-13 08:14:32'),
(5, 'Angelica Lourdes', NULL, 'Estanislao', 'aestani76', '600000.swBtEVJ/0ne+0a2pYOK4rA==.LMmUmhpt8L+IMS5E9DFPvIfo4/qrufJ/ttLrDWbBqOE=', 1, 1, '2026-11-13 08:24:55', '2026-11-13 08:24:55'),
(6, 'Vich Andrei', 'Tekistekis', 'Cortez', 'vcortez70', '600000.C1JLcRxDLfGcP1wgsDhsjw==.ZTY8tW0jQCX9bpOzI5tLqI9loq1/WhmFocJ3MWhcoxA=', 1, 1, '2026-11-15 08:04:02', '2026-11-15 08:04:02'),
(7, 'Loughshinny', NULL, 'Dublinn', 'ldublin26', '600000.Jm4uVscVjgG4/gVbjxx/RA==.9gVXt/4BMBUcXBgHrHcFxFiwjGeHJ1C4Iyrw0eW0EcA=', 2, 1, '2026-11-15 08:46:48', '2026-11-15 08:46:48');

--
-- Dumping data for table `user_roles`
--

INSERT INTO `user_roles` (`id`, `role`) VALUES
(1, 'Administrator'),
(2, 'IT Staff');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
