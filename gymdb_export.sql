-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Dec 10, 2026 at 10:19 AM
-- Server version: 12.3.4-MariaDB
-- PHP Version: 8.5.13

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `gymdb`
--
CREATE DATABASE IF NOT EXISTS `gymdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `gymdb`;

-- --------------------------------------------------------

--
-- Table structure for table `lessons`
--

CREATE TABLE `lessons` (
  `id` char(36) NOT NULL,
  `name` varchar(50) NOT NULL,
  `trainer` varchar(50) NOT NULL,
  `durationMinutes` int(11) NOT NULL,
  `level` int(11) NOT NULL,
  `regTime` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `lessons`
--

INSERT INTO `lessons` (`id`, `name`, `trainer`, `durationMinutes`, `level`, `regTime`) VALUES
('6c2fb46e-f469-11f1-a9ec-4a551ae10736', 'Morning Yoga', 'Anna Kovács', 60, 1, '2026-06-21 08:15:04'),
('6c3187b6-f469-11f1-a9ec-4a551ae10736', 'Power Yoga', 'Anna Kovács', 75, 3, '2026-06-28 08:15:04'),
('6c318852-f469-11f1-a9ec-4a551ae10736', 'Pilates Basics', 'Eszter Nagy', 45, 1, '2026-07-03 08:15:04'),
('6c31886b-f469-11f1-a9ec-4a551ae10736', 'Pilates Reformer', 'Eszter Nagy', 55, 3, '2026-07-12 08:15:04'),
('6c318882-f469-11f1-a9ec-4a551ae10736', 'Spinning', 'Bence Tóth', 45, 2, '2026-07-15 08:15:04'),
('6c318895-f469-11f1-a9ec-4a551ae10736', 'Spinning Endurance', 'Bence Tóth', 90, 4, '2026-07-23 08:15:04'),
('6c3188a6-f469-11f1-a9ec-4a551ae10736', 'CrossFit WOD', 'Dávid Szabó', 60, 4, '2026-07-30 08:15:04'),
('6c3188b8-f469-11f1-a9ec-4a551ae10736', 'CrossFit Intro', 'Dávid Szabó', 45, 2, '2026-08-05 08:15:04'),
('6c3188cc-f469-11f1-a9ec-4a551ae10736', 'HIIT Blast', 'Réka Horváth', 30, 3, '2026-08-12 08:15:04'),
('6c3188dc-f469-11f1-a9ec-4a551ae10736', 'Tabata', 'Réka Horváth', 30, 4, '2026-08-18 08:15:04'),
('6c3188ed-f469-11f1-a9ec-4a551ae10736', 'Zumba', 'Lilla Varga', 60, 1, '2026-08-24 08:15:04'),
('6c3188fd-f469-11f1-a9ec-4a551ae10736', 'Dance Cardio', 'Lilla Varga', 50, 2, '2026-08-31 08:15:04'),
('6c31890e-f469-11f1-a9ec-4a551ae10736', 'Kickboxing', 'Máté Kiss', 60, 3, '2026-09-06 08:15:04'),
('6c31891f-f469-11f1-a9ec-4a551ae10736', 'Boxing Fundamentals', 'Máté Kiss', 60, 2, '2026-09-12 08:15:04'),
('6c318930-f469-11f1-a9ec-4a551ae10736', 'Body Pump', 'Péter Molnár', 55, 2, '2026-09-19 08:15:04'),
('6c318942-f469-11f1-a9ec-4a551ae10736', 'Kettlebell Strength', 'Péter Molnár', 45, 3, '2026-09-25 08:15:04'),
('6c318954-f469-11f1-a9ec-4a551ae10736', 'Olympic Lifting', 'Dávid Szabó', 90, 5, '2026-10-01 08:15:04'),
('6c318965-f469-11f1-a9ec-4a551ae10736', 'Stretch & Mobility', 'Eszter Nagy', 40, 1, '2026-10-08 08:15:04'),
('6c318976-f469-11f1-a9ec-4a551ae10736', 'Core Burn', 'Réka Horváth', 30, 2, '2026-10-14 08:15:04'),
('6c318985-f469-11f1-a9ec-4a551ae10736', 'Functional Training', 'Péter Molnár', 60, 3, '2026-10-20 08:15:04'),
('6c318995-f469-11f1-a9ec-4a551ae10736', 'Aqua Aerobics', 'Lilla Varga', 45, 1, '2026-10-27 08:15:04'),
('6c3189a6-f469-11f1-a9ec-4a551ae10736', 'Bootcamp', 'Máté Kiss', 60, 4, '2026-11-02 08:15:04'),
('6c3189b6-f469-11f1-a9ec-4a551ae10736', 'Yin Yoga', 'Anna Kovács', 75, 1, '2026-11-08 08:15:04'),
('6c3189c6-f469-11f1-a9ec-4a551ae10736', 'Circuit Training', 'Bence Tóth', 50, 3, '2026-11-13 08:15:04'),
('6c3189d7-f469-11f1-a9ec-4a551ae10736', 'TRX Suspension', 'Réka Horváth', 45, 3, '2026-11-19 08:15:04'),
('6c3189e9-f469-11f1-a9ec-4a551ae10736', 'Senior Fitness', 'Eszter Nagy', 40, 1, '2026-11-24 08:15:04'),
('6c3189fb-f469-11f1-a9ec-4a551ae10736', 'Calisthenics', 'Máté Kiss', 60, 4, '2026-11-29 08:15:04'),
('6c318a0a-f469-11f1-a9ec-4a551ae10736', 'Advanced Powerlifting', 'Péter Molnár', 90, 5, '2026-12-03 08:15:04'),
('6c318a1b-f469-11f1-a9ec-4a551ae10736', 'Step Aerobics', 'Lilla Varga', 45, 2, '2026-12-07 08:15:04'),
('6c318a2b-f469-11f1-a9ec-4a551ae10736', 'Marathon Prep Run', 'Bence Tóth', 90, 5, '2026-12-09 08:15:04');

-- --------------------------------------------------------

--
-- Table structure for table `memberlesson`
--

CREATE TABLE `memberlesson` (
  `memberId` char(36) NOT NULL,
  `lessonId` char(36) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `memberlesson`
--

INSERT INTO `memberlesson` (`memberId`, `lessonId`) VALUES
('49aece7e-4543-5b62-b8ef-5f0467456b24', '6c31891f-f469-11f1-a9ec-4a551ae10736'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', '6c318930-f469-11f1-a9ec-4a551ae10736'),
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', '6c318995-f469-11f1-a9ec-4a551ae10736'),
('42342b60-476d-5ec3-8853-230fe538914e', '6c3189a6-f469-11f1-a9ec-4a551ae10736'),
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', '6c318a0a-f469-11f1-a9ec-4a551ae10736');

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int(11) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `lessons`
--
ALTER TABLE `lessons`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD PRIMARY KEY (`memberId`,`lessonId`),
  ADD KEY `lessonId` (`lessonId`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`Id`);

--
-- Constraints for dumped tables
--

--
-- Constraints for table `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD CONSTRAINT `1` FOREIGN KEY (`memberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `2` FOREIGN KEY (`lessonId`) REFERENCES `lessons` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
